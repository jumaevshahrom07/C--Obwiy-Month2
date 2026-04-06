using Task2;

Task2.Stack<int> stack = new Task2.Stack<int>();

stack.Push(10);
stack.Push(20);
stack.Push(30);

Console.WriteLine("Peak: " + stack.Peek());

Console.WriteLine("Pop: " + stack.Pop());
Console.WriteLine("Pop: " + stack.Pop());

Console.WriteLine("Peak: " + stack.Peek());