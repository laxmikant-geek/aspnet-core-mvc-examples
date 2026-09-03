using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace BindDropDownList.Models;

public enum ProductStatus
{
    [Display(Name = "In stock")] InStock,
    [Display(Name = "Back-ordered")] BackOrdered,
    Discontinued
}

public class ProductViewModel
{
    [Required, StringLength(120)]
    public string Name { get; set; } = string.Empty;

    [Display(Name = "Category")]
    [Range(1, int.MaxValue, ErrorMessage = "Please select a category.")]
    public int CategoryId { get; set; }

    [Display(Name = "Status")]
    public ProductStatus Status { get; set; }

    // Option sources — populated by the controller, never posted back.
    public IEnumerable<SelectListItem> Categories { get; set; } = [];
    public IEnumerable<SelectListItem> Statuses { get; set; } = [];
}
