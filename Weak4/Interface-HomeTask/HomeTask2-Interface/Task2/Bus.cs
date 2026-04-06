using Task2.Interface;

namespace Task2;

public class Bus : Imovable
{
    private string _color { get; set; } = "";
    private double _speed { get; set; }
    private string _model { get; set; } = "";

    public Bus(string color, double speed, string model)
    {
        _color = color;
        _speed = speed;
        _model = model;
    }
    public string MoveLeft()
    {
        return $"The Bus is moving to the left at a speed of 50 km/h.";
    }

    public string MoveRight()
    {
        return $"The Bus is moving to the right at a speed of 100 km/h.";
    }
}
