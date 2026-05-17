using System.Collections.ObjectModel;
using System.Windows;
using WarehouseApp.Core.Data;
using WarehouseApp.Core.Models;

namespace WarehouseApp;

public partial class InvoiceEditDialog : Window
{
    public Invoice Invoice { get; private set; }
    private readonly Warehouse _warehouse;
    private readonly Organization _organization;
    private ObservableCollection<InvoiceItem> _items;

    public InvoiceEditDialog(Invoice invoice, Warehouse warehouse, Organization organization)
    {
        InitializeComponent();
        Invoice = invoice;
        _warehouse = warehouse;
        _organization = organization;
        _items = new ObservableCollection<InvoiceItem>(invoice.Items);
        ItemsGrid.ItemsSource = _items;
        
        TypeComboBox.SelectedIndex = invoice.Type == InvoiceType.Incoming ? 0 : 1;
    }

    private void AddItemButton_Click(object sender, RoutedEventArgs e)
    {
        var products = DataStore.Products.Where(p => p.WarehouseId == _warehouse.Id).ToList();
        
        if (products.Count == 0)
        {
            MessageBox.Show("На складе нет товаров", "Внимание", MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }

        var productNames = string.Join("\n", products.Select((p, i) => $"{i + 1}. {p.Name}"));
        var input = Microsoft.VisualBasic.Interaction.InputBox(
            $"Выберите товар (введите номер):\n{productNames}", 
            "Выбор товара");
        
        if (int.TryParse(input, out int index) && index > 0 && index <= products.Count)
        {
            var product = products[index - 1];
            var quantity = Microsoft.VisualBasic.Interaction.InputBox("Введите количество:", "Количество", "1");
            
            if (int.TryParse(quantity, out int qty) && qty > 0)
            {
                _items.Add(new InvoiceItem
                {
                    ProductId = product.Id,
                    ProductName = product.Name,
                    Category = product.Category,
                    Manufacturer = product.Manufacturer,
                    Price = product.Price,
                    Quantity = qty
                });
            }
        }
    }

    private void RemoveItemButton_Click(object sender, RoutedEventArgs e)
    {
        if (ItemsGrid.SelectedItem is InvoiceItem item)
        {
            _items.Remove(item);
        }
        else
        {
            MessageBox.Show("Выберите товар для удаления", "Внимание", MessageBoxButton.OK, MessageBoxImage.Warning);
        }
    }

    private void SaveButton_Click(object sender, RoutedEventArgs e)
    {
        if (_items.Count == 0)
        {
            MessageBox.Show("Добавьте хотя бы один товар в накладную", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            return;
        }

        Invoice.Type = TypeComboBox.SelectedIndex == 0 ? InvoiceType.Incoming : InvoiceType.Outgoing;
        Invoice.Items = _items.ToList();
        
        DialogResult = true;
        Close();
    }

    private void CancelButton_Click(object sender, RoutedEventArgs e)
    {
        DialogResult = false;
        Close();
    }
}
