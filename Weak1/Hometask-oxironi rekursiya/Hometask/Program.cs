// Task1

// int EvenCount(int n)
// {
//     int juft = 0;
//     for (int i = n; i > 0; i /= 10)
//     {
//         int x = i % 10;
//         if (i % 2 == 0)
//         {
//             juft++;
//         }
//     }
//     return juft;
// }

// int a =  Convert.ToInt32(Console.ReadLine());
// Console.WriteLine(EvenCount(a));


// int OddCount(int n)
// {
//     int toq = 0;
//     for (int i = n; i > 0; i /= 10)
//     {
//         int x = i % 10;
//         if (i % 2 != 0)
//         {
//             toq++;
//         }
//     }
//     return toq;
// }

// int a = Convert.ToInt32(Console.ReadLine());
// Console.WriteLine(OddCount(a));


// int ZeroCount(int n)
// {
//     int zero = 0;
//     for (int i = n; i > 0; i /= 10)
//     {
//         int x = i % 10;
//         if (x == 0)
//         {
//             zero++;
//         }
//     }
//     return zero;
// }

// int a = Convert.ToInt32(Console.ReadLine());
// Console.WriteLine(ZeroCount(a));


// int DigitCount(int n)
// {
//     int digit = 0;
//     for (int i = n; i > 0; i /= 10)
//     {
//         digit++;
//     }
//     return digit;
// }

// int n = Convert.ToInt32(Console.ReadLine());
// Console.WriteLine(DigitCount(n));


// int MinDigit(int n)
// {
//     int min = int.MaxValue;
//     for (int i = n; i > 0; i /= 10)
//     {
//         int x = i % 10;
//         if (x < min)
//         {
//             min = x;
//         }
//     }
//     return min;
// }

// int n = Convert.ToInt32(Console.ReadLine());
// Console.WriteLine(MinDigit(n));


// int MaxDigit(int n)
// {
//     int max = int.MinValue;
//     for (int i = n; i > 0; i /= 10)
//     {
//         int x = i % 10;
//         if (x > max)
//         {
//             max = x;
//         }
//     }
//     return max;
// }

// int n = Convert.ToInt32(Console.ReadLine());
// Console.WriteLine(MaxDigit(n));


// int SumOfDigit(int n)
// {
//     int sum = 0;
//     for (int i = n; i > 0; i /= 10)
//     {
//         int x = i % 10;
//         sum+=x;
//     }
//     return sum;
// }

// int n = Convert.ToInt32(Console.ReadLine());
// Console.WriteLine(SumOfDigit(n));


// Task4

// char CheckGrade(int grade)
// {
//     if (grade >= 90 && grade <= 100)
//     {
//         return 'A';
//     }

//     else if (grade >= 80 && grade < 90)
//     {
//         return 'B';
//     }

//     else if (grade >= 70 && grade < 80)
//     {
//         return 'C';
//     }

//     else if (grade >= 60 && grade < 70)
//     {
//         return 'D';
//     }

//     else
//     {
//         return 'E';
//     }
// }

// int a = Convert.ToInt32(Console.ReadLine());
// System.Console.WriteLine(CheckGrade(a));


// Task3

// int n = Convert.ToInt32(Console.ReadLine());
// int [] arr = new int [n];
// int negative = 0;
// for (int i = 0; i < n; i++)
// {
//     arr[i] = Convert.ToInt32(Console.ReadLine());
// }

// for (int i = 0; i < n; i++)
// {
//     if (arr[i] < 0)
//     {
//         negative++;
//     }
// }
// Console.WriteLine(negative);


// int n = Convert.ToInt32(Console.ReadLine());
// int [] arr = new int [n];
// int positive = 0;
// for (int i = 0; i < n; i++)
// {
//     arr[i] = Convert.ToInt32(Console.ReadLine());
// }

// for (int i = 0; i < n; i++)
// {
//     if (arr[i] > 0)
//     {
//         positive++;
//     }
// }
// Console.WriteLine(positive);


// int n = Convert.ToInt32(Console.ReadLine());
// int [] arr = new int [n];
// int zero = 0;
// for (int i = 0; i < n; i++)
// {
//     arr[i] = Convert.ToInt32(Console.ReadLine());
// }

// for (int i = 0; i < n; i++)
// {
//     if (arr[i] == 0)
//     {
//         zero++;
//     }
// }
// Console.WriteLine(zero);


// int n = Convert.ToInt32(Console.ReadLine());
// int [] arr = new int [n];
// int juft = 0;
// for (int i = 0; i < n; i++)
// {
//     arr[i] = Convert.ToInt32(Console.ReadLine());
// }

// for (int i = 0; i < n; i++)
// {
//     if (arr[i] % 2 == 0)
//     {
//         juft++;
//     }
// }
// Console.WriteLine(juft);


// int n = Convert.ToInt32(Console.ReadLine());
// int [] arr = new int [n];
// int toq = 0;
// for (int i = 0; i < n; i++)
// {
//     arr[i] = Convert.ToInt32(Console.ReadLine());
// }

// for (int i = 0; i < n; i++)
// {
//     if (arr[i] % 2 != 0)
//     {
//         toq++;
//     }
// }
// Console.WriteLine(toq);


// int n = Convert.ToInt32(Console.ReadLine());
// int [] arr = new int [n];
// int max = int.MinValue;
// for (int i = 0; i < n; i++)
// {
//     arr[i] = Convert.ToInt32(Console.ReadLine());
// }

