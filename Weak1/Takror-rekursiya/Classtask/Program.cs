// Task1

// int FindMid(int a, int b, int c)
// {
//     if (a < b && a < c)
//     {
//         return a;
//     }

//     else if (b < a && b < c)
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

// Console.WriteLine(FindMid(a, b, c));

// Task2

// bool OdinakoviyZnak(int a, int b)
// {
//     bool f = false;
//     if (a > 0 && b > 0 || a < 0 && b < 0) f = true;
//     {
//         return f;
//     }
// }

// int a = Convert.ToInt32(Console.ReadLine());
// int b = Convert.ToInt32(Console.ReadLine());

// Console.WriteLine(OdinakoviyZnak(a, b));

// Task3

// int n = Convert.ToInt32(Console.ReadLine());

// int size = 0;

// for (int i = n; i > 0; i /= 10)
// {
//     size++;
// }

// int mid = size / 2;
// for (int i = 1; i <= mid; i++)
// {
//     n/=10;
// }

// System.Console.WriteLine(n % 10);

// Task5

// int Sum(int a)
// {
//     if (a < 10)
//     {
//         return a;
//     }

//     else
//     {
//         return a % 10 + Sum(a / 10);
//     }
// }

// int a = Convert.ToInt32(Console.ReadLine());
// Console.WriteLine(Sum(a));

// Task7

// int Pow(int a, int b)
// {
//     if (b == 0)
//     return 1;

//     return a * Pow(a, b - 1);
// }

// Console.Write("Input the base value: ");
// int a = Convert.ToInt32(Console.ReadLine());

// Console.Write("Input the exponent: ");
// int b = Convert.ToInt32(Console.ReadLine());

// int result = Pow(a, b);

// Console.WriteLine("The value of " + a + " to the power of " + b + " is : " + result);


// Task4

// bool IsPalindrom(string str, int start, int end) 
// {
//     if (start >= end)
//     {
//         return true;
//     }

//     else if (str[start] != str[end]) 
//     {
//         return false;
//     }

//     return IsPalindrom(str, start+1, end-1);
// }
// //RADAR LEVEL MADAM
// string text = "RADAR";
// bool result = IsPalindrom(text, 0, text.Length - 1);

// if (result)
// {
//     System.Console.WriteLine("Palindrom");
// }
// else
// {
//     System.Console.WriteLine("Not palindrom");
// }

string Rev(string str, int a)
{
    if (a < 0)
    {
        return "";
    }

   
    return str[a] + Rev(str, a - 1);

}
string str = Console.ReadLine();
Console.Write(Rev(str, str.Length - 1));


int Fibonacci(int a)
{
    if(a == 0)
    {
        return 0;
    }

    if(a == 1)
    {
        return 1;
    }

    else
    {
        return Fibonacci(a-1) + Fibonacci(a-2);
    }
}
Console.Write("Input number of terms for the Fibonacci series : ");
int a = Convert.ToInt32(Console.ReadLine());
Console.Write("The Fibonacci series of 10 terms is : ");
for(int i = 0; i < a; i++)
{
    Console.Write(Fibonacci(i)+" ");
}



