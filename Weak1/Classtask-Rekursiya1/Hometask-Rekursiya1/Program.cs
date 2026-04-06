// Task1

// void CountDown(int number)
// {
//     if (number <= 0)
//     {
//         return;
//     }

//     CountDown(number - 1);
//     Console.Write(number + " ");
// }

// int a = Convert.ToInt32(Console.ReadLine());
// CountDown(a);


// Task2

// void CountDown(int number)
// {
//     if (number <= 0)
//     {
//         return;
//     }

//     else
//     {
//         Console.Write(number + " ");
//         CountDown(number - 1);
//     }
// }

// int a = Convert.ToInt32(Console.ReadLine());
// CountDown(a);

// Task3

// int sum = 0;
// void Sum(int number)
// {
//     if (number <= 0)
//     {
//         return;
//     }

//     sum+=number;
//     Sum(number - 1);
// }

// int a = Convert.ToInt32(Console.ReadLine());
// Sum(a);
// Console.WriteLine(sum);

// Task4

// void ShowNumber(int number)
// {
//     if (number < 10)
//     {
//         Console.Write(number + " ");
//         return;
//     }

//     ShowNumber(number / 10);
//     Console.Write(number % 10 + " ");
// }

// int a = Convert.ToInt32(Console.ReadLine());
// ShowNumber(a);

// Task5

// int CountNumber(int number)
// {
//     if (number < 10)
//     {
//         return 1;
//     }
//     else
//     {
//         return 1 + CountNumber(number / 10);
//     }
// }

// int a = Convert.ToInt32(Console.ReadLine());
// Console.WriteLine(CountNumber(a));

// Task6

int start = Convert.ToInt32(Console.ReadLine());
int end = Convert.ToInt32(Console.ReadLine());

void PrintEven(int n)
{
    if (n > end)
    {  
        return;
    } 
    if (n % 2 == 0)
    Console.Write(n + " ");
    PrintEven(n + 1);
}

void PrintOdd(int n)
{
    if (n > end)
    {
        return;
    } 
    if (n % 2 != 0)
    Console.Write(n + " ");
    PrintOdd(n + 1);
}

Console.WriteLine("Even numbers:");
PrintEven(start);
Console.WriteLine();
Console.WriteLine("Odd numbers:");
PrintOdd(start);