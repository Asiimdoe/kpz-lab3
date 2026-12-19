namespace Lab3.Task5_Composite;

public interface IImageLoadingStrategy
{
    byte[]? LoadImage(string href);
}
