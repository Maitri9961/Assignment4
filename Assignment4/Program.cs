// See https://aka.ms/new-console-template for more information
using Assignment4;

//Console.WriteLine("Hello, World!");

//MyStack<int> numStack = new MyStack<int>();
//numStack.Push(10);
//numStack.Push(20);
//numStack.Push(30);

//Console.WriteLine("Integer Stack Count: " + numStack.Count());
//Console.WriteLine("Popped item: " + numStack.Pop());
//Console.WriteLine("Count after Pop: " + numStack.Count());

//// String stack example
//MyStack<string> strStack = new MyStack<string>();
//strStack.Push("Hello");
//strStack.Push("World");

//Console.WriteLine("\nString Stack Count: " + strStack.Count());
//Console.WriteLine("Popped item: " + strStack.Pop());
//Console.WriteLine("Count after Pop: " + strStack.Count());

//Console.ReadLine();


MyList<int> numbers = new MyList<int>();

numbers.Add(10);
numbers.Add(20);
numbers.Add(30);
Console.WriteLine("Count after Add: " + numbers.Count());

numbers.InsertAt(25, 2);
Console.WriteLine("Element at index 2 after InsertAt: " + numbers.Find(2));

Console.WriteLine("Contains 20? " + numbers.Contains(20));

numbers.DeleteAt(1);
Console.WriteLine("Element at index 1 deleted, new count: " + numbers.Count());

int removedItem = numbers.Remove(0);
Console.WriteLine("Removed: " + removedItem);
Console.WriteLine("Count after Remove: " + numbers.Count());

numbers.Clear();
Console.WriteLine("Count after Clear: " + numbers.Count());

Console.ReadLine();