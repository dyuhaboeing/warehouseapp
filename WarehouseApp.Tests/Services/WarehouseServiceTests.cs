using WarehouseApp.Core.Data;
using WarehouseApp.Core.Models;
using WarehouseApp.Core.Services;
using Xunit;

namespace WarehouseApp.Tests.Services;

[Collection("Sequential")]
public class WarehouseServiceTests
{
    private readonly WarehouseService _service;

    public WarehouseServiceTests()
    {
        _service = new WarehouseService();
        DataStore.InitializeTestData();
    }

    [Fact]
    public void GetAll_ReturnsAllWarehouses()
    {
        var result = _service.GetAll();
        Assert.NotEmpty(result);
    }

    [Fact]
    public void GetByOrganizationId_ReturnsWarehousesForOrganization()
    {
        var org = DataStore.Organizations.First();
        var result = _service.GetByOrganizationId(org.Id);
        Assert.All(result, w => Assert.Equal(org.Id, w.OrganizationId));
    }

    [Fact]
    public void Add_ValidWarehouse_AddsSuccessfully()
    {
        var warehouse = new Warehouse
        {
            OrganizationId = DataStore.Organizations.First().Id,
            Name = "Тестовый склад"
        };
        
        var countBefore = _service.GetAll().Count;
        _service.Add(warehouse);
        
        Assert.Equal(countBefore + 1, _service.GetAll().Count);
    }

    [Fact]
    public void Add_EmptyName_ThrowsException()
    {
        var warehouse = new Warehouse { Name = "" };
        Assert.Throws<ArgumentException>(() => _service.Add(warehouse));
    }

    [Fact]
    public void Update_ValidWarehouse_UpdatesSuccessfully()
    {
        var warehouse = _service.GetAll().First();
        warehouse.Name = "Обновленный склад";
        
        _service.Update(warehouse);
        
        var updated = _service.GetById(warehouse.Id);
        Assert.Equal("Обновленный склад", updated?.Name);
    }

    [Fact]
    public void Delete_ExistingWarehouse_DeletesSuccessfully()
    {
        var warehouse = new Warehouse
        {
            OrganizationId = DataStore.Organizations.First().Id,
            Name = "Тестовый для удаления"
        };
        _service.Add(warehouse);
        
        var countBefore = _service.GetAll().Count;
        _service.Delete(warehouse.Id);
        
        Assert.Equal(countBefore - 1, _service.GetAll().Count);
        Assert.Null(_service.GetById(warehouse.Id));
    }
}
