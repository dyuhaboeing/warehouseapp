using System.Windows;
using WarehouseApp.Core.Data;
using WarehouseApp.Core.Models;
using WarehouseApp.Core.Services;

namespace WarehouseApp;

public partial class OrganizationWindow : Window
{
    public OrganizationWindow()
    {
        InitializeComponent();
        LoadData();
        OrgListBox.SelectionChanged += OrgListBox_SelectionChanged;
    }

    private void OrgListBox_SelectionChanged(object sender, System.Windows.Controls.SelectionChangedEventArgs e)
    {
        if (OrgListBox.SelectedItem is Organization org)
        {
            SelectedOrgText.Text = org.Name;
        }
        else
        {
            SelectedOrgText.Text = "Не выбрано";
        }
    }

    private void LoadData()
    {
        OrgListBox.ItemsSource = null;
        OrgListBox.ItemsSource = DataStore.Organizations;
    }

    private void AddButton_Click(object sender, RoutedEventArgs e)
    {
        var name = Microsoft.VisualBasic.Interaction.InputBox("Введите название организации:", "Новая организация");
        if (!string.IsNullOrWhiteSpace(name))
        {
            var org = new Organization { Name = name };
            DataStore.Organizations.Add(org);
            LoadData();
        }
    }

    private void EditButton_Click(object sender, RoutedEventArgs e)
    {
        if (OrgListBox.SelectedItem is Organization org)
        {
            var name = Microsoft.VisualBasic.Interaction.InputBox("Введите новое название организации:", "Изменить организацию", org.Name);
            if (!string.IsNullOrWhiteSpace(name))
            {
                org.Name = name;
                LoadData();
            }
        }
        else
        {
            MessageBox.Show("Выберите организацию!", "Внимание", MessageBoxButton.OK, MessageBoxImage.Warning);
        }
    }

    private void DeleteButton_Click(object sender, RoutedEventArgs e)
    {
        if (OrgListBox.SelectedItem is Organization org)
        {
            var confirmation = Microsoft.VisualBasic.Interaction.InputBox(
                $"Для подтверждения удаления введите название организации:\n{org.Name}", 
                "Подтверждение удаления");
            
            if (confirmation == org.Name)
            {
                DataStore.Organizations.Remove(org);
                DataStore.Warehouses.RemoveAll(w => w.OrganizationId == org.Id);
                var warehouseIds = DataStore.Warehouses.Where(w => w.OrganizationId == org.Id).Select(w => w.Id).ToList();
                DataStore.Products.RemoveAll(p => warehouseIds.Contains(p.WarehouseId));
                LoadData();
            }
            else if (!string.IsNullOrWhiteSpace(confirmation))
            {
                MessageBox.Show("Название не совпадает. Удаление отменено.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
        else
        {
            MessageBox.Show("Выберите организацию!", "Внимание", MessageBoxButton.OK, MessageBoxImage.Warning);
        }
    }

    private void OpenButton_Click(object sender, RoutedEventArgs e)
    {
        if (OrgListBox.SelectedItem is Organization org)
        {
            var window = new WarehouseWindow(org);
            window.ShowDialog();
            LoadData();
        }
        else
        {
            MessageBox.Show("Выберите организацию!", "Внимание", MessageBoxButton.OK, MessageBoxImage.Warning);
        }
    }

    private void CloseButton_Click(object sender, RoutedEventArgs e)
    {
        Close();
    }
}

