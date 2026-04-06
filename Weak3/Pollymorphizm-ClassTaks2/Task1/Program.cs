// Task1

// List<int> a = new List<int> { 1, 2, 3, 4 };
// List<int> b = new List<int> { 3, 4, 5, 6 };

// List<int> result = new List<int>(a);

// foreach (var x in b)
// {
//     if (result.Contains(x) == false)
//     {
//         result.Add(x);
//     }
// }

// Console.WriteLine(string.Join(", ", result));


// Task2

// List<int> num1 = new List<int> { 1, 2, 3, 4 };
// var udalit = num1.RemoveAll(x => x > 2);
// Console.WriteLine(string.Join(",", udalit));


// Task3

// List<int> shuffleList  = new List<int>();
// Random random = new Random();
// for (int i = 0; i <= 5; i++)
// {
//     int randonNumber = random.Next(1, 5);
//     shuffleList.Add(randonNumber);
// }
// foreach (var number in shuffleList)
// {
//     Console.Write(number + " ");
// }


// Task4

// List<int> numbers = new List<int> { 1, 2, 2, 3, 3, 3, 4 };

// Dictionary<int, int> result = new Dictionary<int, int>();

// foreach (var x in numbers)
// {
//     result[x] = result.GetValueOrDefault(x, 0) + 1;
// }

// foreach (var pair in result)
// {
//     Console.WriteLine($"Элемент {pair.Key} — встречается {pair.Value} раз");
// }


// Task5

string JoinStrings(List<string> list)
{
    string result = "";

    foreach (var x in list)
    {
        if (result == "")
        {
            result = x;
        }
        else
        {
            result = result + ", " + x;
        }
    }

    return result;
}

List<string> names = new List<string> { "Аня", "Боря", "Вася" };
string result = JoinStrings(names);
Console.WriteLine(result);