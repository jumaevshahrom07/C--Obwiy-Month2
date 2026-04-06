using System;

namespace Task2;

public class Player
{
    public string Name = "";
    public int Number;
    public string Position = "";
    public string Team = "";


    public void ScoreGoal()
    {
        Console.WriteLine($"Player {Name} {Number} scores a goal.");
    }

    public void AssistGoal(string playerName)
    {
        Console.WriteLine($"Player {Name} assists a goal for {playerName}");
    }

    public string GetInfo()
    {
        return $"Name : {Name},\nNumber : {Number},\nPosition : {Position},\nTeam : {Team}";
    }
}
