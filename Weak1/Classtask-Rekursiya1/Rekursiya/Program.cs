// Task1

// int Fact(int number)
// {
//     if (number <= 1)
//     {
//         return 1;
//     }

//     else
//     {
//     return number * Fact(number - 1);
//     }
// }

// Console.WriteLine(Fact(5));

// Task2

// int Fibonacci(int number)
// {
//     if (number <= 2)
//     {
//         return 1;
//     }

//     else
//     {
//         return Fibonacci(number - 1) + Fibonacci(number - 2); // 1 + 1 = 2 // 
//     }
// }
// int a = Convert.ToInt32(Console.ReadLine());
// Console.WriteLine(Fibonacci(a));

//F(3) = 1 + 1 = 2
//F(4) = 2 + 1 = 3
//F(5) = 3 + 2 = 5
//F(6) = 5 + 3 = 8

// Task3

// double DoubleFactorial(double number)
// {
//     if (number <= 1)
//     {
//         return 1;
//     }

//     else
//     {
//         return number * DoubleFactorial(number - 2);
//     }
// }

// double a = Convert.ToDouble(Console.ReadLine());
// Console.WriteLine(DoubleFactorial(a));