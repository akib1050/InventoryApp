using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using System.Windows.Forms.Integration;
using System.Windows.Interop;

namespace InventoryApp
{
    /// <summary>WinForms main window: product grid plus a toolbar. Built in code, no designer file.</summary>
    public sealed class MainForm : Form
    {
        private readonly ProductRepository _repository;

        private readonly TextBox _searchBox = new TextBox { Width = 200, PlaceholderText = "Search name or category" };
        private readonly DataGridView _grid = new DataGridView();
        private readonly ToolStripStatusLabel _statusLabel = new ToolStripStatusLabel();

        private SummaryWindow? _summaryWindow;

        public MainForm(ProductRepository repository)
        {
            _repository = repository;

            Text = "Inventory";
            ClientSize = new Size(760, 440);
            MinimumSize = new Size(600, 300);
            StartPosition = FormStartPosition.CenterScreen;

            BuildLayout();
            LoadProducts();
        }

        private void BuildLayout()
        {
            var toolbar = new FlowLayoutPanel
            {
                Dock = DockStyle.Top,
                AutoSize = true,
                Padding = new Padding(6)
            };
            _searchBox.Margin = new Padding(3, 5, 12, 3);
            _searchBox.TextChanged += (_, _) => LoadProducts();
            toolbar.Controls.Add(_searchBox);
            toolbar.Controls.Add(MakeButton("Add...", (_, _) => AddProduct()));
            toolbar.Controls.Add(MakeButton("Edit...", (_, _) => EditSelectedProduct()));
            toolbar.Controls.Add(MakeButton("Delete", (_, _) => DeleteSelectedProduct()));
            toolbar.Controls.Add(MakeButton("Export CSV...", (_, _) => ExportCsv()));
            toolbar.Controls.Add(MakeButton("Summary", (_, _) => ShowSummary()));

            _grid.Dock = DockStyle.Fill;
            _grid.ReadOnly = true;
            _grid.MultiSelect = false;
            _grid.AllowUserToAddRows = false;
            _grid.AllowUserToDeleteRows = false;
            _grid.AllowUserToResizeRows = false;
            _grid.RowHeadersVisible = false;
            _grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            _grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            _grid.AutoGenerateColumns = false;
            _grid.Columns.Add(MakeColumn(nameof(Product.Name), "Name", 35));
            _grid.Columns.Add(MakeColumn(nameof(Product.Category), "Category", 25));
            _grid.Columns.Add(MakeColumn(nameof(Product.Price), "Price", 20, "N2"));
            _grid.Columns.Add(MakeColumn(nameof(Product.Quantity), "Quantity", 20, "N0"));
            _grid.CellDoubleClick += (_, e) =>
            {
                if (e.RowIndex >= 0)
                    EditSelectedProduct();
            };

            var statusBar = new StatusStrip();
            statusBar.Items.Add(_statusLabel);

            // Fill control first so the docked bars reserve their space.
            Controls.Add(_grid);
            Controls.Add(toolbar);
            Controls.Add(statusBar);
        }

        private static Button MakeButton(string text, EventHandler onClick)
        {
            var button = new Button { Text = text, AutoSize = true };
            button.Click += onClick;
            return button;
        }

        private static DataGridViewTextBoxColumn MakeColumn(string property, string header, int weight, string? format = null)
        {
            var column = new DataGridViewTextBoxColumn
            {
                DataPropertyName = property,
                HeaderText = header,
                FillWeight = weight
            };
            if (format != null)
            {
                column.DefaultCellStyle.Format = format;
                column.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            }
            return column;
        }

        // ---- Data ----

        private Product? SelectedProduct => _grid.CurrentRow?.DataBoundItem as Product;

        /// <summary>Reloads the grid (honouring the search box) and refreshes the summary window if open.</summary>
        private void LoadProducts(long? selectId = null)
        {
            selectId ??= SelectedProduct?.Id;

            List<Product> products = _repository.GetAll(_searchBox.Text);
            _grid.DataSource = products;
            _statusLabel.Text = products.Count + (products.Count == 1 ? " product" : " products");

            if (selectId != null)
            {
                foreach (DataGridViewRow row in _grid.Rows)
                {
                    if (row.DataBoundItem is Product p && p.Id == selectId)
                    {
                        _grid.CurrentCell = row.Cells[0];
                        break;
                    }
                }
            }

            RefreshSummary();
        }

        // ---- Feature 1: add / edit through a modal WPF window ----

        private void AddProduct()
        {
            Product? product = ShowProductDialog(null);
            if (product == null)
                return;

            _repository.Insert(product);
            LoadProducts();
        }

        private void EditSelectedProduct()
        {
            Product? selected = SelectedProduct;
            if (selected == null)
                return;

            Product? product = ShowProductDialog(selected);
            if (product == null)
                return;

            _repository.Update(product);
            LoadProducts(product.Id);
        }

        /// <summary>Opens the WPF dialog owned by this form. Returns null if cancelled.</summary>
        private Product? ShowProductDialog(Product? existing)
        {
            var window = new ProductWindow(existing);
            // Makes the WinForms form the owner: dialog stays on top of it and centers over it.
            new WindowInteropHelper(window).Owner = Handle;
            return window.ShowDialog() == true ? window.Result : null;
        }

        // ---- Feature 2: delete with confirmation ----

        private void DeleteSelectedProduct()
        {
            Product? selected = SelectedProduct;
            if (selected == null)
                return;

            DialogResult answer = MessageBox.Show(this,
                "Delete \"" + selected.Name + "\"?", "Delete Product",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2);
            if (answer != DialogResult.Yes)
                return;

            _repository.Delete(selected.Id);
            LoadProducts();
        }

        // ---- Feature 3: search is the TextChanged handler on _searchBox -> LoadProducts ----

        // ---- Feature 4: CSV export of the rows currently shown ----

        private void ExportCsv()
        {
            using var dialog = new SaveFileDialog
            {
                Filter = "CSV files (*.csv)|*.csv",
                FileName = "products.csv"
            };
            if (dialog.ShowDialog(this) != DialogResult.OK)
                return;

            try
            {
                var products = (List<Product>)_grid.DataSource!;
                CsvExporter.Export(products, dialog.FileName);
                _statusLabel.Text = "Exported " + products.Count + " rows to " + dialog.FileName;
            }
            catch (Exception ex) when (ex is System.IO.IOException || ex is UnauthorizedAccessException)
            {
                MessageBox.Show(this, "Could not write the file:\n" + ex.Message, "Export CSV",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ---- Feature 5: modeless WPF summary window, kept in sync with the data ----

        private void ShowSummary()
        {
            if (_summaryWindow != null)
            {
                _summaryWindow.Activate();
                return;
            }

            _summaryWindow = new SummaryWindow();
            new WindowInteropHelper(_summaryWindow).Owner = Handle;
            // Required for a modeless WPF window in a WinForms message loop, or keyboard input is lost.
            ElementHost.EnableModelessKeyboardInterop(_summaryWindow);
            _summaryWindow.Closed += (_, _) => _summaryWindow = null;

            RefreshSummary();
            _summaryWindow.Show();
        }

        private void RefreshSummary()
        {
            // Summary always covers the whole table, not just the filtered rows.
            _summaryWindow?.ShowData(_repository.GetAll());
        }
    }
}
