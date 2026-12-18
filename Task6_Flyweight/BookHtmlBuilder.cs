using Lab3.Task5_Composite;

namespace Lab3.Task6_Flyweight;

public static class BookHtmlBuilder
{
    private static string GetTagForLine(string line, bool isFirst)
    {
        if (isFirst)
            return "h1";
        if (char.IsWhiteSpace(line[0]))
            return "blockquote";
        if (line.Length < 20)
            return "h2";

        return "p";
    }

    public static LightElementNode BuildRegularTree(string[] lines)
    {
        var root = new LightElementNode("div", DisplayType.Block, ClosingType.Paired);
        bool isFirst = true;

        foreach (var rawLine in lines)
        {
            if (string.IsNullOrWhiteSpace(rawLine))
                continue;

            string tag = GetTagForLine(rawLine, isFirst);
            isFirst = false;

            var el = new LightElementNode(tag, DisplayType.Block, ClosingType.Paired);
            el.AddChild(new LightTextNode(rawLine.Trim()));
            root.AddChild(el);
        }

        return root;
    }

    public static FlyweightLightElementNode BuildFlyweightTree(string[] lines, LightElementTypeFactory factory)
    {
        var root = new FlyweightLightElementNode(factory.GetElementType("div"));
        bool isFirst = true;

        foreach (var rawLine in lines)
        {
            if (string.IsNullOrWhiteSpace(rawLine))
                continue;

            string tag = GetTagForLine(rawLine, isFirst);
            isFirst = false;

            var type = factory.GetElementType(tag);
            var el = new FlyweightLightElementNode(type);
            el.AddChild(new LightTextNode(rawLine.Trim()));
            root.AddChild(el);
        }

        return root;
    }
}
