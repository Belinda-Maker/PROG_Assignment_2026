using System;

class Program
{
    static void Main()
    {
        // Prompt for student name
        Console.Write("Enter student name: ");
        string studentName = Console.ReadLine();

        // Get three subject marks with validation
        double mark1 = GetMark(1);
        double mark2 = GetMark(2);
        double mark3 = GetMark(3);

        // Calculate total and average
        double total = mark1 + mark2 + mark3;
        double average = total / 3;

        // Determine PASS or FAIL
        string result = average >= 50 ? "PASS" : "FAIL";

        // Display results
        Console.WriteLine("\n--- Student Results ---");
        Console.WriteLine($"Student Name: {studentName}");
        Console.WriteLine($"Total Marks: {total:F2}");
        Console.WriteLine($"Average Marks: {average:F2}");
        Console.WriteLine($"Result: {result}");
    }

    static double GetMark(int subjectNum)
    {
        double mark;
        while (true)
        {
            Console.Write($"Enter mark for subject {subjectNum}: ");
            string input = Console.ReadLine();
            
            // Validate numeric + range 0-100
            if (double.TryParse(input, out mark))
            {
                if (mark >= 0 && mark <= 100)
                {
                    return mark;
                }
                else
                {
                    Console.WriteLine("Mark must be between 0 and 100. Try again.");
                }
            }
            else
            {
                Console.WriteLine("Invalid input. Please enter a numeric value.");
            }
        }
    }
}