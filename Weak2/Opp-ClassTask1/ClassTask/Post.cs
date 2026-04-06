using System;

namespace Task2;

public class Post
{
    public string Text = "";
    public int Likes = 0;
    public List<string> Comments = new List<string>();


    public void SetPost(string text)
    {
        Text = text;
    }

    public void AddLike()
    {
        Likes++;
    }

    public void AddComment(string comment)
    {
        Comments.Add(comment);
    }

    public void GetInfo()
    {
        Console.WriteLine($"Text : {Text}");
        Console.WriteLine($"Likes : {Likes}");

        Console.WriteLine("Comments : ");
        foreach (var item in Comments)
        {
            Console.WriteLine(item);
        }
    }
}
