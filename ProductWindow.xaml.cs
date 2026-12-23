using System.Globalization;
using System.Windows;
using System.Windows.Controls;

namespace InventoryApp
{
    /// <summary>WPF add/edit dialog. Shown modally from the WinForms main form.</summary>
    public partial class ProductWindow : Window
    {
        private readonly long _id;

        /// <summary>The validated product; set only when the dialog returns true.</summary>
        public Product? Result { get; private set; }

        /// <param name="existing">Product to edit, or null to add a new one.</param>
        public ProductWindow(Product? existing = null)
        {
            InitializeComponent();

            if (existing == null)
            {
                Title = "Add Product";
                PriceBox.Text = "0";
                QuantityBox.Text = "0";
            }
            else
            {
                Title = "Edit Product";
                _id = existing.Id;
                NameBox.Text = existing.Name;
                CategoryBox.Text = existing.Category;
                PriceBox.Text = existing.Price.ToString("0.00", CultureInfo.CurrentCulture);
                QuantityBox.Text = existing.Quantity.ToString(CultureInfo.CurrentCulture);
            }

            Loaded += (_, _) => NameBox.Focus();
        }

        private void Save_Click(object sender, RoutedEventArgs e)
        {
            string name = NameBox.Text.Trim();
            if (name.Length == 0)
            {
                Reject("Name is required.", NameBox);
                return;
            }

            if (!decimal.TryParse(PriceBox.Text, NumberStyles.Number, CultureInfo.CurrentCulture, out decimal price) || price < 0)
            {
                Reject("Price must be a number, 0 or greater.", PriceBox);
                return;
            }

            if (!int.TryParse(QuantityBox.Text, NumberStyles.Integer, CultureInfo.CurrentCulture, out int quantity) || quantity < 0)
            {
                Reject("Quantity must be a whole number, 0 or greater.", QuantityBox);
                return;
            }

            Result = new Product
            {
                Id = _id,
                Name = name,
                Category = CategoryBox.Text.Trim(),
                Price = price,
                Quantity = quantity
            };
            DialogResult = true; // closes the window
        }

        private void Reject(string message, TextBox box)
        {
            MessageBox.Show(this, message, Title, MessageBoxButton.OK, MessageBoxImage.Warning);
            box.Focus();
            box.SelectAll();
        }
    }
}
