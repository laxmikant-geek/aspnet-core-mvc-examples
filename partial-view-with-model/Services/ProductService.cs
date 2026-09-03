using PartialViewWithModel.Models;

namespace PartialViewWithModel.Services;

public interface IProductService
{
    IEnumerable<Product> GetAll();
    Product? Find(int id);
}

public class ProductService : IProductService
{
    private readonly List<Product> _products =
    [
        new() { Id = 1, Name = "Mechanical Keyboard", Description = "Hot-swappable, 75% layout.", Price = 129.00m, InStock = true },
        new() { Id = 2, Name = "USB-C Hub", Description = "7-in-1 with HDMI and PD.", Price = 49.99m, InStock = true },
        new() { Id = 3, Name = "4K Webcam", Description = "Auto-focus, dual mics.", Price = 89.50m, InStock = false },
    ];

    public IEnumerable<Product> GetAll() => _products;

    public Product? Find(int id) => _products.FirstOrDefault(p => p.Id == id);
}
