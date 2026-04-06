using Task2;

BirdCount bird = new BirdCount();

Console.WriteLine(string.Join(", ", bird.LastWeek()));

Console.WriteLine(bird.Today());

Console.WriteLine(bird.IncrementTodaysBirdCount());

Console.WriteLine(bird.HasDayWithoutBirds());

Console.WriteLine(bird.CountForFirstDays());

Console.WriteLine(bird.BusyDays());