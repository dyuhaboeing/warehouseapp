using WarehouseApp.Core.Data;
using WarehouseApp.Core.Models;

namespace WarehouseApp.Core.Services;

public class WarehouseService
{
    public List<Warehouse> GetAll() => DataStore.Warehouses;

    public List<Warehouse> GetByOrganizationId(Guid organizationId) =>
        DataStore.Warehouses.Where(w => w.OrganizationId == organizationId).ToList();

    public Warehouse? GetById(Guid id) => DataStore.Warehouses.FirstOrDefault(w => w.Id == id);

    public void Add(Warehouse warehouse)
    {
        if (string.IsNullOrWhiteSpace(warehouse.Name))
            throw new ArgumentException("Название склада не может быть пустым");
        
        DataStore.Warehouses.Add(warehouse);
    }

    public void Update(Warehouse warehouse)
    {
        if (string.IsNullOrWhiteSpace(warehouse.Name))
            throw new ArgumentException("Название склада не может быть пустым");

        var existing = GetById(warehouse.Id);
        if (existing == null)
            throw new InvalidOperationException("Склад не найден");

        existing.Name = warehouse.Name;
    }

    public void Delete(Guid id)
    {
        var warehouse = GetById(id);
        if (warehouse == null)
            throw new InvalidOperationException("Склад не найден");

        DataStore.Warehouses.Remove(warehouse);
        DataStore.Products.RemoveAll(p => p.WarehouseId == id);
    }
}
