namespace Lab3.Task5_Composite;

public class FileSystemImageLoadingStrategy : IImageLoadingStrategy
{
    public byte[]? LoadImage(string href)
    {
        string path = href;
        if (!File.Exists(path))
        {
            string baseDirPath = Path.Combine(AppContext.BaseDirectory, href);
            if (File.Exists(baseDirPath))
                path = baseDirPath;
        }

        if (!File.Exists(path))
        {
            Console.WriteLine($"[FileSystem] Файл не знайдено: {href}");
            return null;
        }

        byte[] data = File.ReadAllBytes(path);
        Console.WriteLine($"[FileSystem] Завантажено '{href}' ({data.Length} байт)");
        return data;
    }
}
