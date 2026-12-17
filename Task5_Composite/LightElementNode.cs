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
