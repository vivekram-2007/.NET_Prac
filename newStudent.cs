using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

internal class Student
{
    // Fields
    public string Name;
    public int Age;
    public int enrollmentNo;
    public string course;

    // Constructor
    public Student(string n, int a, int e, string c)
    {
        Name = n;
        Age = a;
        enrollmentNo = e;
        course = c;
    }

    // Method
    public void display()
    {
        Console.WriteLine("----- -------------- -----");
        Console.WriteLine("Name          : " + Name);
        Console.WriteLine("Age           : " + Age);
        Console.WriteLine("Enrollment No : " + enrollmentNo);
        Console.WriteLine("Course        : " + course);
    }

    static void Main()
    {
        Student s1 = new Student("Jasmine", 20, 101, "Computer Engineering");
        s1.display();

        Console.WriteLine();

        Student s2 = new Student("Vivek", 21, 102, "Information Technology");
        s2.display();

        Student s3 = new Student("surya", 22, 103, "Information Technology");
        s3.display();

        Student s4 = new Student("Ram", 23, 104, "Information Technology");
        s4.display();

        Student s5 = new Student("Sunandha", 21, 143, "Information Technology");
        s5.display();
    }
}