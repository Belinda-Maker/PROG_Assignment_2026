using EmfuleniMunicipality;
//move
class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("=== Welcome to Emfuleni Municipality Service Desk ===");

        List<Resident> residents = new();
        UtilitiesManager manager = new();
        int requestCounter = 1;

        Console.Write("How many residents do you want to register? ");
        int residentCount = int.Parse(Console.ReadLine()!);

        for (int i = 0; i < residentCount; i++)
        {
            Console.WriteLine($"\n--- Resident {i + 1} ---");
            Console.Write("Name: ");
            string name = Console.ReadLine()!;
            Console.Write("Address: ");
            string address = Console.ReadLine()!;
            Console.Write("Account Number: ");
            string accNum = Console.ReadLine()!;
            Console.Write("Monthly Utility Usage (kWh or litres): ");
            double usage = double.Parse(Console.ReadLine()!);

            residents.Add(new Resident(name, address, accNum, usage));
        }

        Console.Write("\nHow many service requests do you want to log? ");
        int requestCount = int.Parse(Console.ReadLine()!);

        for (int i = 0; i < requestCount; i++)
        {
            Console.WriteLine($"\n--- Service Request {i + 1} ---");
            Console.Write($"Select resident by number (1 to {residents.Count}): ");
            int resIndex = int.Parse(Console.ReadLine()!) - 1;

            Console.Write("Request Type (e.g., Water Outage, Burst Pipe): ");
            string type = Console.ReadLine()!;
            Console.Write("Priority Level (1-5): ");
            int priority = int.Parse(Console.ReadLine()!);
            Console.Write("Severity Level (1-10): ");
            int severity = int.Parse(Console.ReadLine()!);
            Console.Write("Estimated Resolution Hours: ");
            double hours = double.Parse(Console.ReadLine()!);

            var request = new ServiceRequest(requestCounter++, residents[resIndex], type, priority, severity, hours);
            manager.AddRequest(request);
        }

        manager.ProcessAllRequests();
        manager.DisplayFinalSummary();
        Console.WriteLine("\nPress any key to exit...");
        Console.ReadKey();
    }
}