using WarehouseApp.Core.Data;
using WarehouseApp.Core.Models;

namespace WarehouseApp.Core.Services;

public class ProductService
{
    public List<Product> GetAll() => DataStore.Products;

    public List<Product> GetByWarehouseId(Guid warehouseId) =>
        DataStore.Products.Where(p => p.WarehouseId == warehouseId).ToList();

    public Product? GetById(Guid id) => DataStore.Products.FirstOrDefault(p => p.Id == id);

    public void Add(Product product)
    {
        if (string.IsNullOrWhiteSpace(product.Name))
            throw new ArgumentException("Название товара не может быть пустым");
        if (product.Price < 0)
            throw new ArgumentException("Цена не может быть отрицательной");
        if (product.Quantity < 0)
            throw new ArgumentException("Количество не может быть отрицательным");
        
        DataStore.Products.Add(product);
    }

    public void Update(Product product)
    {
        if (string.IsNullOrWhiteSpace(product.Name))
            throw new ArgumentException("Название товара не может быть пустым");
        if (product.Price < 0)
            throw new ArgumentException("Цена не может быть отрицательной");
        if (product.Quantity < 0)
            throw new ArgumentException("Количество не может быть отрицательным");

        var existing = GetById(product.Id);
        if (existing == null)
            throw new InvalidOperationException("Товар не найден");

        existing.Name = product.Name;
        existing.Category = product.Category;
        existing.Manufacturer = product.Manufacturer;
        existing.Supplier = product.Supplier;
        existing.Price = product.Price;
        existing.Quantity = product.Quantity;
        existing.Discount = product.Discount;
        existing.PhotoPath = product.PhotoPath;
    }

    public void Delete(Guid id)
    {
        var product = GetById(id);
        if (product == null)
            throw new InvalidOperationException("Товар не найден");

        DataStore.Products.Remove(product);
    }
}
