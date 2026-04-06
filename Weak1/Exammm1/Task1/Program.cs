// Task1
// int number = Convert.ToInt32(Console.ReadLine());
// int [] arr = new int[number];
// for (int i = 0; i < number; i++)
// {
//     arr[i] = Convert.ToInt32(Console.ReadLine());
// }

// int sum = 0;
// for (int i = 0; i < number; i++)
// {
//     if (arr[i] % 2 == 0)
//     {
//         sum++;
//     }
// }
// Console.WriteLine(sum);

// Task2 -

int n = Convert.ToInt32(Console.ReadLine());
int[] nums = new int[n];

for(int i = 0; i < n; i++)
{
    nums[i] = Convert.ToInt32(Console.ReadLine());
}

nums.Sort();
int max = int.MinValue;
for(int i = nums.Length - 1; i >= 0; i--)
{
    if(nums[i] > max)
    {
        max = nums[i];
    }
}
Console.WriteLine();
for(int i = nums.Length - 1; i >= 0; i--)
{
    if(nums[i] < max)
    {
        Console.WriteLine(nums[i]);
        break;
    }
}


// Task3 --

// int a = Convert.ToInt32(Console.ReadLine());
// int [] arr = new int [a];
// for (int i = 0; i < a; i++)
// {
//     arr[i] = Convert.ToInt32(Console.ReadLine());
// }
// int count = 0;
// int adad = 0;
// for (int i = 0; i < a; i++)
// {
//     count++;
//     adad+=arr[i];
// }

// int average = adad / count;

// for (int i = 0; i < a; i++)
// {
//     if (arr[i] > average)
//     {
//         System.Console.Write(arr[i] + " ");
//     }
// }

// Task4 --

// int max = int.MinValue;
// int a = Convert.ToInt32(Console.ReadLine());
// int [] arr = new int[a];
// for (int i = 0; i < a; i++)
// {
//     arr[i] = Convert.ToInt32(Console.ReadLine());
// }

// for (int i = 0; i < a; i++)
// {
//     if (arr[i] > max)
//     {
//         max = arr[i];
//     }
// }
// Console.WriteLine(max);

// Task5 -



// Task6 --
// int a = Convert.ToInt32(Console.ReadLine());
// Console.WriteLine(IsPrime(a));

// int FindMax(int a, int b, int c)
// {
//     if (a > b && b > c)
//     {
//         return a;
//     }

//     else if (b > a && b > c)
//     {
//         return b;
//     }

//     else
//     {
//         return c;
//     }
// }
// int a = Convert.ToInt32(Console.ReadLine());
// int b = Convert.ToInt32(Console.ReadLine());
// int c = Convert.ToInt32(Console.ReadLine());
// Console.WriteLine(FindMax(a, b, c));

// Task7 -

// int a = Convert.ToInt32(Console.ReadLine());
// int [] arr = new int [a];
// for (int i = 0; i < a; i++)
// {
//     arr[i] = Convert.ToInt32(Console.ReadLine());
// }

// int cnt = 0;
// for (int i = 0; i < a; i++)
// {
//     if (arr[i] > 0)
//     {
//         cnt++;
//     }
// }
// Console.Write(cnt + " ");



// int CountPositive(int[] numbers)
// {
//     int cnt=0;
//     int[] NewNumber=new int[numbers.Length];
//     for(int i=0; i<numbers.Length; i++)
//     {
//         if (numbers[i] > 0)
//         {
//             cnt++;
//         }
//     }
//     return cnt;
// }

// int[] numbers = { -1, 2, -3, 4, 6 };

// int result = CountPositive(numbers);

// Console.WriteLine(result);

// Task8

// bool Contains(int[] arr, int value)
// {
//     for (int i = 0; i < arr.Length; i++)
//     {
//         if (arr[i] == value)
//             return true;
//     }

//     return false;
// }

// int[] numbers = { 3, 7, 10, 2 };

// bool result = Contains(numbers, 7);

// Console.WriteLine(result);

// Task9 --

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

// Task10 --

// int CountDigits(int n)
// {
//     int cnt = 0;
//     for (int i = n; i > 0; i /= 10)
//     {
//         cnt++;
//     }
//     return cnt;
// }

// int a = Convert.ToInt32(Console.ReadLine());
// Console.WriteLine(CountDigits(a));

// 7 8 5 

