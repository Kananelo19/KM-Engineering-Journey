// See https://aka.ms/new-console-template for more information
Console.WriteLine("What is your name?");
string firstName = Console.ReadLine() ?? "";

Console.WriteLine("What is your last name?");
string lastName = Console.ReadLine() ?? "";

Console.WriteLine("What is your age?");
int age = Convert.ToInt32(Console.ReadLine());
int futureAge = age + 5;

Console.WriteLine($"Hello, {firstName} {lastName}!");
Console.WriteLine($"You are {age} years old.");
Console.WriteLine($"In 5 years, you will be {futureAge} years old."); 
if (age < 18)
{
    Console.WriteLine("Status: Minor");

}
else if (age >= 18)
{
    Console.WriteLine("Status: Adult");

}
