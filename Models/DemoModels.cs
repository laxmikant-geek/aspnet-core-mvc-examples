using System.ComponentModel.DataAnnotations;
using AspNetCoreMvcExamples.Validation;

namespace AspNetCoreMvcExamples.Models;

public enum Department { Engineering, Marketing, Finance, HumanResources }

public class EmployeeForm
{
    [Required, StringLength(60)]
    public string Name { get; set; } = "";

    [Required(ErrorMessage = "Pick a country.")]
    public string? CountryCode { get; set; }

    [Required(ErrorMessage = "Pick a department.")]
    public Department? Department { get; set; }

    public int? CityId { get; set; }
}

public class BookingForm
{
    [Required, StringLength(60)]
    public string CustomerName { get; set; } = "";

    [Required, DataType(DataType.Date)]
    [FutureDate(MaxMonthsAhead = 6, ErrorMessage = "Travel date must be today or later.")]
    public DateTime? TravelDate { get; set; }
}

public record Product(int Id, string Name, decimal Price, int Stock);

public static class Catalog
{
    public static readonly IReadOnlyList<Product> Products =
    [
        new(1, "Mechanical keyboard", 89.00m, 14),
        new(2, "4K monitor", 329.99m, 6),
        new(3, "USB-C dock", 149.50m, 0),
    ];
}
