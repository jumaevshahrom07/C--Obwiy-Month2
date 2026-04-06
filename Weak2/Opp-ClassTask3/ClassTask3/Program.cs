// using ClassTask3;

// Console.WriteLine("Enter first number : ");
// int a = Convert.ToInt32(Console.ReadLine());

// Console.WriteLine("Enter second number : ");
// int b = Convert.ToInt32(Console.ReadLine());
// Calculator calculator = new Calculator(a, b);

// Console.WriteLine("Choose operation: +  -  *  /");
// char c = Convert.ToChar(Console.ReadLine());

// switch (c)
// {
//     case '+':
//     Console.WriteLine(calculator.Sum());
//     break;

//     case '-':
//     Console.WriteLine(calculator.Subtract());
//     break;

//     case '*':
//     Console.WriteLine(calculator.Multiplication());
//     break;

//     case '/':
//     Console.WriteLine(calculator.Division());
//     break;

//     default:
//     System.Console.WriteLine("Wrong Operation");
//     break;
// }


using ClassTask3;

User[] users = new User[4];
users[0] = new User("Shahrom", "Jumaev", "shom", "0770");
users[1] = new User("Akbar", "Jumaev", "akbar", "1111");
users[2] = new User("Abdulloh", "Jumaev", "abdulloh13", "2222");
users[3] = new User("Abdurahmon", "Jumaev", "abdurahmon19", "3333");

for (;;)
{
    
    string username = Console.ReadLine();

    
    string password = Console.ReadLine();

    foreach (var user in users)
    {
        user.Login(username, password);
    }
}
