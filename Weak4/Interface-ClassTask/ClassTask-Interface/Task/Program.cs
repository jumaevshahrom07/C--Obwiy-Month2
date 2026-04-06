using Task;

Post post1 = new Post()
{
    Id = 1,
    Title = "Hello my friend",
    Description = "I am a good boy",
    CategoryId = 3,
    CreatedAt = DateTime.Now
};

Post post2 = new Post()
{
    Id = 2,
    Title = "Hello Guys",
    Description = "Good boy",
    CategoryId = 4,
    CreatedAt = DateTime.Now,
};

Post.CreatPost(post1);
Post.CreatPost(post2);

Console.WriteLine();
Console.WriteLine("After Creting: ");
Console.WriteLine();

foreach (var item in Post.GetPosts())
{
    Console.WriteLine($"{item.Id} {item.Title}");
}

List<Post> posts = Post.GetPosts();
Post? postByName = Post.GetPostByName("Hello my friend");

Console.WriteLine();
Console.WriteLine("Lookin post by name");
Console.WriteLine();

if(postByName == null)
{
    Console.WriteLine("Post not found");
}
else
{
    Console.WriteLine(postByName.Title);
}

List<Post> postsByCategory = Post.GetPostByCategory(2);
Post.DeletePost(1);

Console.WriteLine();
Console.WriteLine("After deleting post");
Console.WriteLine();

foreach (var p in Post.GetPosts())
{
    Console.WriteLine($"{p.Id} {p.Title}");
}


Console.WriteLine();
Console.WriteLine("===================");
Console.WriteLine();


Category categoriya1 = new Category()
{
    Id = 1,
    Name = "technologiya",
    CretedAt = DateTime.Now
};
Category categoriya2 = new Category()
{
    Id = 2,
    Name = "Nauka",
    CretedAt = DateTime.Now
};
Category categoriya3 = new Category()
{
    Id = 3,
    Name = "sport",
    CretedAt = DateTime.Now
};
Category categoriya4 = new Category()
{
    Id = 4,
    Name = "music",
    CretedAt = DateTime.Now
};

Category.CreatCategory(categoriya1);
Category.CreatCategory(categoriya2);
Category.CreatCategory(categoriya3);
Category.CreatCategory(categoriya4);

Console.WriteLine();
Console.WriteLine("After Creting: ");
Console.WriteLine();

foreach (var c in Category.GetCategory())
{
    Console.WriteLine($"{c.Id} | {c.Name} | {c.CretedAt}");
}


List<Category> categories = Category.GetCategory();
Post? categoriyabyName = Post.GetPostByName("Наука"); 

Console.WriteLine();
Console.WriteLine("Lookin categoriya by name");
Console.WriteLine();

if(categoriyabyName == null)
{
    Console.WriteLine("Post not found");
}
else
{
    Console.WriteLine(categoriyabyName.Title);
}

Category.DeletePost(4);

Console.WriteLine();
Console.WriteLine("After deleting categoriya");
Console.WriteLine();

foreach (var p in Category.GetCategory())
{
    Console.WriteLine($"{p.Id} {p.Name}");
}