using WarehouseApp.Core.Models;

namespace WarehouseApp.Core.Data;

public static class DataStore
{
    public static List<Organization> Organizations { get; } = new();
    public static List<Warehouse> Warehouses { get; } = new();
    public static List<Product> Products { get; } = new();
    public static List<Invoice> Invoices { get; } = new();

    static DataStore()
    {
        InitializeTestData();
    }

    public static void InitializeTestData()
    {
        Organizations.Clear();
        Warehouses.Clear();
        Products.Clear();
        Invoices.Clear();

        var org1 = new Organization { Name = "ООО Огурцы" };
        var org2 = new Organization { Name = "ООО Кабачки" };
        Organizations.Add(org1);
        Organizations.Add(org2);

        var warehouse1 = new Warehouse { OrganizationId = org1.Id, Name = $"Склад {org1.Name} №1" };
        var warehouse2 = new Warehouse { OrganizationId = org1.Id, Name = $"Склад {org1.Name} №2" };
        Warehouses.Add(warehouse1);
        Warehouses.Add(warehouse2);

        var warehouse3 = new Warehouse { OrganizationId = org2.Id, Name = $"Склад {org2.Name} №1" };
        var warehouse4 = new Warehouse { OrganizationId = org2.Id, Name = $"Склад {org2.Name} №2" };
        Warehouses.Add(warehouse3);
        Warehouses.Add(warehouse4);

        Products.Add(new Product
        {
            WarehouseId = warehouse1.Id,
            Name = "Ноутбук Lenovo",
            Category = "Электроника",
            Manufacturer = "Lenovo",
            Supplier = "ООО Поставщик",
            Price = 45000,
            Quantity = 10,
            Discount = 5
        });
        Products.Add(new Product
        {
            WarehouseId = warehouse1.Id,
            Name = "Мышь Logitech",
            Category = "Периферия",
            Manufacturer = "Logitech",
            Supplier = "ООО Поставщик",
            Price = 1500,
            Quantity = 50,
            Discount = 0
        });
    }
}