// for (int i = 0; i < n; i++)
// {
//     if (arr[i] > max)
//     {
//         max = arr[i];
//     }
// }
// Console.WriteLine(max);


// int n = Convert.ToInt32(Console.ReadLine());
// int [] arr = new int [n];
// int min = int.MaxValue;
// for (int i = 0; i < n; i++)
// {
//     arr[i] = Convert.ToInt32(Console.ReadLine());
// }

// for (int i = 0; i < n; i++)
// {
//     if (arr[i] < min)
//     {
//         min = arr[i];
//     }
// }
// Console.WriteLine(min);


// int n = Convert.ToInt32(Console.ReadLine());
// int [] arr = new int [n];
// int sum = 0;
// for (int i = 0; i < n; i++)
// {
//     arr[i] = Convert.ToInt32(Console.ReadLine());
// }

// for (int i = 0; i < n; i++)
// {
//     sum+=arr[i];
// }
// Console.WriteLine(sum);


// Task4

// int n = Convert.ToInt32(Console.ReadLine());
// int [] arr = new int [n];
// for (int i = 0; i < n; i++)
// {
//     arr[i] = Convert.ToInt32(Console.ReadLine());
// }

// for (int i = 0; i < n; i++)
// {
//     if (i % 2 == 0)
//     {
//         Console.Write(arr[i] + " ");
//     }
// }


// Task5

// int n = Convert.ToInt32(Console.ReadLine());
// int [] arr = new int [n];
// int kalon = 0;
// for (int i = 0; i < n; i++)
// {
//     arr[i] = Convert.ToInt32(Console.ReadLine());
// }

// for (int i = 0; i < n - 1; i++)
// {
//     if (arr[i + 1] > arr[i])
//     {
//         kalon++;
//     }
// }
// Console.WriteLine(kalon);


// Task6

// int n = Convert.ToInt32(Console.ReadLine());
// int [] arr = new int [n];
// for (int i = 0; i < n; i++)
// {
//     arr[i] = Convert.ToInt32(Console.ReadLine());
// }

// for (int i = 0; i < n; i++)
// {
//     int count = 0;
//     for (int j = 0; j < n; j++)
//     {
//         if (arr[i] == arr[j])
//         {
//             count++;
//         }
//     }
//     if(count > 1)
//     {
//         Console.Write(arr[i] + " ");
//     }
// }


// Task7

// int x = Convert.ToInt32(Console.ReadLine());
// int y = Convert.ToInt32(Console.ReadLine());

// for (int i = x; i <= y; i++)
// {
//     Console.WriteLine("------------------");
//     for (int j = 1; j <= 10; j++)
//     {
//         Console.WriteLine($"{i} * {j} = {i * j}");
//     }
// }


// Task8

// int Sum(int a, int b)
// {
//     return a + b;
// }

// Console.WriteLine("The first number is: ");
// int a = Convert.ToInt32(Console.ReadLine());
// Console.WriteLine("The operation is: +");
// Console.WriteLine("The second number is: ");
// int b = Convert.ToInt32(Console.ReadLine());
// Console.WriteLine(Sum(a,b));


// int Subtract(int a, int b)
// {
//     return a - b;
// }

// Console.WriteLine("The first number is: ");
// int a = Convert.ToInt32(Console.ReadLine());
// Console.WriteLine("The operation is: -");
// Console.WriteLine("The second number is: ");
// int b = Convert.ToInt32(Console.ReadLine());
// Console.WriteLine(Subtract(a,b));


// int Multiplication(int a, int b)
// {
//     return a * b;
// }

// Console.WriteLine("The first number is: ");
// int a = Convert.ToInt32(Console.ReadLine());
// Console.WriteLine("The operation is: *");
// Console.WriteLine("The second number is: ");
// int b = Convert.ToInt32(Console.ReadLine());
// Console.WriteLine(Multiplication(a,b));


// int Division(int a, int b)
// {
//     return a / b;
// }

// Console.WriteLine("The first number is: ");
// int a = Convert.ToInt32(Console.ReadLine());
// Console.WriteLine("The operation is: /");
// Console.WriteLine("The second number is: ");
// int b = Convert.ToInt32(Console.ReadLine());
// Console.WriteLine(Division(a,b));


// Task9

// int Pow(int x, int y)
// {
//     if (y == 0)
//     {
//         return 1;
//     }

//     else
//     {
//         return x * Pow(x, y - 1);
//     }
// }

// int x = Convert.ToInt32(Console.ReadLine());
// int y = Convert.ToInt32(Console.ReadLine());
// Console.WriteLine(Pow(x, y));

// Task10

// int Fibonacci(int number)
// {
//     if (number <= 2)
//     {
//         return 1;
//     }

//     else
//     {
//         return Fibonacci(number - 1) + Fibonacci(number - 2);
//     }
// }

// int number = Convert.ToInt32(Console.ReadLine());
// Console.WriteLine(Fibonacci(number));


// Variyanti2
// int Fibonacci(int number)
// {
//     if (number <= 0)
//     {
//         return 0;
//     }

//     if (number <= 1)
//     {
//         return 1;
//     }
//     else
//     {
//         return Fibonacci(number -1) + Fibonacci(number - 2);
//     }
// }

// int number = Convert.ToInt32(Console.ReadLine());
// Console.WriteLine(Fibonacci(number));