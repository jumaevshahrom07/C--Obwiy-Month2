namespace Task2;

public class BirdCount
{
    public List<int> birds = new List<int> { 0, 2, 5, 3, 7, 8, 4 };

    public List<int> LastWeek()
    {
        return birds;
    }

    public int Today()
    {
        return birds[birds.Count - 1];
    }

    public int IncrementTodaysBirdCount()
    {
        return birds[birds.Count - 1] += 1;
    }

    public bool HasDayWithoutBirds()
    {
        foreach (var item in birds)
        {
            if (item == 0)
            {
                return true;
            }
        }

        return false;
    }

    public int CountForFirstDays()
    {
        int sum = 0;

        for (int i = 0; i < 5; i++)
        {
            sum += birds[i];
        }
        return sum;
    }

    public int BusyDays()
    {
        int cnt = 0;

        foreach (var item in birds)
        {
            if (item >= 5)
            {
                cnt++;
            }
        }
        return cnt;
    }
}
