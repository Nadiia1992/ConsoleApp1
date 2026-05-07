using classPerson;
using System;
using System.Collections;
using System.Text;
using static System.Console;
namespace StudentClass;

public class Student : Person
{
    public double GPA { get; set; }

    public string GroupNumber { get; set; }

    public Student(string name, string surname, int age, string phone, double grade_point_average, string group_number)
        : base(name, surname, age, phone)
    {
        GPA = grade_point_average;
        GroupNumber = group_number;
    }

    public Student() : base()
    {
        GPA = 0;
        GroupNumber = "";
    }


    public override void Print()
    {
        base.Print();
        WriteLine($"Average : {GPA}, Group number: {GroupNumber}");
    }
}