using WarehouseApp.Core.Data;
using WarehouseApp.Core.Models;
using WarehouseApp.Core.Services;
using Xunit;

namespace WarehouseApp.Tests.Services;

[Collection("Sequential")]
public class InvoiceServiceTests
{
    private readonly InvoiceService _service;
    private readonly ProductService _productService;

    public InvoiceServiceTests()
    {
        _service = new InvoiceService();
        _productService = new ProductService();
        DataStore.InitializeTestData();
    }

    [Fact]
    public void Add_ValidInvoice_AddsSuccessfully()
    {
        var product = _productService.GetAll().First();
        var invoice = new Invoice
        {
            WarehouseId = product.WarehouseId,
            Type = InvoiceType.Incoming,
            Items = new List<InvoiceItem>
            {
                new() { ProductId = product.Id, ProductName = product.Name, Quantity = 5 }
            }
        };
        
        var countBefore = _service.GetAll().Count;
        _service.Add(invoice);
        
        Assert.Equal(countBefore + 1, _service.GetAll().Count);
    }

    [Fact]
    public void Add_EmptyItems_ThrowsException()
    {
        var invoice = new Invoice { Items = new List<InvoiceItem>() };
        Assert.Throws<ArgumentException>(() => _service.Add(invoice));
    }

    [Fact]
    public void Confirm_IncomingInvoice_IncreasesQuantity()
    {
        var product = _productService.GetAll().First();
        var initialQuantity = product.Quantity;
        
        var invoice = new Invoice
        {
            WarehouseId = product.WarehouseId,
            Type = InvoiceType.Incoming,
            Items = new List<InvoiceItem>
            {
                new() { ProductId = product.Id, ProductName = product.Name, Quantity = 10 }
            }
        };
        
        _service.Add(invoice);
        _service.Confirm(invoice.Id);
        
        Assert.Equal(initialQuantity + 10, product.Quantity);
        Assert.True(invoice.IsConfirmed);
    }

    [Fact]
    public void Confirm_OutgoingInvoice_DecreasesQuantity()
    {
        var product = _productService.GetAll().First();
        var initialQuantity = product.Quantity;
        
        var invoice = new Invoice
        {
            WarehouseId = product.WarehouseId,
            Type = InvoiceType.Outgoing,
            Items = new List<InvoiceItem>
            {
                new() { ProductId = product.Id, ProductName = product.Name, Quantity = 5 }
            }
        };
        
        _service.Add(invoice);
        _service.Confirm(invoice.Id);
        
        Assert.Equal(initialQuantity - 5, product.Quantity);
    }

    [Fact]
    public void Confirm_InsufficientQuantity_ThrowsException()
    {
        var product = _productService.GetAll().First();
        
        var invoice = new Invoice
        {
            WarehouseId = product.WarehouseId,
            Type = InvoiceType.Outgoing,
            Items = new List<InvoiceItem>
            {
                new() { ProductId = product.Id, ProductName = product.Name, Quantity = 9999 }
            }
        };
        
        _service.Add(invoice);
        Assert.Throws<InvalidOperationException>(() => _service.Confirm(invoice.Id));
    }

    [Fact]
    public void Delete_ConfirmedInvoice_ThrowsException()
    {
        var product = _productService.GetAll().First();
        var invoice = new Invoice
        {
            WarehouseId = product.WarehouseId,
            Type = InvoiceType.Incoming,
            Items = new List<InvoiceItem>
            {
                new() { ProductId = product.Id, ProductName = product.Name, Quantity = 5 }
            }
        };
        
        _service.Add(invoice);
        _service.Confirm(invoice.Id);
        
        Assert.Throws<InvalidOperationException>(() => _service.Delete(invoice.Id));
    }

    [Fact]
    public void GetByWarehouseId_ReturnsInvoicesForWarehouse()
    {
        var product = _productService.GetAll().First();
        var invoice = new Invoice
        {
            WarehouseId = product.WarehouseId,
            Type = InvoiceType.Incoming,
            Items = new List<InvoiceItem>
            {
                new() { ProductId = product.Id, ProductName = product.Name, Quantity = 5 }
            }
        };
        
        _service.Add(invoice);
        var result = _service.GetByWarehouseId(product.WarehouseId);
        
        Assert.Contains(result, i => i.Id == invoice.Id);
    }

    [Fact]
    public void GetById_ExistingId_ReturnsInvoice()
    {
        var product = _productService.GetAll().First();
        var invoice = new Invoice
        {
            WarehouseId = product.WarehouseId,
            Type = InvoiceType.Incoming,
            Items = new List<InvoiceItem>
            {
                new() { ProductId = product.Id, ProductName = product.Name, Quantity = 5 }
            }
        };
        
        _service.Add(invoice);
        var result = _service.GetById(invoice.Id);
        
        Assert.NotNull(result);
        Assert.Equal(invoice.Id, result.Id);
    }

    [Fact]
    public void Update_ValidInvoice_UpdatesSuccessfully()
    {
        var product = _productService.GetAll().First();
        var invoice = new Invoice
        {
            WarehouseId = product.WarehouseId,
            Type = InvoiceType.Incoming,
            Items = new List<InvoiceItem>
            {
                new() { ProductId = product.Id, ProductName = product.Name, Quantity = 5 }
            }
        };
        
        _service.Add(invoice);
        invoice.Type = InvoiceType.Outgoing;
        _service.Update(invoice);
        
        var updated = _service.GetById(invoice.Id);
        Assert.Equal(InvoiceType.Outgoing, updated?.Type);
    }

    [Fact]
    public void Update_ConfirmedInvoice_ThrowsException()
    {
        var product = _productService.GetAll().First();
        var invoice = new Invoice
        {
            WarehouseId = product.WarehouseId,
            Type = InvoiceType.Incoming,
            Items = new List<InvoiceItem>
            {
                new() { ProductId = product.Id, ProductName = product.Name, Quantity = 5 }
            }
        };
        
        _service.Add(invoice);
        _service.Confirm(invoice.Id);
        
        Assert.Throws<InvalidOperationException>(() => _service.Update(invoice));
    }
}
