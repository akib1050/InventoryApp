using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;

namespace InventoryApp
{
    public static class CsvExporter
    {
        public static void Export(IEnumerable<Product> products, string filePath)
        {
            var text = new StringBuilder();
            text.AppendLine("Id,Name,Category,Price,Quantity");

            foreach (Product p in products)
            {
                text.Append(p.Id.ToString(CultureInfo.InvariantCulture)).Append(',');
                text.Append(Escape(p.Name)).Append(',');
                text.Append(Escape(p.Category)).Append(',');
                text.Append(p.Price.ToString("0.00", CultureInfo.InvariantCulture)).Append(',');
                text.Append(p.Quantity.ToString(CultureInfo.InvariantCulture)).AppendLine();
            }

            // UTF-8 with BOM so Excel detects the encoding.
            File.WriteAllText(filePath, text.ToString(), new UTF8Encoding(true));
        }

        private static string Escape(string value)
        {
            if (value.IndexOfAny(new[] { ',', '"', '\r', '\n' }) < 0)
                return value;
            return "\"" + value.Replace("\"", "\"\"") + "\"";
        }
    }
}
