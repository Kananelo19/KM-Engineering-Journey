// See https://aka.ms/new-console-template for more information
Console.WriteLine("What is your name?");
string firstName = Console.ReadLine() ?? "";

Console.WriteLine("What is your last name?");
string lastName = Console.ReadLine() ?? "";

Console.WriteLine("What is your age?");
string age = Console.ReadLine() ?? "";

Console.WriteLine($"Hello, {firstName} {lastName}!");
Console.WriteLine($"You are {age} years old.");