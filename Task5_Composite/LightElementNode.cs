using System.Text;

namespace Lab3.Task5_Composite;

public enum DisplayType
{
    Block,
    Inline
}

public enum ClosingType
{
    Paired,
    SelfClosing
}

public class LightElementNode : LightNode
{
    public string TagName { get; }
    public DisplayType Display { get; }
    public ClosingType Closing { get; }
    public List<string> CssClasses { get; } = new();
    public List<LightNode> Children { get; } = new();
    private readonly Dictionary<string, List<Action<LightElementNode>>> _eventListeners = new(StringComparer.OrdinalIgnoreCase);

    public int ChildCount => Children.Count;

    public LightElementNode(string tagName, DisplayType display = DisplayType.Block, ClosingType closing = ClosingType.Paired)
    {
        TagName = tagName;
        Display = display;
        Closing = closing;
    }

    public void AddClass(string cssClass)
    {
        if (!string.IsNullOrWhiteSpace(cssClass))
            CssClasses.Add(cssClass);
    }

    public void AddChild(LightNode node)
    {
        if (Closing == ClosingType.SelfClosing)
            throw new InvalidOperationException($"Self-closing tag <{TagName}/> cannot have children.");

        Children.Add(node);
    }

    public void RemoveChild(LightNode node)
    {
        Children.Remove(node);
    }

    public void AddEventListener(string eventType, Action<LightElementNode> listener)
    {
        if (string.IsNullOrWhiteSpace(eventType))
            return;

        if (!_eventListeners.TryGetValue(eventType, out var listeners))
        {
            listeners = new List<Action<LightElementNode>>();
            _eventListeners[eventType] = listeners;
        }

        listeners.Add(listener);
    }

    public void RemoveEventListener(string eventType, Action<LightElementNode> listener)
    {
        if (_eventListeners.TryGetValue(eventType, out var listeners))
        {
            listeners.Remove(listener);
        }
    }

    public void TriggerEvent(string eventType)
    {
        if (!_eventListeners.TryGetValue(eventType, out var listeners) || listeners.Count == 0)
            return;

        foreach (var listener in listeners.ToArray())
        {
            listener(this);
        }
    }

    public override string InnerHTML
    {
        get
        {
            var sb = new StringBuilder();
            foreach (var child in Children)
            {
                sb.Append(child.OuterHTML);
            }
            return sb.ToString();
        }
    }

    public override string OuterHTML
    {
        get
        {
            string classAttr = CssClasses.Count > 0
                ? $" class=\"{string.Join(" ", CssClasses)}\""
                : "";

            if (Closing == ClosingType.SelfClosing)
                return $"<{TagName}{classAttr}/>";

            return $"<{TagName}{classAttr}>{InnerHTML}</{TagName}>";
        }
    }
}
