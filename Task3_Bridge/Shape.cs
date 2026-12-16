namespace Lab3.Task3_Bridge;

public abstract class Shape
{
    protected readonly IRenderer _renderer;

    protected Shape(IRenderer renderer)
    {
        _renderer = renderer;
    }

    public abstract void Draw();
}
