using WarehouseApp.Core.Data;
using WarehouseApp.Core.Models;

namespace WarehouseApp.Core.Services;

public class OrganizationService
{
    public List<Organization> GetAll() => DataStore.Organizations;

    public Organization? GetById(Guid id) => DataStore.Organizations.FirstOrDefault(o => o.Id == id);

    public void Add(Organization organization)
    {
        if (string.IsNullOrWhiteSpace(organization.Name))
            throw new ArgumentException("Название организации не может быть пустым");
        
        DataStore.Organizations.Add(organization);
    }

    public void Update(Organization organization)
    {
        if (string.IsNullOrWhiteSpace(organization.Name))
            throw new ArgumentException("Название организации не может быть пустым");

        var existing = GetById(organization.Id);
        if (existing == null)
            throw new InvalidOperationException("Организация не найдена");

        existing.Name = organization.Name;
    }

    public void Delete(Guid id)
    {
        var organization = GetById(id);
        if (organization == null)
            throw new InvalidOperationException("Организация не найдена");

        DataStore.Organizations.Remove(organization);
        
        DataStore.Warehouses.RemoveAll(w => w.OrganizationId == id);
        
        var warehouseIds = DataStore.Warehouses.Where(w => w.OrganizationId == id).Select(w => w.Id).ToList();
        DataStore.Products.RemoveAll(p => warehouseIds.Contains(p.WarehouseId));
    }
}
