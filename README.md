# InventoryApp

A small sample showing how to open WPF windows from a C# WinForms desktop application, with SQLite for storage. The code is deliberately plain: no themes, animations or custom styling.

![Main window](docs/main-window.png)

## Features

- **Add / edit in a WPF window** – a modal WPF dialog owned by the WinForms main form, with basic validation.
- **Delete** – with a confirmation prompt.
- **Search** – filters the grid by name or category as you type.
- **CSV export** – saves the rows currently shown in the grid.
- **Summary in a WPF window** – a non-modal window that updates after every change.

| Edit dialog (WPF, modal) | Summary (WPF, non-modal) |
| --- | --- |
| ![Edit Product dialog](docs/edit-product.png) | ![Inventory Summary window](docs/summary.png) |

## Run

Requires Windows and the [.NET 10 SDK](https://dotnet.microsoft.com/download).

```
dotnet run
```

On first run the app creates `inventory.db` next to the executable and adds four sample products.

## How the WinForms / WPF integration works

The project file enables both UI stacks:

```xml
<UseWindowsForms>true</UseWindowsForms>
<UseWPF>true</UseWPF>
```

**Modal WPF window** (`MainForm.ShowProductDialog`): set the WinForms form as the owner, then call `ShowDialog()`.

```csharp
var window = new ProductWindow(existing);
new WindowInteropHelper(window).Owner = Handle;
return window.ShowDialog() == true ? window.Result : null;
```

**Non-modal WPF window** (`MainForm.ShowSummary`): also call `EnableModelessKeyboardInterop`, otherwise the WPF window does not receive keyboard input from the WinForms message loop.

```csharp
new WindowInteropHelper(_summaryWindow).Owner = Handle;
ElementHost.EnableModelessKeyboardInterop(_summaryWindow);
_summaryWindow.Show();
```

## Files

| File | Purpose |
| --- | --- |
| `Program.cs` | Entry point; opens the database and the main form |
| `MainForm.cs` | WinForms main window (grid and toolbar), built in code |
| `ProductWindow.xaml` | WPF add/edit dialog |
| `SummaryWindow.xaml` | WPF summary window |
| `ProductRepository.cs` | All SQLite access (`Microsoft.Data.Sqlite`) |
| `CsvExporter.cs` | CSV export |
| `Product.cs` | Product model |
