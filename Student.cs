using System;

namespace lesson_14_hometask;

public class Student : Person
{
    public Student(string name) : base(name)
    {
    }
    public string Study()
    {
        return $"{Name} is studying!";
    }
    public override string ToString()
    {
        return base.ToString();
    }
}
