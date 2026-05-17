using System.Globalization;
using System.Windows;
using System.Windows.Data;
using WarehouseApp.Core.Data;
using WarehouseApp.Core.Models;
using WarehouseApp.Core.Services;

namespace WarehouseApp;

public partial class InvoiceListWindow : Window
{
    private readonly Warehouse _warehouse;
    private readonly Organization _organization;

    public InvoiceListWindow(Warehouse warehouse, Organization organization)
    {
        InitializeComponent();
        _warehouse = warehouse;
        _organization = organization;
        OrgNameText.Text = $"Организация: {organization.Name}";
        WarehouseNameText.Text = $"Склад: {warehouse.Name}";
        LoadData();
    }

    private void LoadData()
    {
        var invoices = DataStore.Invoices.Where(i => i.WarehouseId == _warehouse.Id).OrderByDescending(i => i.CreatedAt).ToList();
        InvoiceGrid.ItemsSource = null;
        InvoiceGrid.ItemsSource = invoices;
    }

    private void CreateButton_Click(object sender, RoutedEventArgs e)
    {
        var invoice = new Invoice { WarehouseId = _warehouse.Id };
        var dialog = new InvoiceEditDialog(invoice, _warehouse, _organization);
        
        if (dialog.ShowDialog() == true)
        {
            DataStore.Invoices.Add(invoice);
            LoadData();
        }
    }

    private void ConfirmButton_Click(object sender, RoutedEventArgs e)
    {
        if (InvoiceGrid.SelectedItem is Invoice invoice)
        {
            if (invoice.IsConfirmed)
            {
                MessageBox.Show("Накладная уже подтверждена", "Внимание", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            foreach (var item in invoice.Items)
            {
                var product = DataStore.Products.FirstOrDefault(p => p.Id == item.ProductId);
                if (product != null)
                {
                    if (invoice.Type == InvoiceType.Incoming)
                    {
                        product.Quantity += item.Quantity;
                    }
                    else
                    {
                        product.Quantity -= item.Quantity;
                        if (product.Quantity < 0)
                        {
                            MessageBox.Show($"Недостаточно товара '{product.Name}' на складе", 
                                "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                            return;
                        }
                    }
                }
            }

            invoice.IsConfirmed = true;
            LoadData();
        }
        else
        {
            MessageBox.Show("Выберите накладную", "Внимание", MessageBoxButton.OK, MessageBoxImage.Warning);
        }
    }

    private void EditButton_Click(object sender, RoutedEventArgs e)
    {
        if (InvoiceGrid.SelectedItem is Invoice invoice)
        {
            if (invoice.IsConfirmed)
            {
                MessageBox.Show("Нельзя изменить подтвержденную накладную", "Внимание", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var dialog = new InvoiceEditDialog(invoice, _warehouse, _organization);
            if (dialog.ShowDialog() == true)
            {
                LoadData();
            }
        }
        else
        {
            MessageBox.Show("Выберите накладную", "Внимание", MessageBoxButton.OK, MessageBoxImage.Warning);
        }
    }

    private void DeleteButton_Click(object sender, RoutedEventArgs e)
    {
        if (InvoiceGrid.SelectedItem is Invoice invoice)
        {
            if (invoice.IsConfirmed)
            {
                MessageBox.Show("Нельзя удалить подтвержденную накладную", "Внимание", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            DataStore.Invoices.Remove(invoice);
            LoadData();
        }
        else
        {
            MessageBox.Show("Выберите накладную", "Внимание", MessageBoxButton.OK, MessageBoxImage.Warning);
        }
    }

    private void CloseButton_Click(object sender, RoutedEventArgs e)
    {
        Close();
    }
}

public class BoolToStatusConverter : IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        return (bool)value ? "Подтверждена" : "Не подтверждена";
    }

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
    {
        throw new NotImplementedException();
    }
}

public class InvoiceItemsToStringConverter : IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        if (value is List<InvoiceItem> items && items.Count > 0)
        {
            return string.Join(", ", items.Select(i => $"{i.ProductName} ({i.Quantity} шт.)"));
        }
        return "Нет товаров";
    }

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
    {
        throw new NotImplementedException();
    }
}

public class InvoiceTypeToRussianConverter : IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        if (value is InvoiceType type)
        {
            return type == InvoiceType.Incoming ? "Поступление" : "Списание";
        }
        return value?.ToString() ?? "";
    }

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
    {
        throw new NotImplementedException();
    }
}
