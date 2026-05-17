using System.Windows;
using System.Windows.Media.Imaging;
using Microsoft.Win32;
using WarehouseApp.Core.Models;

namespace WarehouseApp;

public partial class ProductEditDialog : Window
{
    public Product Product { get; private set; }
    private string? _photoPath;

    public ProductEditDialog(Product product)
    {
        InitializeComponent();
        Product = product;
        LoadData();
    }

    private void LoadData()
    {
        NameTextBox.Text = Product.Name;
        CategoryTextBox.Text = Product.Category;
        ManufacturerTextBox.Text = Product.Manufacturer;
        SupplierTextBox.Text = Product.Supplier;
        PriceTextBox.Text = Product.Price.ToString();
        QuantityTextBox.Text = Product.Quantity.ToString();
        DiscountTextBox.Text = Product.Discount.ToString();
        _photoPath = Product.PhotoPath;

        if (!string.IsNullOrWhiteSpace(_photoPath) && System.IO.File.Exists(_photoPath))
        {
            PhotoImage.Source = new BitmapImage(new Uri(_photoPath));
        }
    }

    private void SelectPhotoButton_Click(object sender, RoutedEventArgs e)
    {
        var dialog = new OpenFileDialog
        {
            Filter = "Изображения|*.jpg;*.jpeg;*.png;*.bmp",
            Title = "Выберите фото товара"
        };

        if (dialog.ShowDialog() == true)
        {
            _photoPath = dialog.FileName;
            PhotoImage.Source = new BitmapImage(new Uri(_photoPath));
        }
    }

    private void ClearPhotoButton_Click(object sender, RoutedEventArgs e)
    {
        _photoPath = null;
        PhotoImage.Source = null;
    }

    private void SaveButton_Click(object sender, RoutedEventArgs e)
    {
        if (string.IsNullOrWhiteSpace(NameTextBox.Text))
        {
            MessageBox.Show("Введите наименование товара", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            return;
        }

        if (string.IsNullOrWhiteSpace(CategoryTextBox.Text))
        {
            MessageBox.Show("Введите категорию", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            return;
        }

        if (string.IsNullOrWhiteSpace(ManufacturerTextBox.Text))
        {
            MessageBox.Show("Введите производителя", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            return;
        }

        if (string.IsNullOrWhiteSpace(SupplierTextBox.Text))
        {
            MessageBox.Show("Введите поставщика", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            return;
        }

        if (!decimal.TryParse(PriceTextBox.Text, out decimal price) || price < 0)
        {
            MessageBox.Show("Введите корректную цену", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            return;
        }

        if (!int.TryParse(QuantityTextBox.Text, out int quantity) || quantity < 0)
        {
            MessageBox.Show("Введите корректное количество", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            return;
        }

        if (!decimal.TryParse(DiscountTextBox.Text, out decimal discount) || discount < 0 || discount > 100)
        {
            MessageBox.Show("Скидка должна быть от 0 до 100%", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            return;
        }

        Product.Name = NameTextBox.Text;
        Product.Category = CategoryTextBox.Text;
        Product.Manufacturer = ManufacturerTextBox.Text;
        Product.Supplier = SupplierTextBox.Text;
        Product.Price = price;
        Product.Quantity = quantity;
        Product.Discount = discount;
        Product.PhotoPath = _photoPath;

        DialogResult = true;
        Close();
    }

    private void CancelButton_Click(object sender, RoutedEventArgs e)
    {
        DialogResult = false;
        Close();
    }
}
