using Task1;

Computer computer = new Computer( 32, 512, "Mechanical" );
computer.InfoComputer();
computer.AddRam();
computer.AddStorage();

Console.WriteLine();
Console.WriteLine("================================");
Console.WriteLine();

Laptop laptop = new Laptop( 16, 256, "Membran", 3, 100);
laptop.Infolaptop();
laptop.ChargeBattery();
laptop.AddWeight();

Console.WriteLine();
Console.WriteLine("================================");
Console.WriteLine();

SmartPhone smartPhone = new SmartPhone(16, 128, 5, 5000);
smartPhone.InfoSmartPhone();
smartPhone.AddNumberOfSelfies();
smartPhone.InfoBatteryCapacity();