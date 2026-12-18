using System.Text;
using Lab3.Task5_Composite;

namespace Lab3.Task6_Flyweight;

public class FlyweightLightElementNode : LightNode
{
    private readonly LightElementType _type;
    public List<LightNode> Children { get; } = new();

    public string TagName => _type.TagName;
    public DisplayType Display => _type.Display;
    public ClosingType Closing => _type.Closing;
    public IReadOnlyList<string> CssClasses => _type.CssClasses;
    public int ChildCount => Children.Count;

    public FlyweightLightElementNode(LightElementType type)
    {
        _type = type;
    }

    public void AddChild(LightNode node)
    {
        if (_type.Closing == ClosingType.SelfClosing)
            throw new InvalidOperationException($"Self-closing tag <{_type.TagName}/> cannot have children.");

        Children.Add(node);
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
            string classAttr = _type.CssClasses.Count > 0
                ? $" class=\"{string.Join(" ", _type.CssClasses)}\""
                : "";

            if (_type.Closing == ClosingType.SelfClosing)
                return $"<{_type.TagName}{classAttr}/>";

            return $"<{_type.TagName}{classAttr}>{InnerHTML}</{_type.TagName}>";
        }
    }
}
