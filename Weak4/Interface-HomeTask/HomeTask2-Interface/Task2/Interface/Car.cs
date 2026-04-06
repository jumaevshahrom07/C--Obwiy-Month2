namespace Task2.Interface;

public class Car : Imovable
{
    private string _color { get; set; } = "";
    private double _speed { get; set; }
    private string _model { get; set; } = "";

    public Car(string color, double speed, string model)
    {
        _color = color;
        _speed = speed;
        _model = model;
    }

    public string MoveLeft()
    {
        return $"The Audi is moving to the left at a speed of 100 km/h.";
    }

    public string MoveRight()
    {
        return $"The Audi is moving to the right at a speed of 200 km/h.";
    }
}
