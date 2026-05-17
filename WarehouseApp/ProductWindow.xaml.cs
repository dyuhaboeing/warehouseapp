using System.Globalization;
using System.Windows;
using System.Windows.Data;
using System.Windows.Media.Imaging;
using WarehouseApp.Core.Data;
using WarehouseApp.Core.Models;
using WarehouseApp.Core.Services;

namespace WarehouseApp;

public partial class ProductWindow : Window
{
    private readonly Warehouse _warehouse;
    private readonly Organization _organization;

    public ProductWindow(Warehouse warehouse, Organization organization)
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
        var products = DataStore.Products.Where(p => p.WarehouseId == _warehouse.Id).ToList();
        ProductGrid.ItemsSource = null;
        ProductGrid.ItemsSource = products;
    }

    private void AddButton_Click(object sender, RoutedEventArgs e)
    {
        var product = new Product { WarehouseId = _warehouse.Id };
        var dialog = new ProductEditDialog(product);
        
        if (dialog.ShowDialog() == true)
        {
            DataStore.Products.Add(product);
            LoadData();
        }
    }

    private void EditButton_Click(object sender, RoutedEventArgs e)
    {
        if (ProductGrid.SelectedItem is Product product)
        {
            var dialog = new ProductEditDialog(product);
            
            if (dialog.ShowDialog() == true)
            {
                LoadData();
            }
        }
        else
        {
            MessageBox.Show("Выберите товар!", "Внимание", MessageBoxButton.OK, MessageBoxImage.Warning);
        }
    }

    private void DeleteButton_Click(object sender, RoutedEventArgs e)
    {
        if (ProductGrid.SelectedItem is Product product)
        {
            DataStore.Products.Remove(product);
            LoadData();
        }
        else
        {
            MessageBox.Show("Выберите товар!", "Внимание", MessageBoxButton.OK, MessageBoxImage.Warning);
        }
    }

    private void EditInvoiceButton_Click(object sender, RoutedEventArgs e)
    {
        var window = new InvoiceListWindow(_warehouse, _organization);
        window.ShowDialog();
        LoadData();
    }

    private void DeleteInvoiceButton_Click(object sender, RoutedEventArgs e)
    {
        var window = new InvoiceListWindow(_warehouse, _organization);
        window.ShowDialog();
        LoadData();
    }

    private void OpenInvoicesButton_Click(object sender, RoutedEventArgs e)
    {
        var window = new InvoiceListWindow(_warehouse, _organization);
        window.ShowDialog();
        LoadData();
    }

    private void CreateInvoiceButton_Click(object sender, RoutedEventArgs e)
    {
        var invoice = new Invoice { WarehouseId = _warehouse.Id };
        var dialog = new InvoiceEditDialog(invoice, _warehouse, _organization);
        
        if (dialog.ShowDialog() == true)
        {
            DataStore.Invoices.Add(invoice);
            LoadData();
        }
    }

    private void CloseButton_Click(object sender, RoutedEventArgs e)
    {
        Close();
    }
}

public class PathToImageConverter : IValueConverter
{
    public object? Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        if (value is string path && !string.IsNullOrWhiteSpace(path) && System.IO.File.Exists(path))
        {
            try
            {
                var bitmap = new BitmapImage();
                bitmap.BeginInit();
                bitmap.CacheOption = BitmapCacheOption.OnLoad;
                bitmap.UriSource = new Uri(path, UriKind.Absolute);
                bitmap.EndInit();
                return bitmap;
            }
            catch
            {
                return null;
            }
        }
        return null;
    }

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
    {
        throw new NotImplementedException();
    }
}

