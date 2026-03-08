using System.Diagnostics;

namespace ForthApp
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Q1 : Day of the Week
            //Console.Write("Enter a day number (0-6): ");
            //int dayNumber = int.Parse(Console.ReadLine()!);

            //if (Enum.IsDefined(typeof(DayOfWeek), dayNumber))
            //{
            //    DayOfWeek day = (DayOfWeek)dayNumber;

            //    Console.WriteLine($"Day: {day}");

            //    switch (day)
            //    {
            //        case DayOfWeek.Saturday:
            //        case DayOfWeek.Sunday:
            //            Console.WriteLine("It's the Weekend");
            //            break;
            //        default:
            //            Console.WriteLine("It's a Workday");
            //            break;
            //    }
            //}
            //else
            //{
            //    Console.WriteLine("Invalid number! Enter 0-6 only.");
            //}

            #endregion

            #region Q2 : Array Statistics

            //Console.Write("enter array size: ");
            //int size = int.Parse(Console.ReadLine()!);

            //int[] numbers = new int[size];

            //for (int i = 0; i < numbers.Length; i++)
            //{
            //    Console.Write($"Enter element [{i + 1}]: ");
            //    numbers[i] = int.Parse(Console.ReadLine()!);
            //}

            //int Sum = 0;
            //int Max = numbers[0];
            //int Min = numbers[0];

            //for (int i = 0; i < numbers.Length; i++)
            //{
            //    Sum += numbers[i];

            //    if (numbers[i] > Max)
            //        Max = numbers[i];

            //    if (numbers[i] < Min)
            //        Min = numbers[i];
            //}

            //double Average = Sum / size;

            //Console.WriteLine($"Sum     = {Sum}");
            //Console.WriteLine($"Average = {Average}");
            //Console.WriteLine($"Max     = {Max}");
            //Console.WriteLine($"Min     = {Min}");

            //for (int i = size - 1; i >= 0; i--)
            //{
            //    Console.Write(numbers[i]);
            //    if (i != 0) Console.Write(", ");
            //}


            #endregion

            #region Q3 : Student Grades Matrix

            //int[,] grades = new int[3, 4];

            //for (int student = 0; student < 3; student++)
            //{
            //    Console.WriteLine($"student {student + 1} grades: ");
            //    for(int subject = 0;subject < 4; subject++)
            //    {
            //        Console.WriteLine($"subject {subject + 1}: ");
            //        grades[student,subject] = int.Parse(Console.ReadLine()!);
            //    }
            //}

            //int totalall = 0;

            //for (int student = 0;student < 3; student++)
            //{
            //    int studentsum = 0;

            //    for(int subject = 0; subject < 4; subject++)
            //    {
            //        studentsum += grades[student, subject];
            //    }
            //    double studentAvg = (double) studentsum / 4;
            //    totalall += studentsum;

            //    Console.WriteLine($"Student {student + 1} Average: {studentAvg:F2}");
            //}

            //double classAverage = (double)totalall / (3 * 4);
            //Console.WriteLine($"Class Average: {classAverage:F2}");

            #endregion

            #region Q4 : Basic Calculator Functions

            //static double Add(double a, double b) => a + b;
            //static double Subtract(double a, double b) => a - b;
            //static double Multiply(double a, double b) => a * b;

            //static double Divide(double a, double b)
            //{
            //    if (b == 0) 
            //    {
            //        Console.WriteLine("Error: Cannot divide by zero!");
            //        return double.NaN; // Not a number , must be return double Bec.its required
            //    }
            //    return a / b;
            //}

            //Console.Write("Enter first number: ");
            //double num1 = double.Parse(Console.ReadLine());

            //Console.Write("Enter second number: ");
            //double num2 = double.Parse(Console.ReadLine());

            //Console.Write("Enter operation (+, -, *, /): ");
            //char op = Console.ReadLine()![0]; // put [0] to take first char in word ,if user write "+4*" ,take + 

            //double result = op switch
            //{
            //    '+' => Add(num1, num2),
            //    '-' => Subtract(num1, num2),
            //    '*' => Multiply(num1, num2),
            //    '/' => Divide(num1, num2),
            //    _ => throw new Exception("Invalid Opeartor")
            //};

            //Console.WriteLine($"Result: {result}");

            #endregion

            #region Q5 : Circle Calculator with out

            //static void CalculateCircle(double radius , out double Area , out double Circumference)
            //{
            //    Area = Math.PI * radius * radius;
            //    Circumference = 2 * Math.PI * radius;
            //}

            //Console.Write("Enter raduis: ");
            //double raduis = double.Parse(Console.ReadLine());

            //CalculateCircle(raduis, out double area, out double circumference);
            //Console.WriteLine($"Area          = {area:F2}");
            //Console.WriteLine($"Circumference = {circumference:F2}");

            #endregion

            #region Build a mini Student Grade Manager that combines all three topics.

            //static Grade GetGrade(int score)
            //{
            //    if (score >= 90) return Grade.A;
            //    if (score >= 80) return Grade.B;
            //    if (score >= 70) return Grade.C;
            //    if (score >= 60) return Grade.D;
            //    return Grade.F;
            //}

            //static double CalculateAverage(int[] scores)
            //{
            //    int sum = 0;
            //    foreach (var score in scores)
            //    {
            //        sum += score;
            //    }
            //    return (double)sum / scores.Length;
            //}

            //static void GetMinMax(int[] scores, out int Min, out int Max)
            //{
            //    Min = scores[0];
            //    Max = scores[0];
            //    foreach (int score in scores)
            //    {
            //        if (score > Max) Max = score;
            //        if (score < Min) Min = score;
            //    }
            //}

            //int[] scores = new int[5];

            //for (int i = 0; i < scores.Length; i++)
            //{
            //    Console.WriteLine($"Enter score foe student {i + 1}: ");
            //    scores[i] = int.Parse(Console.ReadLine()!);
            //}
            //Console.WriteLine("\n--- Report ---");
            //for (int i = 0; i < 5; i++)
            //{
            //    Grade grade = GetGrade(scores[i]);
            //    Console.WriteLine($"Student {i + 1}:{scores[i]} -> Grade: {grade} ");
            //}

            //double average = CalculateAverage(scores);
            //GetMinMax(scores, out int min, out int max);

            //Console.WriteLine($"Average:       {average:F1}");
            //Console.WriteLine($"Highest Score: {max}");
            //Console.WriteLine($"Lowest Score:  {min}");

            #endregion
        }
    }
}
