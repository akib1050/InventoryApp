using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Windows;

namespace InventoryApp
{
    /// <summary>WPF summary window. Shown modeless; the main form pushes fresh data after every change.</summary>
    public partial class SummaryWindow : Window
    {
        public const int LowStockThreshold = 5;

        public SummaryWindow()
        {
            InitializeComponent();
            LowStockLabel.Text = "Low stock (under " + LowStockThreshold + "):";
        }

        public void ShowData(IReadOnlyCollection<Product> products)
        {
            ProductCountText.Text = products.Count.ToString(CultureInfo.CurrentCulture);
            TotalUnitsText.Text = products.Sum(p => (long)p.Quantity).ToString("N0", CultureInfo.CurrentCulture);
            StockValueText.Text = products.Sum(p => p.Price * p.Quantity).ToString("N2", CultureInfo.CurrentCulture);
            LowStockText.Text = products.Count(p => p.Quantity < LowStockThreshold).ToString(CultureInfo.CurrentCulture);
        }
    }
}
