namespace GarageBook.Core.Models;

public class Vehicle
{
    public int Id { get; set; }
    public int CustomerId { get; set; }
    public string Plate { get; set; } = "";
    public string Make { get; set; } = "";
    public string Model { get; set; } = "";
    public int Year { get; set; }
    public int Mileage { get; set; }

    public string DisplayName => $"{Plate} - {Make} {Model}";

    /// <summary>Makes "sk 1234-ab" and "SK1234AB" equal, so a plate cannot be entered twice.</summary>
    public static string NormalizePlate(string plate) =>
        new string(plate.Where(char.IsLetterOrDigit).ToArray()).ToUpperInvariant();
}
