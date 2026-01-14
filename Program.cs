using System;

Console.WriteLine("Enter your name:");
string name = Console.ReadLine();
Console.WriteLine("How old are you?");
try
{
    int age = int.Parse(Console.ReadLine());
    int legalAge = 21;

    if (age < legalAge)
    {
        Console.WriteLine("You're a minor");
    }
    else
    {
        Console.WriteLine("You're an adult");
    }
 }
catch (FormatException)
{
Console.WriteLine("Invalid input. Please enter a valid number for age.");
}
