// Task1

// int a;
// a = Convert.ToInt32(Console.ReadLine());
// int [] arr = new int [a];
// for (int i = 0; i < a; i++)
// {
//     arr[i] = Convert.ToInt32(Console.ReadLine());
// }
// for (int i = 0; i < a; i++)
// {
//     Console.Write(arr[i] + " ");
// }

// Task2

// int a = Convert.ToInt32(Console.ReadLine());
// int [] arr = new int[a];
// for (int i = 0; i < a; i++)
// {
//     arr[i] = Convert.ToInt32(Console.ReadLine());
// }

// Console.WriteLine(arr[0]);

// Task3

// int a = Convert.ToInt32(Console.ReadLine());
// int [] arr = new int[a];
// for (int i = 0; i < a; i++)
// {
//     arr[i] = Convert.ToInt32(Console.ReadLine());
// }

// Console.WriteLine(arr[a - 1]);

// Task4

// int a = Convert.ToInt32(Console.ReadLine());
// int[] arr = new int [a];
// for (int i = 0; i < a; i++)
// {
//     arr[i] = Convert.ToInt32(Console.ReadLine());
// }
// for (int i = 0; i < a; i++)
// {
//     if (arr[i] % 2 != 0)
//     {
//         Console.WriteLine(i);
//     }
// }

// Task5

// int sum = 0;
// int a = Convert.ToInt32(Console.ReadLine());
// int[] arr = new int [a];
// for (int i = 0; i < a; i++)
// {
//     arr[i] = Convert.ToInt32(Console.ReadLine());
// }
// for (int i = 0; i < a; i++)
// {
//     sum+=arr[i];
// }
// Console.WriteLine(sum);

// Task6

// int a = Convert.ToInt32(Console.ReadLine());
// int[] arr = new int [a];
// for (int i = 0; i < a; i++)
// {
//     arr[i] = Convert.ToInt32(Console.ReadLine());
// }
// for (int i = 0; i < a; i++)
// {
//     if (arr[i] % 2 == 0)
//     {
//         Console.WriteLine(arr[i]);
//     }
// }

// Task7

// int a = Convert.ToInt32(Console.ReadLine());
// int[] arr = new int [a];
// for (int i = 0; i < a; i++)
// {
//     arr[i] = Convert.ToInt32(Console.ReadLine());
// }
// for (int i = 0; i < a; i++)
// {
//     if (arr[i] % 2 != 0)
//     {
//         Console.WriteLine(arr[i]);
//     }
// }

// Task8

// int min = int.MaxValue;
// int a = Convert.ToInt32(Console.ReadLine());
// int [] arr = new int[a];
// for (int i = 0; i < a; i++)
// {
//     arr[i] = Convert.ToInt32(Console.ReadLine());
// }
// for (int i = 0; i < a; i++)
// {
//     if (arr[i] < min)
//     {
//         min = arr[i];
//     }
// }
// Console.WriteLine(min);

// Task9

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

// Task10

// int a = Convert.ToInt32(Console.ReadLine());
// int [] arr = new int[a];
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
//     Console.WriteLine(arr[i]);
// }

// Task11

// int a = Convert.ToInt32(Console.ReadLine());
// int [] arr = new int[a];
// for (int i = 0; i < a; i++)
// {
//     arr[i] = Convert.ToInt32(Console.ReadLine());
// }
// for (int i = a - 1; i >= 0; i--)
// {
//     Console.Write(arr[i] + " ");
// }

// Task11-Variyanti-2

// int a = Convert.ToInt32(Console.ReadLine());
// int [] arr = new int[a];
// for (int i = 0; i < a; i++)
// {
//     arr[i] = Convert.ToInt32(Console.ReadLine());
// }
// Array.Reverse(arr);
// for (int i = 0; i < a; i++)
// {
//     Console.WriteLine(arr[i] + " ");
// }

// Task12

// int max = int.MinValue;
// int a = Convert.ToInt32(Console.ReadLine());
// int [] arr = new int [a];
// for (int i = 0; i < a ; i++)
// {
//     arr[i] = Convert.ToInt32(Console.ReadLine());
// }
// for (int i = 0 ; i < a; i++)
// {
//     if (arr[i] > max)
//     {
//         max = arr[i];
//     }
// }
// Console.WriteLine(max);

// Task13

