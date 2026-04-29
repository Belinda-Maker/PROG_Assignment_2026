using System;
using System.Globalization;

class Program
{
    static void Main()
    {
        Console.WriteLine("===== CTU SIMPLE ATM SYSTEM =====");
        Console.WriteLine();
        
        Console.Write("HI , WHAT IS YOUR NAME? ");
        string name = Console.ReadLine() ?? "";  // ?? "" handles null
        
        Console.WriteLine();
        Console.WriteLine($"WELCOME {name.ToUpper()}!");
        
        double balance = GetPositiveDouble("Enter account balance: ");
        double withdrawal = GetPositiveDouble("Enter withdrawal amount: ");
        
        Console.WriteLine();
        
        if (withdrawal <= balance)
        {
            balance -= withdrawal;
            Console.WriteLine("Withdrawal successful!");
            Console.WriteLine($"Updated Balance: {balance.ToString("N2", new CultureInfo("en-ZA"))}");
            Console.WriteLine($"Transaction Time: {DateTime.Now:dd MMM yyyy HH:mm:ss}");
        }
        else
        {
            Console.WriteLine("Withdrawal failed!");
            Console.WriteLine("Insufficient funds.");
            Console.WriteLine($"Current Balance: {balance.ToString("N2", new CultureInfo("en-ZA"))}");
            Console.WriteLine($"Transaction Time: {DateTime.Now:dd MMM yyyy HH:mm:ss}");
        }
    }
    
    static double GetPositiveDouble(string prompt)
    {
        double value;
        while (true)
        {
            Console.Write(prompt);
            string? input = Console.ReadLine();  // string? allows null
            
            if (double.TryParse(input, out value))
            {
                if (value >= 0)
                    return value;
                else
                    Console.WriteLine("Amount cannot be negative. Try again.");
            }
            else
            {
                Console.WriteLine("Invalid input. Please enter a numeric value.");
            }
        }
    }
}

