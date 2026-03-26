using System;

namespace lesson_14_hometask;

public class Dog : Animal
{
    public override void Eat()
    {
        System.Console.WriteLine($"{Name} is eating!");
    }
}
