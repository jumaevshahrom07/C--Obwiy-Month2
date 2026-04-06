namespace Task3;

public class Lock : IDevice
{
    public bool IsLocked { get; set; }

    public void TurnOn()
    {
        IsLocked = true;
        Console.WriteLine("Door locked");
    }

    public void TurnOff()
    {
        IsLocked = false;
        Console.WriteLine("Door unlocked");
    }

    public void LockDoor()
    {
        IsLocked = true;
    }
    public void UnLockDoor()
    {
        IsLocked = false;
    }
}
