namespace HomeTask;

public class ResizableCicrle : Cicrle, Resizable
{
    public ResizableCicrle(double radius) : base (radius){}

    public override string ToString()
    {
        return $"ResizableCircle[Radius: {_radius}]";
    }

    public void Resize(int percent)
    {
        _radius *= percent / 100.0;
    }
}