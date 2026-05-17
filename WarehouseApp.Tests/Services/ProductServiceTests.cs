using WarehouseApp.Core.Data;
using WarehouseApp.Core.Models;
using WarehouseApp.Core.Services;
using Xunit;

namespace WarehouseApp.Tests.Services;

[Collection("Sequential")]
public class ProductServiceTests
{
    private readonly ProductService _service;

    public ProductServiceTests()
    {
        _service = new ProductService();
        DataStore.InitializeTestData();
    }

    [Fact]
    public void GetAll_ReturnsAllProducts()
    {
        var result = _service.GetAll();
        Assert.NotEmpty(result);
    }

    [Fact]
    public void GetByWarehouseId_ReturnsProductsForWarehouse()
    {
        var warehouse = DataStore.Warehouses.First();
        var result = _service.GetByWarehouseId(warehouse.Id);
        Assert.All(result, p => Assert.Equal(warehouse.Id, p.WarehouseId));
    }

    [Fact]
    public void Add_ValidProduct_AddsSuccessfully()
    {
        var product = new Product
        {
            WarehouseId = DataStore.Warehouses.First().Id,
            Name = "Тестовый товар",
            Category = "Тест",
            Manufacturer = "Тест",
            Supplier = "Тест",
            Price = 100,
            Quantity = 10,
            Discount = 0
        };
        
        var countBefore = _service.GetAll().Count;
        _service.Add(product);
        
        Assert.Equal(countBefore + 1, _service.GetAll().Count);
    }

    [Fact]
    public void Add_EmptyName_ThrowsException()
    {
        var product = new Product { Name = "", Price = 100, Quantity = 10 };
        Assert.Throws<ArgumentException>(() => _service.Add(product));
    }

    [Fact]
    public void Add_NegativePrice_ThrowsException()
    {
        var product = new Product { Name = "Товар", Price = -100, Quantity = 10 };
        Assert.Throws<ArgumentException>(() => _service.Add(product));
    }

    [Fact]
    public void Update_ValidProduct_UpdatesSuccessfully()
    {
        var product = new Product
        {
            WarehouseId = DataStore.Warehouses.First().Id,
            Name = "Тестовый для обновления",
            Category = "Тест",
            Manufacturer = "Тест",
            Supplier = "Тест",
            Price = 100,
            Quantity = 10,
            Discount = 0
        };
        _service.Add(product);
        
        product.Name = "Обновленный товар";
        product.Price = 999;
        _service.Update(product);
        
        var updated = _service.GetById(product.Id);
        Assert.Equal("Обновленный товар", updated?.Name);
        Assert.Equal(999, updated?.Price);
    }

    [Fact]
    public void Delete_ExistingProduct_DeletesSuccessfully()
    {
        var product = _service.GetAll().First();
        var countBefore = _service.GetAll().Count;
        
        _service.Delete(product.Id);
        
        Assert.Equal(countBefore - 1, _service.GetAll().Count);
        Assert.Null(_service.GetById(product.Id));
    }
}
