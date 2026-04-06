using Task3;


Lamp lamp = new Lamp();
lamp.TurnOn();
lamp.TurnOff();
lamp.SetBrightness(100);


Thermostat thermostat = new Thermostat();
thermostat.TurnOn();
thermostat.TurnOff();
thermostat.SetTemperature(25);


Task3.Lock doorlock = new Task3.Lock(); 
doorlock.TurnOn();
doorlock.TurnOff();
doorlock.LockDoor();
doorlock.UnLockDoor();