using System;

namespace Domain;

public class Activity
{
    public string Id { get; set; } =  Guid.NewGuid().ToString();
    public required string Name { get; set; }
    public DateTime Date { get; set; }
    public required string Description { get; set; }
    public required string Category { get; set; }
    public bool IsCancelled { get; set; }

    // Location Properties

    public required string City { get; set; }
    
    public required string Venue { get; set; }

    public double Lat { get; set; }
    public double Long { get; set; }

}