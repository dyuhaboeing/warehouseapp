using WarehouseApp.Core.Data;
using WarehouseApp.Core.Models;

namespace WarehouseApp.Core.Services;

public class InvoiceService
{
    private readonly ProductService _productService = new();

    public List<Invoice> GetAll() => DataStore.Invoices;

    public List<Invoice> GetByWarehouseId(Guid warehouseId) =>
        DataStore.Invoices.Where(i => i.WarehouseId == warehouseId).OrderByDescending(i => i.CreatedAt).ToList();

    public Invoice? GetById(Guid id) => DataStore.Invoices.FirstOrDefault(i => i.Id == id);

    public void Add(Invoice invoice)
    {
        if (invoice.Items.Count == 0)
            throw new ArgumentException("Накладная должна содержать хотя бы один товар");
        
        DataStore.Invoices.Add(invoice);
    }

    public void Update(Invoice invoice)
    {
        if (invoice.IsConfirmed)
            throw new InvalidOperationException("Нельзя изменить подтвержденную накладную");

        var existing = GetById(invoice.Id);
        if (existing == null)
            throw new InvalidOperationException("Накладная не найдена");

        existing.Type = invoice.Type;
        existing.Items = invoice.Items;
    }

    public void Delete(Guid id)
    {
        var invoice = GetById(id);
        if (invoice == null)
            throw new InvalidOperationException("Накладная не найдена");

        if (invoice.IsConfirmed)
            throw new InvalidOperationException("Нельзя удалить подтвержденную накладную");

        DataStore.Invoices.Remove(invoice);
    }

    public void Confirm(Guid id)
    {
        var invoice = GetById(id);
        if (invoice == null)
            throw new InvalidOperationException("Накладная не найдена");

        if (invoice.IsConfirmed)
            throw new InvalidOperationException("Накладная уже подтверждена");

        foreach (var item in invoice.Items)
        {
            var product = _productService.GetById(item.ProductId);
            if (product == null)
                throw new InvalidOperationException($"Товар с ID {item.ProductId} не найден");

            if (invoice.Type == InvoiceType.Incoming)
            {
                product.Quantity += item.Quantity;
            }
            else
            {
                if (product.Quantity < item.Quantity)
                    throw new InvalidOperationException($"Недостаточно товара '{product.Name}' на складе");
                
                product.Quantity -= item.Quantity;
            }
        }

        invoice.IsConfirmed = true;
    }
}
