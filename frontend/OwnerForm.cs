using Project.Owner;
using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace GamingStore.Frontend
{
    internal sealed class OwnerForm : Form
    {
        private readonly StoreContext context;
        private readonly DataGridView games = Ui.Grid();
        private readonly DataGridView sales = Ui.Grid();
        private readonly TextBox name = Ui.TextBox("Game name");
        private readonly TextBox price = Ui.TextBox("Price");
        private readonly TextBox stock = Ui.TextBox("Stock");
        private readonly TextBox category = Ui.TextBox("Category");
        private readonly TextBox search = Ui.TextBox("Search game name");
        private readonly Label revenue = Ui.Label("Total sales: PKR 0");

        public OwnerForm(StoreContext context)
        {
            this.context = context;
            Text = "Owner Panel";
            StartPosition = FormStartPosition.CenterParent;
            MinimumSize = new Size(680, 450);
            Size = new Size(1050, 700);

            TabControl tabs = new TabControl { Dock = DockStyle.Fill };
            tabs.TabPages.Add(BuildGamesPage());
            tabs.TabPages.Add(BuildSalesPage());
            tabs.TabPages.Add(BuildFilesPage());
            TableLayoutPanel root = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 2 };
            root.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            root.RowStyles.Add(new RowStyle(SizeType.Absolute, 48));
            FlowLayoutPanel footer = new FlowLayoutPanel { Dock = DockStyle.Fill, FlowDirection = FlowDirection.RightToLeft, Padding = new Padding(5), BackColor = Ui.Canvas };
            footer.Controls.Add(Ui.Button("Exit owner panel", Close));
            root.Controls.Add(tabs, 0, 0);
            root.Controls.Add(footer, 0, 1);
            Controls.Add(root);
            RefreshGames();
            RefreshSales();
        }

        private TabPage BuildGamesPage()
        {
            TabPage page = Ui.Page("Games");
            TableLayoutPanel layout = new TableLayoutPanel { Dock = DockStyle.Fill, RowCount = 2, ColumnCount = 1 };
            layout.Size = new Size(1200, 760);
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 145));
            layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            FlowLayoutPanel actions = Ui.Actions();
            actions.Controls.Add(Ui.Label("Name")); actions.Controls.Add(name);
            actions.Controls.Add(Ui.Label("Price")); actions.Controls.Add(price);
            actions.Controls.Add(Ui.Label("Stock")); actions.Controls.Add(stock);
            actions.Controls.Add(Ui.Label("Category")); actions.Controls.Add(category);
            actions.Controls.Add(Ui.Button("Add Game", AddGame));
            actions.Controls.Add(Ui.Button("Update selected", UpdateGame));
            actions.Controls.Add(Ui.Button("Delete selected", DeleteGame));
            actions.Controls.Add(search);
            actions.Controls.Add(Ui.Button("Search", SearchGame));
            actions.Controls.Add(Ui.Button("View all", RefreshGames));
            actions.Controls.Add(Ui.Button("Low stock", ShowLowStock));
            actions.Controls.Add(Ui.Button("Sort by price", SortGames));
            layout.Controls.Add(actions, 0, 0);
            layout.Controls.Add(games, 0, 1);
            Ui.SetScrollableContent(page, layout, new Size(1200, 760));
            return page;
        }

        private TabPage BuildSalesPage()
        {
            TabPage page = Ui.Page("Sales");
            TableLayoutPanel layout = new TableLayoutPanel { Dock = DockStyle.Fill, RowCount = 2, ColumnCount = 1 };
            layout.Size = new Size(1200, 760);
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 70));
            layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            FlowLayoutPanel actions = Ui.Actions();
            actions.Controls.Add(revenue);
            actions.Controls.Add(Ui.Button("Refresh sales history", RefreshSales));
            layout.Controls.Add(actions, 0, 0);
            layout.Controls.Add(sales, 0, 1);
            Ui.SetScrollableContent(page, layout, new Size(1200, 760));
            return page;
        }

        private TabPage BuildFilesPage()
        {
            TabPage page = Ui.Page("File options");
            FlowLayoutPanel actions = Ui.Actions();
            actions.Dock = DockStyle.Top;
            actions.Controls.Add(Ui.Button("Save games to file", () => RunFileAction(() => context.OwnerService.SaveGamesToFile(), "Games saved.")));
            actions.Controls.Add(Ui.Button("Load games from file", () => RunFileAction(() => context.OwnerService.LoadGamesFromFile(), "Games loaded.")));
            actions.Controls.Add(Ui.Button("Save sales history", () => RunFileAction(() => context.OwnerService.SaveSalesToFile(), "Sales history saved.")));
            actions.Controls.Add(Ui.Button("Load sales history", () => RunFileAction(() => context.OwnerService.LoadSalesFromFile(), "Sales history loaded.")));
            actions.Size = new Size(1200, 760);
            Ui.SetScrollableContent(page, actions, new Size(1200, 760));
            return page;
        }

        private void AddGame()
        {
            float parsedPrice; int parsedStock;
            if (string.IsNullOrWhiteSpace(name.Text) || string.IsNullOrWhiteSpace(category.Text) ||
                !float.TryParse(price.Text, out parsedPrice) || parsedPrice <= 0 ||
                !int.TryParse(stock.Text, out parsedStock) || parsedStock < 0)
            { Ui.Notice("Enter a name and category, a price greater than zero, and a stock value of zero or more."); return; }

            if (context.OwnerService.SearchGame(name.Text.Trim()) != null)
            { Ui.Notice("A game with that name already exists."); return; }
            context.OwnerService.AddGame(new OwnerModel { Name = name.Text.Trim(), Price = parsedPrice, Stock = parsedStock, Category = category.Text.Trim() });
            ClearInputs(); RefreshGames(); Ui.Notice("Game added successfully.");
        }

        private void UpdateGame()
        {
            OwnerModel selected = SelectedGame();
            if (selected == null) { Ui.Notice("Select a game in the table first."); return; }
            float parsedPrice; int parsedStock;
            if (!float.TryParse(price.Text, out parsedPrice) || parsedPrice <= 0 || !int.TryParse(stock.Text, out parsedStock) || parsedStock < 0)
            { Ui.Notice("Enter a price greater than zero and a stock value of zero or more."); return; }
            if (context.OwnerService.UpdateGame(selected.Name, parsedPrice, parsedStock)) { RefreshGames(); Ui.Notice("Game updated."); }
            else Ui.Notice("Game could not be updated.");
        }

        private void DeleteGame()
        {
            OwnerModel selected = SelectedGame();
            if (selected == null) { Ui.Notice("Select a game in the table first."); return; }
            if (Ui.Confirm("Delete " + selected.Name + "?"))
            { context.OwnerService.DeleteGame(selected.Name); RefreshGames(); }
        }

        private void SearchGame()
        {
            OwnerModel found = context.OwnerService.SearchGame(search.Text.Trim());
            if (found == null) { games.DataSource = null; Ui.Notice("Game not found."); return; }
            games.DataSource = new[] { found };
        }

        private void ShowLowStock() { games.DataSource = context.OwnerService.GetLowStockGames().ToList(); }
        private void SortGames() { games.DataSource = context.OwnerService.SortGamesByPrice().ToList(); }
        private void RefreshGames() { games.DataSource = context.OwnerService.ViewGame().ToList(); }

        private void RefreshSales()
        {
            sales.DataSource = context.OwnerService.GetSalesHistory().ToList();
            revenue.Text = "Total sales: PKR " + context.OwnerService.GetTotalSales().ToString("0.##");
        }

        private OwnerModel SelectedGame()
        {
            return games.CurrentRow == null ? null : games.CurrentRow.DataBoundItem as OwnerModel;
        }

        private void ClearInputs() { name.Clear(); price.Clear(); stock.Clear(); category.Clear(); }

        private void RunFileAction(Action action, string success)
        {
            try { action(); RefreshGames(); RefreshSales(); Ui.Notice(success); }
            catch (Exception ex) { Ui.Notice("File operation failed: " + ex.Message); }
        }
    }
}
