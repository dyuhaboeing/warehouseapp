using WarehouseApp.Core.Data;
using WarehouseApp.Core.Models;
using WarehouseApp.Core.Services;
using Xunit;

namespace WarehouseApp.Tests.Services;

[Collection("Sequential")]
public class OrganizationServiceTests
{
    private readonly OrganizationService _service;

    public OrganizationServiceTests()
    {
        _service = new OrganizationService();
        DataStore.InitializeTestData();
    }

    [Fact]
    public void GetAll_ReturnsAllOrganizations()
    {
        var result = _service.GetAll();
        Assert.NotEmpty(result);
        Assert.Equal(2, result.Count);
    }

    [Fact]
    public void GetById_ExistingId_ReturnsOrganization()
    {
        var org = _service.GetAll().First();
        var result = _service.GetById(org.Id);
        Assert.NotNull(result);
        Assert.Equal(org.Id, result.Id);
    }

    [Fact]
    public void GetById_NonExistingId_ReturnsNull()
    {
        var result = _service.GetById(Guid.NewGuid());
        Assert.Null(result);
    }

    [Fact]
    public void Add_ValidOrganization_AddsSuccessfully()
    {
        var org = new Organization { Name = "Тестовая организация" };
        var countBefore = _service.GetAll().Count;
        
        _service.Add(org);
        
        Assert.Equal(countBefore + 1, _service.GetAll().Count);
        Assert.Contains(_service.GetAll(), o => o.Name == "Тестовая организация");
    }

    [Fact]
    public void Add_EmptyName_ThrowsException()
    {
        var org = new Organization { Name = "" };
        Assert.Throws<ArgumentException>(() => _service.Add(org));
    }

    [Fact]
    public void Update_ValidOrganization_UpdatesSuccessfully()
    {
        var org = new Organization { Name = "Тестовая для обновления" };
        _service.Add(org);
        
        org.Name = "Обновленное название";
        _service.Update(org);
        
        var updated = _service.GetById(org.Id);
        Assert.Equal("Обновленное название", updated?.Name);
    }

    [Fact]
    public void Update_EmptyName_ThrowsException()
    {
        var org = _service.GetAll().First();
        org.Name = "";
        
        Assert.Throws<ArgumentException>(() => _service.Update(org));
    }

    [Fact]
    public void Delete_ExistingOrganization_DeletesSuccessfully()
    {
        var org = new Organization { Name = "Тестовая для удаления" };
        _service.Add(org);
        
        var countBefore = _service.GetAll().Count;
        _service.Delete(org.Id);
        
        Assert.Equal(countBefore - 1, _service.GetAll().Count);
        Assert.Null(_service.GetById(org.Id));
    }

    [Fact]
    public void Delete_NonExistingOrganization_ThrowsException()
    {
        Assert.Throws<InvalidOperationException>(() => _service.Delete(Guid.NewGuid()));
    }
}
