namespace Lab3.Task5_Composite;

public class Image : LightElementNode
{
    private IImageLoadingStrategy _loadingStrategy;

    public string Href { get; }
    public string Alt { get; }
    public byte[]? Data { get; private set; }

    public Image(string href, string alt = "", IImageLoadingStrategy? strategy = null)
        : base("img", DisplayType.Inline, ClosingType.SelfClosing)
    {
        Href = href;
        Alt = alt;
        _loadingStrategy = strategy ?? PickStrategy(href);
    }

    private static IImageLoadingStrategy PickStrategy(string href)
    {
        if (href.StartsWith("http://", StringComparison.OrdinalIgnoreCase) ||
            href.StartsWith("https://", StringComparison.OrdinalIgnoreCase))
        {
            return new NetworkImageLoadingStrategy();
        }

        return new FileSystemImageLoadingStrategy();
    }

    public void SetLoadingStrategy(IImageLoadingStrategy strategy)
    {
        _loadingStrategy = strategy;
    }

    public bool Load()
    {
        Data = _loadingStrategy.LoadImage(Href);
        return Data != null;
    }

    public override string OuterHTML
    {
        get
        {
            string altAttr = !string.IsNullOrWhiteSpace(Alt) ? $" alt=\"{Alt}\"" : "";
            string classAttr = CssClasses.Count > 0
                ? $" class=\"{string.Join(" ", CssClasses)}\""
                : "";

            return $"<img src=\"{Href}\"{altAttr}{classAttr}/>";
        }
    }
}
