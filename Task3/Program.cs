using System;

namespace CombinedApp
{
    public class Printer
    {
        public void Print(string message)
        {
            Console.WriteLine($"Message: {message}");
        }

        public void Print(int number)
        {
            Console.WriteLine($"Number: {number}");
        }

        public void Print(string message, int count)
        {
            for (int i = 0; i < count; i++)
            {
                Console.WriteLine($"Message {i + 1}: {message}");
            }
        }
    }

    public class Teacher
    {
        public string Name { get; set; }

        public virtual void Teaching()
        {
            Console.WriteLine("Teacher teaches in English");
        }

        public void SalaryInfo()
        {
            Console.WriteLine("Teacher salary information is confidential.");
        }
    }

    public class NepaliTeacher : Teacher
    {
        public override void Teaching()
        {
            Console.WriteLine("Nepali Teacher teaches in Nepali");
        }
    }

    public class EnglishTeacher : Teacher
    {
    }

    class Program
    {
        static void Main(string[] args)
        {
            Printer myPrinter = new Printer();
            myPrinter.Print("Hello, world!");
            myPrinter.Print(12345);
            myPrinter.Print("Repeat this", 3);

            NepaliTeacher nepaliTeacher = new NepaliTeacher();
            nepaliTeacher.Name = "Mr. Binaya";
            Console.WriteLine($"Name: {nepaliTeacher.Name}");
            nepaliTeacher.Teaching();
            nepaliTeacher.SalaryInfo();

            EnglishTeacher englishTeacher = new EnglishTeacher();
            englishTeacher.Name = "Ms. Kushal";
            Console.WriteLine($"Name: {englishTeacher.Name}");
            englishTeacher.Teaching();
            englishTeacher.SalaryInfo();
        }
    }
}
