using Lab3.Task5_Composite;

namespace Lab3.Task6_Flyweight;

public class LightElementType
{
    public string TagName { get; }
    public DisplayType Display { get; }
    public ClosingType Closing { get; }
    public IReadOnlyList<string> CssClasses { get; }

    public LightElementType(string tagName, DisplayType display = DisplayType.Block, ClosingType closing = ClosingType.Paired, string[]? cssClasses = null)
    {
        TagName = tagName;
        Display = display;
        Closing = closing;
        CssClasses = cssClasses ?? Array.Empty<string>();
    }
}
