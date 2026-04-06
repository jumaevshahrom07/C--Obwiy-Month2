int ReadInt()
{
    return Convert.ToInt32(Console.ReadLine());
}

// int max = int.MinValue;

// for (;;)
// {
//     int num = Convert.ToInt32(Console.ReadLine());
//     if (num == 0)
//     {
//         break;
//     }

//     if (num > max)
//     {
//         max = num;
//     }
// }
// Console.WriteLine(max);


// double a = Convert.ToDouble(Console.ReadLine());
// int n = Convert.ToInt32(Console.ReadLine());
// double sum = 0;

// for (int i = 0; i <= n; i++)
// {
//     sum+=Math.Pow(a, i);
// }

// Console.WriteLine(sum);1+2


// int sum = 0;
// for (; ; )
// {
//     int a = ReadInt();
//     if (a == 0)
//     {
//         int b = ReadInt();
//         if (b == 0)
//         {
//             break;
//         }
//         sum+=b;
//     }
//     sum+=a;
// }
// Console.WriteLine(sum);


// int a = ReadInt();
// int[] arr = new int [a];
// for (int i = 0; i < a; i++)
// {
//     arr[i] = Convert.ToInt32(Console.ReadLine());
// }
// for (int i = 0; i < a - 1; i++)
// {
//     if ((arr[i] > 0 && arr[i+1] > 0) || (arr[i] < 0 && arr[i+1] < 0))
//     {
//         Console.WriteLine("YES");
//         return;
//     }
// }
// Console.WriteLine("NO");