// int cnt = 0;
// int a = Convert.ToInt32(Console.ReadLine());
// int [] arr = new int [a];
// for (int i = 0; i < a ; i++)
// {
//     arr[i] = Convert.ToInt32(Console.ReadLine());
// }
// int b = Convert.ToInt32(Console.ReadLine());
// for (int i = 0 ; i < a; i++)
// {
//     if (arr[i] == b)
//     {
//         cnt++;
//     }
// }
// Console.WriteLine(cnt);

// Task14

// int z = 1;
// int a = Convert.ToInt32(Console.ReadLine());
// int [] arr = new int [a];
// for (int i = 0; i < a ; i++)
// {
//     arr[i] = Convert.ToInt32(Console.ReadLine());
//     z*=arr[i];
// }
// for (int i = 0 ; i < a - 1; i++)
// {
//     Console.Write(arr[i] + "*");
// }
// Console.Write(arr[a - 1] + "=" + z);

// Task15

// int a = Convert.ToInt32(Console.ReadLine());
// int [] arr = new int [a];
// for (int i = 0; i < a ; i++)
// {
//     arr[i] = Convert.ToInt32(Console.ReadLine());
// }
// for (int i = 0 ; i < a - 1; i++)
// {
//     if (arr[i] > 0 && arr[i + 1] > 0 || arr[i] < 0 && arr[i + 1] < 0) 
//     {
//         Console.WriteLine("YES");
//         return;
//     }
// }
// Console.WriteLine("NO");








// Array(2)
// Task1

// int cnt = 0;
// int a = Convert.ToInt32(Console.ReadLine());
// int [] arr = new int [a];
// for (int i = 0; i < a ; i++)
// {
//     arr[i] = Convert.ToInt32(Console.ReadLine());
// }
// for (int i = 0 ; i < a - 1; i++)
// {
//     if (arr[i + 1] > arr[i])
//     {
//         cnt++;
//     }
// }
// Console.WriteLine(cnt);

// Task2

// int a, cnt = 0;
// a = Convert.ToInt32(Console.ReadLine());
// int [] arr = new int [a];
// for (int i = 0; i < a; i++)
// {
//     arr[i] = Convert.ToInt32(Console.ReadLine());
// }
// for (int i = 1; i < a; i++)
// {
//     if (arr[i] > arr[i - 1] && arr[i] > arr[i + 1])
//     {
//         cnt++;
//     }
// }
// Console.WriteLine(cnt);

// Task3

// int a, b;
// a = Convert.ToInt32(Console.ReadLine());
// int [] arr = new int [a];
// for (int i = 0; i < a; i++)
// {
//     arr[i] = Convert.ToInt32(Console.ReadLine());
// }
// for (int i = 1; i < a; i+=2)
// {
//     b = arr[i];
//     arr[i] = arr[i - 1];
//     arr[i - 1] = b;
// }
// for (int i = 0; i < a; i++)
// {
//     Console.Write(arr[i] + " ");//2 1 4 3 5
// }

// Task4

// int a;
// a = Convert.ToInt32(Console.ReadLine());
// int [] arr = new int [a];
// for (int i = 0; i < a; i++)
// {
//     arr[i] = Convert.ToInt32(Console.ReadLine());
// }
// Console.Write(arr[a - 1] + " ");
// for (int i = 0; i < a - 1; i++)
// {
//     Console.Write(arr[i] + " ");
// }

// Task5

// int max = int.MinValue;
// int a = Convert.ToInt32(Console.ReadLine());
// int[] arr = new int [a];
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

// Task7

// int min = int.MaxValue;
// int a = Convert.ToInt32(Console.ReadLine());
// int [] arr = new int [a];
// for (int i = 0; i < a; i++)
// {
//     arr[i] = Convert.ToInt32(Console.ReadLine());
// }
// for (int i = 0; i < a; i++)
// {
//     if (arr[i] > 0 && arr[i] < min)
//     {
//         min = arr[i];
//     }
// }
// Console.WriteLine(min);

// Task8

// int min = int.MaxValue;
// bool f = false;
// int a = Convert.ToInt32(Console.ReadLine());
// int [] arr = new int [a];
// for (int i = 0; i < a; i++)
// {
//     arr[i] = Convert.ToInt32(Console.ReadLine());
// }
// for (int i = 0; i < a; i++)
// {
//     if (arr[i] % 2 != 0 && arr[i] < min)
//     {
//         f = true;
//         min = arr[i];
//     }
// }
// if (f == false)
// {
//     Console.WriteLine(0);
// }
// else
// {
//     Console.WriteLine(min);
// }