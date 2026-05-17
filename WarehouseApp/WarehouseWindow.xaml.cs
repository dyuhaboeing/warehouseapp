using System.Windows;
using WarehouseApp.Core.Data;
using WarehouseApp.Core.Models;
using WarehouseApp.Core.Services;

namespace WarehouseApp;

public partial class WarehouseWindow : Window
{
    private readonly Organization _organization;

    public WarehouseWindow(Organization organization)
    {
        InitializeComponent();
        _organization = organization;
        OrgNameText.Text = $"Организация: {organization.Name}";
        LoadData();
        WarehouseListBox.SelectionChanged += WarehouseListBox_SelectionChanged;
    }

    private void WarehouseListBox_SelectionChanged(object sender, System.Windows.Controls.SelectionChangedEventArgs e)
    {
        if (WarehouseListBox.SelectedItem is Warehouse warehouse)
        {
            SelectedWarehouseText.Text = warehouse.Name;
        }
        else
        {
            SelectedWarehouseText.Text = "Не выбрано";
        }
    }

    private void LoadData()
    {
        var warehouses = DataStore.Warehouses.Where(w => w.OrganizationId == _organization.Id).ToList();
        WarehouseListBox.ItemsSource = null;
        WarehouseListBox.ItemsSource = warehouses;
    }

    private void AddButton_Click(object sender, RoutedEventArgs e)
    {
        var name = Microsoft.VisualBasic.Interaction.InputBox("Введите название склада:", "Новый склад");
        if (!string.IsNullOrWhiteSpace(name))
        {
            DataStore.Warehouses.Add(new Warehouse { OrganizationId = _organization.Id, Name = name });
            LoadData();
        }
    }

    private void EditButton_Click(object sender, RoutedEventArgs e)
    {
        if (WarehouseListBox.SelectedItem is Warehouse warehouse)
        {
            var name = Microsoft.VisualBasic.Interaction.InputBox("Введите новое название склада:", "Изменить склад", warehouse.Name);
            if (!string.IsNullOrWhiteSpace(name))
            {
                warehouse.Name = name;
                LoadData();
            }
        }
        else
        {
            MessageBox.Show("Выберите склад!", "Внимание", MessageBoxButton.OK, MessageBoxImage.Warning);
        }
    }

    private void DeleteButton_Click(object sender, RoutedEventArgs e)
    {
        if (WarehouseListBox.SelectedItem is Warehouse warehouse)
        {
            DataStore.Warehouses.Remove(warehouse);
            DataStore.Products.RemoveAll(p => p.WarehouseId == warehouse.Id);
            LoadData();
        }
        else
        {
            MessageBox.Show("Выберите склад!", "Внимание", MessageBoxButton.OK, MessageBoxImage.Warning);
        }
    }

    private void OpenButton_Click(object sender, RoutedEventArgs e)
    {
        if (WarehouseListBox.SelectedItem is Warehouse warehouse)
        {
            var window = new ProductWindow(warehouse, _organization);
            window.ShowDialog();
            LoadData();
        }
        else
        {
            MessageBox.Show("Выберите склад!", "Внимание", MessageBoxButton.OK, MessageBoxImage.Warning);
        }
    }

    private void CloseButton_Click(object sender, RoutedEventArgs e)
    {
        Close();
    }
}

