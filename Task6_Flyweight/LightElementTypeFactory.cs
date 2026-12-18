using Lab3.Task5_Composite;

namespace Lab3.Task6_Flyweight;

public class LightElementTypeFactory
{
    private readonly Dictionary<string, LightElementType> _cache = new();

    public int CachedTypesCount => _cache.Count;

    public LightElementType GetElementType(string tagName, DisplayType display = DisplayType.Block, ClosingType closing = ClosingType.Paired, string[]? cssClasses = null)
    {
        string classesKey = cssClasses != null && cssClasses.Length > 0 ? string.Join(",", cssClasses) : "";
        string key = $"{tagName}|{display}|{closing}|{classesKey}";

        if (!_cache.TryGetValue(key, out var elementType))
        {
            elementType = new LightElementType(tagName, display, closing, cssClasses);
            _cache[key] = elementType;
        }

        return elementType;
    }
}
