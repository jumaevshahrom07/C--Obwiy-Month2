// Task1

// int a = Convert.ToInt32(Console.ReadLine());
// int [] arr = new int [a];
// for (int i = 0; i < a; i++)
// {
//     arr[i] = Convert.ToInt32(Console.ReadLine());
// }

// int cnt = 0;
// for (int i = 0; i < a - 1; i++)
// {
//     if (arr[i] == arr[i + 1])
//     {
//         cnt++;
//     }
// }
// Console.WriteLine($"[{cnt}]");


// Task2

// int a = Convert.ToInt32(Console.ReadLine());
// int [] arr = new int [a];
// for (int i = 0; i < a; i++)
// {
//     arr[i] = Convert.ToInt32(Console.ReadLine());
// }

// int b = Convert.ToInt32(Console.ReadLine());
// for (int i = 0; i < a; i++)
// {
//     if (i == b)
//     {
//         continue;
//     }
//     Console.Write(arr[i] + " ");
// }

// Task3

// int min = int.MaxValue;
// int max = int.MinValue;
// int minIndex = 0;
// int maxIndex = 0;
// int a = Convert.ToInt32(Console.ReadLine());
// int [] arr = new int [a];
// for (int i = 0; i < a; i++)
// {
//     arr[i] = Convert.ToInt32(Console.ReadLine());
// }

// for (int i = 0; i < a; i++)
// {
//     if (arr[i] < min)
//     {
//         min = arr[i];
//         minIndex = i;
//     }

//     if (arr[i] > max)
//     {
//         max = arr[i];
//         maxIndex = i;
//     }
// }

// int start = Math.Min(minIndex, maxIndex);
// int end = Math.Max(minIndex, maxIndex);

// for (int i = start; i <= end; i++)
// {
//     Console.Write(arr[i] + " ");
// }


// Task4

// int a = Convert.ToInt32(Console.ReadLine());
// int [] arr = new int [a];
// for (int i = 0; i < a; i++)
// {
//     arr[i] = Convert.ToInt32(Console.ReadLine());
// }
// for (int i = 0; i < a; i++)
// {
//     if (arr[i] > 0)
//     {
//         arr[i] = 0;
//     }
//     Console.Write(arr[i] + " ");
// }


// Task5

// int cnt = 0;
// int a = Convert.ToInt32(Console.ReadLine());
// int [] arr = new int [a];
// for (int i = 0; i < a; i++)
// {
//     arr[i] = Convert.ToInt32(Console.ReadLine());
// }
// int b = Convert.ToInt32(Console.ReadLine());
// for (int i = 0; i < a; i++)
// {
//     if(arr[i] == b)
//     {
//         cnt++;
//     } 
// }
// Console.WriteLine($"[{cnt}]");


// void Fibonacci(int n)
// {
//     int a = 0;
//     int b = 1;

//     for (int i = 0; i < n; i++)
//     {
//         Console.Write(a + " "); 
//         int c = a + b;    
//         a = b;               
//         b = c;     
//     }
// }

// int n = Convert.ToInt32(Console.ReadLine());
// Fibonacci(n); 


// int SumOfDigits(int n)
// {
//     int sum = 0;
//     for (int i = n; i > 0; i /= 10)
//     {
//         int x = i % 10;
//         sum += x;
//     }
//     return sum;
// }

// int a = Convert.ToInt32(Console.ReadLine());
// Console.WriteLine(SumOfDigits(a));

// void Swap(ref int a, ref int b)
// {
//     int domik = a;
//     a = b;
//     b = domik;
// }

// int a = Convert.ToInt32(Console.ReadLine());
// int b = Convert.ToInt32(Console.ReadLine());

// Swap(ref a, ref b);
// Console.WriteLine($"x = {a}");
// Console.WriteLine($"y = {a}");



// void Fibonacci(int n)
// {
//     int a = 0;
//     int b = 1;
//     for (int i = 0; i < n; i++)
//     {
//         Console.Write(a + " ");
//         int c = a + b;
//         a = b;
//         b = c;
//     }
// }

// int x = Convert.ToInt32(Console.ReadLine());
// Fibonacci(x);