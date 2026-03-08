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






        }
    }
}
