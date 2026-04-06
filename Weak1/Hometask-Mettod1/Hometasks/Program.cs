// Task1
// int EvenCount(int n)
// {
//     int count = 0;
//     for (int i = n; i > 0; i /= 10)
//         {
//             if ((i % 10) % 2 == 0)
//             count++;
//         }
//         return count;
// }

// int OddCount(int n)
// {
//     int count = 0;
//     for (int i = n; i > 0; i /= 10)
//         {
//             if ((i % 10) % 2 != 0)
//             count++;
//         }
//         return count;
// }

// int DigitCount(int n)
// {
//     int count = 0;
//     for (int i = n; i > 0; i /= 10)
//     {
//         count++;
//     }
//     return count;
// }

// int SumDigit(int n)
// {
//     int sum = 0;
//     for (int i = n; i > 0; i /= 10)
//     {  
//         sum += i % 10;
//     }
//     return sum;
// }

// int number = Convert.ToInt32(Console.ReadLine());
// Console.WriteLine("Even digits: " + EvenCount(number));
// Console.WriteLine("Odd digits: " + OddCount(number));
// Console.WriteLine("Number of digits: " + DigitCount(number));
// Console.WriteLine("Sum of digits: " + SumDigit(number));



// Task2-----------------------------------------------------
// int Add(int a, int b)
// {
//     return a + b;
// }

// int Subtract(int a, int b)
// {
//     return a - b;
// }

// int Multiply(int a, int b)
// {
//     return a * b;
// }

// int Division(int a, int b)
// {
//     return a / b;
// }

// int a = Convert.ToInt32(Console.ReadLine());
// int b = Convert.ToInt32(Console.ReadLine());
// Console.WriteLine("Add : " + Add(a, b));
// Console.WriteLine("Subtract : " + Subtract(a, b));
// Console.WriteLine("Multiply : " + Multiply(a, b));
// Console.WriteLine("Division : " + Division(a, b));



// Task3--------------------------------------------------

// int MinDigits(int n)
// {
//     int min = int.MaxValue;
//     for  (int i = n; i > 0; i /= 10)
//     {
//         int x = i % 10;
//         if (x < min)
//         {
//             min = x;
//         }
//     }
//     return min;
// }

// int MaxDigits(int n)
// {
//     int max = int.MinValue;
//     for  (int i = n; i > 0; i /= 10)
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
// Console.WriteLine($"{MinDigits(n)} + {MaxDigits(n)} = {MinDigits(n) + MaxDigits(n)}");


// Task4-----------------------------------------------------

// int Pow(int x, int y)
// {
//     int result = 1;
//     for (int i = 0; i < y; i++)
//     {
//         result = result * x;
//     }
//     return result;
// }

// int x = Convert.ToInt32(Console.ReadLine());
// int y = Convert.ToInt32(Console.ReadLine());
// Console.WriteLine(Pow(x, y));


// Task5-------------------------------------------------

// void  Swap(ref int a, ref int b)
// {
//     int domik = a;
//     a = b;
//     b = domik;
// }

// int a = Convert.ToInt32(Console.ReadLine());
// int b = Convert.ToInt32(Console.ReadLine());
// Swap(ref a, ref b);
// Console.WriteLine($"a = {a}");
// Console.WriteLine($"b = {b}");


// Task6-----------------------------------------------------

// int Divisors(int x)
// {

//     for (int i = 1; i <= x; i++)
//     {
//         if (x % i == 0)
//         {
//            Console.Write(i + " ");
//         }
//     }
//     return 0;
// }

// int x = Convert.ToInt32(Console.ReadLine());
// Console.WriteLine(Divisors(x));


// variyanti2
// void Divisors(int x)
// {
//     for (int i = 1; i <= x; i++)
//     {
//         if (x % i == 0)
//         {
//             Console.Write(i + " ");
//         }
//     }
// }

// int x = Convert.ToInt32(Console.ReadLine());
// Divisors(x);


// Task7----------------------------------------------------

// void IncrementArrayElements(int[] array, ref int value)
// {
//     for (int i = 0; i < array.Length; i++)
//     {
//         array[i] += value;
//     }
// }

// Console.WriteLine("Raqamhoi massiv az chandto iborat bowand?");
// int n = Convert.ToInt32(Console.ReadLine());

// int[] arr = new int[n];

// Console.WriteLine("Doxil mekunem");
// for (int i = 0; i < n; i++)
// {
//     arr[i] = Convert.ToInt32(Console.ReadLine());
// }

// Console.WriteLine("Chand adadi ziyod wavand");
// int value = Convert.ToInt32(Console.ReadLine());

// IncrementArrayElements(arr, ref value);

// Console.WriteLine("Resultat: " + string.Join(", ", arr));

// Variyanti2
// void IncrementArrayElements(int[] array, int value)
// {
//     for (int i = 0; i < array.Length; i++)
//     {
//         array[i] = array[i] + value;
//     }
// }

// int[] arr = new int[] {1, 2, 3, 4};
// int b = 5;
// IncrementArrayElements(arr, b);
// foreach (var item in arr)
// {
//     Console.Write(item + " ");
// }

// Task8---------------------------------------------------

// int MinNumber(int a, int b, int c, int d)
// {
//     int min1 = Math.Min(a, b);

//     int min2 = Math.Min(c, d);

//     int min3 = Math.Min(min1, min2);

//     return min3;
// }

// int a = Convert.ToInt32(Console.ReadLine());
// int b = Convert.ToInt32(Console.ReadLine());
// int c = Convert.ToInt32(Console.ReadLine());
// int d = Convert.ToInt32(Console.ReadLine());

// Console.WriteLine(MinNumber(a, b, c, d));


// Variyanti2
// int MinNumber(int a, int b, int c, int d)
// {
//     if (a < b && a < c && a < d)
//     {
//         return a;
//     }

//     else if (b < a && b < c &&  b < d)
//     {
//         return b;
//     }

//     else if (c < a && c < b && c < d)
//     {
//         return c;
//     }

//     else
//     {
//         return d;
//     }
// }

// int a = Convert.ToInt32(Console.ReadLine());
// int b = Convert.ToInt32(Console.ReadLine());
// int c = Convert.ToInt32(Console.ReadLine());
// int d = Convert.ToInt32(Console.ReadLine());

// Console.WriteLine(MinNumber(a, b, c, d));


// Task9-----------------------------------------------------

// int Min(int val1, int val2)
// {
//     int min = Math.Min(val1, val2);
//     return min;
// }

// int x = Convert.ToInt32(Console.ReadLine());
// int y = Convert.ToInt32(Console.ReadLine());
// Console.WriteLine(Min(x, y));


// Variyanti2

// int Min(int val1, int val2)
// {
//     if (val1 < val2)
//     {
//         return val1;
//     }

//     else
//     {
//         return val2;
//     }
// }

// int val1 = Convert.ToInt32(Console.ReadLine());
// int val2 = Convert.ToInt32(Console.ReadLine());
// Console.WriteLine(Min(val1, val2));


// Task10----------------------------------------------------

// int Max(int val1, int val2)
// {
//     if (val1 > val2)
//     {
//         return val1;
//     }

//     else
//     {
//         return val2;
//     }
// }

// int val1 = Convert.ToInt32(Console.ReadLine());
// int val2 = Convert.ToInt32(Console.ReadLine());
// Console.WriteLine("Maximum " + Max(val1, val2));