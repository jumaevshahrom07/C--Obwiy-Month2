//1 

List<string> fruits = new List<string>();

//2

fruits.AddRange(new string[] {"apple", "banana", "orange"});

//3

Console.WriteLine(string.Join(", ", fruits));

//4

var count = fruits.Count();
Console.WriteLine(count);
foreach (var item in fruits)
{
    Console.WriteLine(item);
}

//5

var remove = fruits.RemoveAll(x => x == "banana");
Console.WriteLine(string.Join(", " , fruits));

//6

bool proverka = fruits.Contains("apple");
Console.WriteLine(proverka);

//7

List<string> copy = fruits.ToList();

//8

fruits.Clear();
Console.WriteLine(fruits.Count());
Console.WriteLine(string.Join(",", fruits));

//9

fruits.Insert(0, "grape");
fruits.Add("apple");
fruits.Add("banana");
Console.WriteLine(string.Join(", ", fruits));

//10

string removed = fruits[1];
fruits.RemoveAt(1);
Console.WriteLine("Removed " + string.Join("," , removed));
foreach (var item in fruits)
{
    Console.WriteLine(item);
}

//11 

if (fruits.Count == 0)
{
    Console.WriteLine("Spisok pustoy");
}

else
{
    Console.WriteLine("Spisok ne pustoy");
}

//12

fruits.Sort();
foreach (var item in fruits)
{
    Console.WriteLine("Sortirovka: " + item + " ");
}

//13

fruits.Reverse();
foreach (var item in fruits)
{
    Console.WriteLine("Reverse: " + item);
}

//14

List<string> newList = new List<string> { "mango", "kiwi" };
fruits.AddRange(newList);
fruits.Add("apple");
Console.WriteLine("NewList: " + string.Join(", ", fruits));

//15

int index = fruits.IndexOf("apple");
Console.WriteLine("Indexof: " + index);

//16

var udalit = fruits.RemoveAll(r => r.Length > 5);
Console.WriteLine("Udalit kardagi: " + udalit);
Console.WriteLine("Ostatok: " + string.Join(", " , fruits));

//17

int countf = fruits.Count(x => x.StartsWith("a"));
Console.WriteLine("Count: " + countf);

//18

fruits.Sort();
fruits.Reverse();
Console.WriteLine("Reverse sort: " + string.Join(", ", fruits));

//19

string join = string.Join(",   ", fruits);
Console.WriteLine("Joined: " + join);