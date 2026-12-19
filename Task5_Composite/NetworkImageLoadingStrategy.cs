namespace Lab3.Task5_Composite;

public class NetworkImageLoadingStrategy : IImageLoadingStrategy
{
    private static readonly HttpClient Client = CreateClient();

    private static HttpClient CreateClient()
    {
        var client = new HttpClient { Timeout = TimeSpan.FromSeconds(5) };
        client.DefaultRequestHeaders.UserAgent.ParseAdd("LightHTML/1.0");
        return client;
    }

    public byte[]? LoadImage(string href)
    {
        try
        {
            byte[] data = Client.GetByteArrayAsync(href).GetAwaiter().GetResult();
            Console.WriteLine($"[Network] Завантажено '{href}' ({data.Length} байт)");
            return data;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"[Network] Не вдалося завантажити '{href}': {ex.Message}");
            return null;
        }
    }
}
