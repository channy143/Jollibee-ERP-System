using System.Windows;
using JollibeeERP.Models;

namespace JollibeeERP.Views.Admin
{
    public partial class EditInventoryDialog : Window
    {
        public string ItemName { get; set; } = string.Empty;
        public string Category { get; set; } = string.Empty;
        public decimal Quantity { get; set; }
        public string Unit { get; set; } = string.Empty;
        public decimal ReorderLevel { get; set; }
        public decimal UnitCost { get; set; }

        public EditInventoryDialog(Ingredient item)
        {
            InitializeComponent();
            
            // Populate fields with existing data
            ItemCodeTextBox.Text = item.ItemCode;
            ItemCodeTextBox.IsReadOnly = true; // Item code shouldn't be changed
            ItemNameTextBox.Text = item.ItemName;
            CategoryTextBox.Text = item.Category;
            QuantityTextBox.Text = item.Quantity.ToString();
            UnitTextBox.Text = item.Unit;
            ReorderLevelTextBox.Text = item.ReorderLevel.ToString();
            UnitCostTextBox.Text = item.UnitCost.ToString();
        }

        private void Save_Click(object sender, RoutedEventArgs e)
        {
            if (!ValidateInputs())
                return;

            ItemName = ItemNameTextBox.Text;
            Category = CategoryTextBox.Text;
            Quantity = decimal.Parse(QuantityTextBox.Text);
            Unit = UnitTextBox.Text;
            ReorderLevel = decimal.Parse(ReorderLevelTextBox.Text);
            UnitCost = decimal.Parse(UnitCostTextBox.Text);

            DialogResult = true;
            Close();
        }

        private void Cancel_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }

        private bool ValidateInputs()
        {
            if (string.IsNullOrWhiteSpace(ItemNameTextBox.Text))
            {
                MessageBox.Show("Please enter an item name.", "Validation Error", MessageBoxButton.OK, MessageBoxImage.Warning);
                return false;
            }

            if (string.IsNullOrWhiteSpace(CategoryTextBox.Text))
            {
                MessageBox.Show("Please enter a category.", "Validation Error", MessageBoxButton.OK, MessageBoxImage.Warning);
                return false;
            }

            if (!decimal.TryParse(QuantityTextBox.Text, out decimal quantity) || quantity < 0)
            {
                MessageBox.Show("Please enter a valid quantity (0 or greater).", "Validation Error", MessageBoxButton.OK, MessageBoxImage.Warning);
                return false;
            }

            if (string.IsNullOrWhiteSpace(UnitTextBox.Text))
            {
                MessageBox.Show("Please enter a unit.", "Validation Error", MessageBoxButton.OK, MessageBoxImage.Warning);
                return false;
            }

            if (!decimal.TryParse(ReorderLevelTextBox.Text, out decimal reorderLevel) || reorderLevel < 0)
            {
                MessageBox.Show("Please enter a valid reorder level (0 or greater).", "Validation Error", MessageBoxButton.OK, MessageBoxImage.Warning);
                return false;
            }

            if (!decimal.TryParse(UnitCostTextBox.Text, out decimal unitCost) || unitCost < 0)
            {
                MessageBox.Show("Please enter a valid unit cost (0 or greater).", "Validation Error", MessageBoxButton.OK, MessageBoxImage.Warning);
                return false;
            }

            return true;
        }
    }
}
