namespace EmfuleniMunicipality;

public class ServiceRequest
{
    public int RequestId { get; set; }
    public Resident Resident { get; set; }
    public string RequestType { get; set; }
    public int PriorityLevel { get; set; }
    public int SeverityLevel { get; set; }
    public double EstimatedResolutionHours { get; set; }
    public double UrgencyScore { get; private set; }
    public double AdjustedResolution { get; private set; }
    public double HouseholdImpactScore { get; private set; }

    public ServiceRequest(int id, Resident resident, string requestType, int priority, int severity, double hours)
    {
        RequestId = id;
        Resident = resident;
        RequestType = requestType;
        PriorityLevel = priority;
        SeverityLevel = severity;
        EstimatedResolutionHours = hours;
        CalculateScores();
    }

    private void CalculateScores()
    {
        UrgencyScore = (PriorityLevel * 10) + (SeverityLevel * 3);
        AdjustedResolution = EstimatedResolutionHours + SeverityLevel - PriorityLevel;
        HouseholdImpactScore = Resident.MonthlyUtilityUsage * AdjustedResolution;
    }

    public void PrintServiceReport()
    {
        Console.WriteLine("\n==== Service Report ====");
        Console.WriteLine($"Resident: {Resident.Name}");
        Console.WriteLine($"Service Type: {RequestType}");
        Console.WriteLine($"Urgency Score: {UrgencyScore}");
        Console.WriteLine($"Adjusted Resolution: {AdjustedResolution} hours");
        Console.WriteLine($"Household Impact Score: {HouseholdImpactScore:F2}");
    }
}