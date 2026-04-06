using Task1;

User user = new User()
{
    Id = 1,
    Name = "Shahrom"
};

Cache<int>.Add(10);
Cache<string>.Add("Benzema");
Cache<User>.Add(user);
var s2 = Cache<string>.GetValues();
s2.ForEach(c => Console.WriteLine(c));
Cache<User>.Remove(user);
var s3 = Cache<User>.GetValues();
s3.ForEach(c => Console.WriteLine(c.Id + " " + c.Name));
Cache<int>.Remove(10);
var s = Cache<int>.GetValues();
s.ForEach(c => Console.WriteLine(c));