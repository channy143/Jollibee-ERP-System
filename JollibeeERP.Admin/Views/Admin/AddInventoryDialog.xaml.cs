using System.Windows;
using System.Windows.Controls;

namespace JollibeeERP.Views.Admin
{
    public partial class AddInventoryDialog : Window
    {
        public string ItemCode { get; private set; } = string.Empty;
        public string ItemName { get; private set; } = string.Empty;
        public string Category { get; private set; } = string.Empty;
        public int Quantity { get; private set; }
        public string Unit { get; private set; } = string.Empty;
        public int ReorderLevel { get; private set; }
        public string Supplier { get; private set; } = string.Empty;
        public decimal UnitCost { get; private set; }

        public AddInventoryDialog()
        {
            InitializeComponent();
            CategoryComboBox.SelectedIndex = 0;
        }

        private void AddItem_Click(object sender, RoutedEventArgs e)
        {
            // Validation
            if (string.IsNullOrWhiteSpace(ItemCodeTextBox.Text))
            {
                MessageBox.Show("Please enter an item code.", "Validation Error", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (string.IsNullOrWhiteSpace(ItemNameTextBox.Text))
            {
                MessageBox.Show("Please enter an item name.", "Validation Error", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (!int.TryParse(QuantityTextBox.Text, out int quantity) || quantity < 0)
            {
                MessageBox.Show("Please enter a valid quantity.", "Validation Error", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (!int.TryParse(ReorderLevelTextBox.Text, out int reorderLevel) || reorderLevel < 0)
            {
                MessageBox.Show("Please enter a valid reorder level.", "Validation Error", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (!decimal.TryParse(UnitCostTextBox.Text, out decimal unitCost) || unitCost < 0)
            {
                MessageBox.Show("Please enter a valid unit cost (0 or greater).", "Validation Error", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            // Set properties
            ItemCode = ItemCodeTextBox.Text;
            ItemName = ItemNameTextBox.Text;
            Category = (CategoryComboBox.SelectedItem as ComboBoxItem)?.Content?.ToString() ?? "Supplies";
            Quantity = quantity;
            Unit = (UnitComboBox.SelectedItem as ComboBoxItem)?.Content?.ToString() ?? "kg";
            ReorderLevel = reorderLevel;
            Supplier = SupplierTextBox.Text;
            UnitCost = unitCost;

            DialogResult = true;
            Close();
        }

        private void Cancel_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }
    }
}
