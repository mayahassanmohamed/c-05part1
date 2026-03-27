using System;


enum DayOfWeek
{
    Saturday = 1,
    Sunday,
    Monday,
    Tuesday,
    Wednesday,
    Thursday,
    Friday
}

class Program
{
    static void Main()
    {
        Console.WriteLine("========== Part 1: Enums (Day of the Week) ==========");
        RunPart1();

        Console.WriteLine("\n========== Part 2: Arrays (Statistics) ==========");
        RunPart2();

        Console.WriteLine("\n========== Part 3: Functions (Calculator) ==========");
        RunPart3();

        Console.WriteLine("\n*** All Assignments Completed Successfully! ***");
    }

    
    static void RunPart1()
    {
        for (int i = 0; i < 2; i++)
        {
            Console.Write("Enter a day number (1-7): ");
            
            if (int.TryParse(Console.ReadLine(), out int dayNumber) && dayNumber >= 1 && dayNumber <= 7)
            {
                DayOfWeek selectedDay = (DayOfWeek)dayNumber;
                Console.WriteLine($"    Day: {selectedDay}");

                switch (selectedDay)
                {
                    case DayOfWeek.Friday:
                    case DayOfWeek.Saturday:
                        Console.WriteLine("    It's the Weekend");
                        break;
                    default:
                        Console.WriteLine("    It's a Workday");
                        break;
                }
            }
            else
            {
                Console.WriteLine("    Invalid input.");
            }
            if (i == 0) Console.WriteLine(); 
        }
    }

   
    static void RunPart2()
    {
        Console.Write("Enter array size: ");
        
        if (int.TryParse(Console.ReadLine(), out int size) && size > 0)
        {
            int[] numbers = new int[size];

            for (int i = 0; i < size; i++)
            {
                Console.Write($"Enter element [{i}]: ");
                numbers[i] = int.Parse(Console.ReadLine());
            }

            int sum = 0;
            int max = numbers[0];
            int min = numbers[0];

            for (int i = 0; i < size; i++)
            {
                sum += numbers[i];
                if (numbers[i] > max) max = numbers[i];
                if (numbers[i] < min) min = numbers[i];
            }

            double average = (double)sum / size;

            Console.WriteLine();
            Console.WriteLine($"Sum     = {sum}");
            Console.WriteLine($"Average = {average}");
            Console.WriteLine($"Max     = {max}");
            Console.WriteLine($"Min     = {min}");

            Console.Write("Reverse = ");
            for (int i = size - 1; i >= 0; i--)
            {
                Console.Write(numbers[i]);
                if (i > 0) Console.Write(", ");
            }
            Console.WriteLine();
        }
        else
        {
            Console.WriteLine("Invalid size.");
        }
    }

   
    static void RunPart3()
    {
        Console.Write("Enter the first number: ");
        if (!double.TryParse(Console.ReadLine(), out double num1)) num1 = 0;

        Console.Write("Enter an operation (+, -, *, /): ");
        string operation = Console.ReadLine();

        Console.Write("Enter the second number: ");
        if (!double.TryParse(Console.ReadLine(), out double num2)) num2 = 0;

        double result = 0;
        bool isValid = true;

        switch (operation)
        {
            case "+":
                result = Add(num1, num2);
                break;
            case "-":
                result = Subtract(num1, num2);
                break;
            case "*":
                result = Multiply(num1, num2);
                break;
            case "/":
                if (num2 == 0)
                {
                    Console.WriteLine("Error: Cannot divide by zero!");
                    isValid = false;
                }
                else
                {
                    result = Divide(num1, num2);
                }
                break;
            default:
                Console.WriteLine("Invalid operation!");
                isValid = false;
                break;
        }

        if (isValid)
        {
            Console.WriteLine($"Result: {result}");
        }
    }

   
    static double Add(double a, double b) { return a + b; }
    static double Subtract(double a, double b) { return a - b; }
    static double Multiply(double a, double b) { return a * b; }
    static double Divide(double a, double b) { return a / b; }
};