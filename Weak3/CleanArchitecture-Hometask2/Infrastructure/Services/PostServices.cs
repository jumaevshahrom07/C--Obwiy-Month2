using Domain;
using Domain.Models;

namespace Infrastructor.Services;

public class PostServices
{
    private List<Post> posts = new List<Post>();

    public List<Post> GetPost()
    {
        return posts;
    }

    public void AddPost(Post post)
    {
        if (string.IsNullOrWhiteSpace(post.Title))
        {
            Console.WriteLine("Title is required.");
            return;
        }

        if (string.IsNullOrWhiteSpace(post.Description))
        {
            Console.WriteLine("Description is required.");
            return;
        }

        if (DateTime.Now.Year - post.CreatedAt.Year < 1)
        {
            Console.WriteLine("This post is realy old.");
            return;
        }

        post.Id = posts.Count + 1;
        posts.Add(post);

    }

    public void UpdatePost(Post post)
    {
        foreach (var item in posts)
        {
            if( item.Id == post.Id )
            {

                item.Title = post.Title;
                item.Description = post.Description;
                item.VoitAmount = post.VoitAmount;
                item.CreatedAt = post.CreatedAt;
                return;

            }

        }

    }

    public void DeletePost(int id)
    {
        foreach (var item in posts)
        {
            if (item.Id == id)
            {
                posts.Remove(item);
                return;
            }
        }
    }
}

