namespace EmfuleniMunicipality;

public class UtilitiesManager
{
    private List<ServiceRequest> _requests = new();
    private List<ServiceRequest> _resolvedRequests = new();

    public void AddRequest(ServiceRequest request)
    {
        _requests.Add(request);
    }

    public void ProcessAllRequests()
    {
        foreach (var req in _requests)
        {
            req.PrintServiceReport();
            _resolvedRequests.Add(req);
        }
    }

    public void DisplayFinalSummary()
    {
        Console.WriteLine("\n==== FINAL MUNICIPAL SUMMARY ====");
        if (_resolvedRequests.Any())
        {
            var highest = _resolvedRequests.OrderByDescending(r => r.UrgencyScore).First();
            Console.WriteLine("Highest priority issue:");
            Console.WriteLine($"Resident: {highest.Resident.Name}");
            Console.WriteLine($"Service Type: {highest.RequestType}");
            Console.WriteLine($"Urgency Score: {highest.UrgencyScore}");
            Console.WriteLine($"Adjusted Resolution: {highest.AdjustedResolution} hours");
            Console.WriteLine($"Household Impact Score: {highest.HouseholdImpactScore:F2}");
        }
        Console.WriteLine("\nThank you for using the Emfuleni Municipality Service Desk.");
    }
}