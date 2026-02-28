using Assignment_4.enums;
using System.Text.RegularExpressions;

namespace Assignment_4
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Q1
            //int day;
            //bool dayParsed = false;
            //DayOfWeek2 dayofWeek;
            //do
            //{
            //    Console.WriteLine("Enter A Day Number from 1-7");
            //    dayParsed = int.TryParse(Console.ReadLine(), out day);
            //} while (!dayParsed || day >= 7 || day <= 0);

            //dayofWeek = (DayOfWeek2)day;

            //switch (dayofWeek)
            //{
            //    case DayOfWeek2.Saturday:
            //        Console.WriteLine($"Day: {dayofWeek} \nIt's a Weekend");
            //        break;

            //    default:
            //        Console.WriteLine($"Day: {dayofWeek} \nIt's a Workday");
            //        break;
            //}
            #endregion

            #region Q2
            //int arrLength;
            ////Taking the length from the user
            //do
            //{
            //    Console.WriteLine("Enter the Length");
            //    bool isParsed = int.TryParse(Console.ReadLine(), out arrLength);
            //} while (arrLength == 0);

            //int[] arrByUser = new int[arrLength];
            //int number;
            //for (int i = 0; i < arrLength; i++)
            //{
            //    Console.Write($"enter element {i + 1}:");
            //    bool isParsed = int.TryParse(Console.ReadLine(), out number);
            //    do
            //    {
            //        arrByUser[i] = number;
            //    } while (!isParsed);
            //}
            ////getting sum
            //int sum = 0;
            //for (int i = 0; i < arrByUser.Length; i++)
            //{
            //    sum += arrByUser[i];
            //}

            ////getting avg
            //double avg = (double)sum / (double)arrByUser.Length;

            ////Getting max
            //int max = 0;
            //for (int i = 0; i < arrByUser.Length; i++)
            //{
            //    if (max < arrByUser[i])
            //    {
            //        max = arrByUser[i];
            //    }
            //}

            ////getting minimum
            //int min = max;
            //for (int i = 0; i < arrByUser.Length; i++)
            //{
            //    if (min > arrByUser[i])
            //    {
            //        min = arrByUser[i];
            //    }
            //}
            //Console.WriteLine("--------------------");
            //Console.WriteLine($"Array Length: {arrByUser.Length}\nMax: {max}\nMin: {min}\nSum: {sum}\nAvg: {avg}");
            ////printing array in reverse
            //Console.WriteLine("--------------------");
            //Console.WriteLine("Array in Reverse Order");
            //for (int i = arrByUser.Length - 1; i >= 0; i--)
            //{
            //    Console.Write($"{arrByUser[i]} ");
            //}
            //Console.WriteLine("--------------------");

            #endregion

            #region Q3
            //int[,] students = { { 10, 42, 32, 50 }, { 23, 43, 19, 40 }, { 6, 12, 45, 30 } };
            //double avg = 0;
            //int sum = 0;
            //for (int i = 0; i < students.GetLength(0); i++)
            //{
            //    Console.WriteLine($"Student {i + 1}:");
            //    for (int j = 0; j < students.GetLength(1); j++)
            //    {
            //        Console.WriteLine($"Grade for exam {j + 1}: {students[i, j]} ");
            //        //getting Sum
            //        sum += students[i, j];

            //        //getting Avg
            //        avg = (double)sum / students.GetLength(1);
            //    }
            //    if (sum >= 200)
            //    {
            //        Console.ForegroundColor = ConsoleColor.Green;
            //        Console.WriteLine($"Sum: {sum}");
            //        Console.ResetColor();
            //    }
            //    else if (sum < 200)
            //    {
            //        Console.ForegroundColor = ConsoleColor.Red;
            //        Console.WriteLine($"Sum: {sum}");
            //        Console.ResetColor();
            //    }

            //    Console.WriteLine($"Avg: {avg}");
            //    Console.WriteLine("======================");
            //}
            #endregion

            #region Part 3 - Q4
            //double number1;
            //double number2;
            //string operation;
            ////getting first number
            //while (true)
            //{
            //    Console.WriteLine("Enter First Number");
            //    bool isParsed = double.TryParse(Console.ReadLine(), out number1);
            //    if (isParsed)
            //    {
            //        break;
            //    }
            //}

            ////getting second number
            //while (true)
            //{
            //    Console.WriteLine("Enter Second Number");
            //    bool isParsed = double.TryParse(Console.ReadLine(), out number2);
            //    if (isParsed)
            //    {
            //        break;
            //    }
            //}

            ////Getting operation
            //double result;
            //while (true)
            //{
            //    Console.WriteLine("Enter Operation");
            //    operation = Console.ReadLine()!;
            //    switch (operation)
            //    {
            //        case "+":
            //            result = Add(number1, number2);
            //            Console.WriteLine($"Answer is: {result}");
            //            return;

            //        case "-":
            //            result = Subtract(number1, number2);
            //            Console.WriteLine($"Answer is: {result}");
            //            return;

            //        case "*":
            //            result = Multiply(number1, number2);
            //            Console.WriteLine($"Answer is: {result}");
            //            return;

            //        case "/":
            //            result = Divide(number1, number2);
            //            if (result == 0)
            //            {
            //                Console.WriteLine("Wrong! Can't divide by 0");
            //                return;
            //            }
            //            Console.WriteLine($"Answer is: {result}");
            //            return;

            //        default:
            //            Console.WriteLine("operation is wrong");
            //            break;
            //    }
            //}
            #endregion

            #region Q5 - Circle calculator
            //while (true)
            //{
            //    Console.WriteLine("Enter Circle Radius");
            //    bool isParsed = double.TryParse(Console.ReadLine(), out double radius);
            //    if (isParsed)
            //    {
            //        GetCircleArea(radius);
            //        break;
            //    }
            //}

            #endregion
        }
        #region Q3 functions
        //static double Add(double n1, double n2)
        //{
        //    return n1 + n2;
        //}
        //static double Subtract(double n1, double n2)
        //{
        //    return n1 - n2;
        //}
        //static double Multiply(double n1, double n2)
        //{
        //    return n1 * n2;
        //}
        //static double Divide(double n1, double n2)
        //{
        //    if (n2 != 0)
        //    {
        //        return n1 / n2;
        //    }
        //    else
        //    {
        //        return 0;
        //    }
        //}
        #endregion

        #region Q4 function
        //static void GetCircleArea(double radius)
        //{
        //    Console.WriteLine($"Circle Area: {Math.PI * radius * radius}\nCircle Circumference: {2 * Math.PI * radius}"); // can be Math.Pow(radius,2)
        //}
        #endregion

    }
}
