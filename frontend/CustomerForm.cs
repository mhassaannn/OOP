using Project.Customer;
using Project.Owner;
using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace GamingStore.Frontend
{
    internal sealed class CustomerForm : Form
    {
        private readonly StoreContext context;
        private readonly TabControl tabs = new TabControl { Dock = DockStyle.Fill };
        private CustomerModel activeCustomer;
        private readonly DataGridView customerGrid = Ui.Grid();
        private readonly DataGridView gamesGrid = Ui.Grid();
        private readonly DataGridView cartGrid = Ui.Grid();
        private readonly DataGridView historyGrid = Ui.Grid();
        private readonly TextBox id = Ui.TextBox("Positive ID");
        private readonly TextBox fullName = Ui.TextBox("Full name");
        private readonly TextBox username = Ui.TextBox("Username");
        private readonly TextBox password = Ui.TextBox("Password");
        private readonly TextBox loginUsername = Ui.TextBox("Username");
        private readonly TextBox loginPassword = Ui.TextBox("Password");
        private readonly TextBox search = Ui.TextBox("Game name");
        private readonly TextBox category = Ui.TextBox("Category");
        private readonly TextBox quantity = Ui.TextBox("Quantity");
        private readonly TextBox cartQuantity = Ui.TextBox("New quantity");
        private readonly Label status = Ui.Label("Log in first to browse games and shop.");
        private readonly Label cartTotal = Ui.Label("Cart total: PKR 0");

        public CustomerForm(StoreContext context)
        {
            this.context = context;
            Text = "Customer Panel";
            StartPosition = FormStartPosition.CenterParent;
            MinimumSize = new Size(680, 450);
            Size = new Size(1050, 700);

            tabs.TabPages.Add(BuildAccountPage());
            tabs.TabPages.Add(BuildStorePage());
            tabs.TabPages.Add(BuildCartPage());
            tabs.TabPages.Add(BuildHistoryPage());
            tabs.Selecting += (sender, e) =>
            {
                if (activeCustomer == null && e.TabPage != tabs.TabPages[0])
                {
                    e.Cancel = true;
                    Ui.Notice("Please log in on the Account tab before browsing games or using the cart and purchase options.");
                }
            };
            TableLayoutPanel root = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 2 };
            root.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            root.RowStyles.Add(new RowStyle(SizeType.Absolute, 48));
            FlowLayoutPanel footer = new FlowLayoutPanel { Dock = DockStyle.Fill, FlowDirection = FlowDirection.RightToLeft, Padding = new Padding(5), BackColor = Ui.Canvas };
            footer.Controls.Add(Ui.Button("Exit / Logout", ExitPanel));
            root.Controls.Add(tabs, 0, 0);
            root.Controls.Add(footer, 0, 1);
            Controls.Add(root);
            RefreshCustomers();
            RefreshGames();
            RefreshCart();
            SetShoppingEnabled(false);
        }

        private TabPage BuildAccountPage()
        {
            TabPage page = Ui.Page("Account");
            TableLayoutPanel layout = new TableLayoutPanel { Dock = DockStyle.Fill, RowCount = 2, ColumnCount = 1 };
            layout.Size = new Size(1200, 760);
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 220));
            layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            FlowLayoutPanel actions = Ui.Actions();
            actions.Controls.Add(Ui.Label("Customer login"));
            actions.Controls.Add(Ui.Label("Login username")); actions.Controls.Add(loginUsername);
            actions.Controls.Add(Ui.Label("Password")); actions.Controls.Add(loginPassword);
            actions.Controls.Add(Ui.Button("Customer login", Login));
            actions.Controls.Add(status);
            actions.Controls.Add(Ui.Label("Register new customer: ID")); actions.Controls.Add(id);
            actions.Controls.Add(Ui.Label("Name")); actions.Controls.Add(fullName);
            actions.Controls.Add(Ui.Label("Username")); actions.Controls.Add(username);
            actions.Controls.Add(Ui.Label("Password")); actions.Controls.Add(password);
            actions.Controls.Add(Ui.Button("Register customer", Register));
            actions.Controls.Add(Ui.Button("Logout", Logout));
            actions.Controls.Add(Ui.Button("View registered customers", RefreshCustomers));
            layout.Controls.Add(actions, 0, 0);
            layout.Controls.Add(customerGrid, 0, 1);
            Ui.SetScrollableContent(page, layout, new Size(1200, 760));
            password.UseSystemPasswordChar = true;
            loginPassword.UseSystemPasswordChar = true;
            return page;
        }

        private TabPage BuildStorePage()
        {
            TabPage page = Ui.Page("Browse and search games");
            TableLayoutPanel layout = new TableLayoutPanel { Dock = DockStyle.Fill, RowCount = 2, ColumnCount = 1 };
            layout.Size = new Size(1200, 760);
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 145));
            layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            FlowLayoutPanel actions = Ui.Actions();
            actions.Controls.Add(Ui.Button("Browse games", RefreshGames));
            actions.Controls.Add(Ui.Label("Name"));
            actions.Controls.Add(search);
            actions.Controls.Add(Ui.Button("Search game", SearchGame));
            actions.Controls.Add(Ui.Label("Category"));
            actions.Controls.Add(category);
            actions.Controls.Add(Ui.Button("Filter by category", FilterGames));
            actions.Controls.Add(Ui.Label("Quantity"));
            actions.Controls.Add(quantity);
            actions.Controls.Add(Ui.Button("Add selected game to cart", AddToCart));
            layout.Controls.Add(actions, 0, 0);
            layout.Controls.Add(gamesGrid, 0, 1);
            Ui.SetScrollableContent(page, layout, new Size(1200, 760));
            return page;
        }

        private TabPage BuildCartPage()
        {
            TabPage page = Ui.Page("Shopping cart");
            TableLayoutPanel layout = new TableLayoutPanel { Dock = DockStyle.Fill, RowCount = 2, ColumnCount = 1 };
            layout.Size = new Size(1200, 760);
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 90));
            layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            FlowLayoutPanel actions = Ui.Actions();
            actions.Controls.Add(Ui.Button("View cart", RefreshCart));
            actions.Controls.Add(Ui.Label("New quantity"));
            actions.Controls.Add(cartQuantity);
            actions.Controls.Add(Ui.Button("Update selected quantity", UpdateCart));
            actions.Controls.Add(Ui.Button("Remove selected game", RemoveFromCart));
            actions.Controls.Add(Ui.Button("Purchase games", Purchase));
            actions.Controls.Add(cartTotal);
            layout.Controls.Add(actions, 0, 0);
            layout.Controls.Add(cartGrid, 0, 1);
            Ui.SetScrollableContent(page, layout, new Size(1200, 760));
            return page;
        }

        private TabPage BuildHistoryPage()
        {
            TabPage page = Ui.Page("Purchase history");
            TableLayoutPanel layout = new TableLayoutPanel { ColumnCount = 1, RowCount = 1, Size = new Size(1200, 760) };
            layout.Controls.Add(historyGrid, 0, 0);
            Ui.SetScrollableContent(page, layout, new Size(1200, 760));
            return page;
        }

        private void Register()
        {
            int customerId;
            if (!int.TryParse(id.Text, out customerId) || customerId <= 0 || string.IsNullOrWhiteSpace(fullName.Text) || string.IsNullOrWhiteSpace(username.Text) || string.IsNullOrWhiteSpace(password.Text))
            { Ui.Notice("Enter a positive customer ID, name, username, and password."); return; }
            if (context.CustomerService.GetAllCustomers().Any(c => c.CustomerId == customerId)) { Ui.Notice("This customer ID is already registered."); return; }
            if (context.CustomerService.GetAllCustomers().Any(c => string.Equals(c.Username, username.Text.Trim(), StringComparison.OrdinalIgnoreCase))) { Ui.Notice("This username is already taken."); return; }
            context.CustomerService.AddCustomer(new CustomerModel { CustomerId = customerId, Name = fullName.Text.Trim(), Username = username.Text.Trim(), Password = password.Text });
            RefreshCustomers();
            Ui.Notice("Customer registered successfully.");
            id.Clear(); fullName.Clear(); username.Clear(); password.Clear();
        }

        private void Login()
        {
            if (activeCustomer != null) { Ui.Notice("A customer is already logged in. Log out first."); return; }
            string loginName = loginUsername.Text.Trim();
            if (!context.CustomerService.Login(loginName, loginPassword.Text)) { Ui.Notice("Invalid username or password."); return; }
            activeCustomer = context.CustomerService.GetCustomerByUsername(loginName);
            context.CustomerService.SetActiveCustomer(activeCustomer.CustomerId);
            status.Text = "Logged in as " + activeCustomer.Name;
            SetShoppingEnabled(true);
            RefreshCart(); RefreshHistory();
            Ui.Notice("Welcome, " + activeCustomer.Name + "!");
        }

        private void Logout()
        {
            if (activeCustomer == null) return;
            context.CustomerService.ClearActiveCustomer();
            activeCustomer = null;
            status.Text = "Logged out. Log in first to browse games and shop.";
            SetShoppingEnabled(false);
            RefreshCart(); historyGrid.DataSource = null;
        }

        private void ExitPanel()
        {
            if (activeCustomer != null) Logout();
            Close();
        }

        private void SetShoppingEnabled(bool enabled)
        {
            gamesGrid.Enabled = enabled;
            cartGrid.Enabled = enabled;
            historyGrid.Enabled = enabled;
        }

        private void RefreshCustomers() { customerGrid.DataSource = context.CustomerService.GetAllCustomers().Select(c => new { c.CustomerId, c.Name, c.Username }).ToList(); }
        private void RefreshGames() { gamesGrid.DataSource = context.CustomerService.GetAvailableGames().Select(g => new { g.Name, g.Price, g.Stock, g.Category }).ToList(); }

        private void SearchGame()
        {
            OwnerModel game = context.CustomerService.SearchGame(search.Text.Trim());
            gamesGrid.DataSource = game == null ? null : new[] { game }.Select(g => new { g.Name, g.Price, g.Stock, g.Category }).ToList();
            if (game == null) Ui.Notice("Game not found.");
        }

        private void FilterGames()
        {
            gamesGrid.DataSource = context.CustomerService.FilterGamesByCategory(category.Text.Trim()).Select(g => new { g.Name, g.Price, g.Stock, g.Category }).ToList();
            if (gamesGrid.Rows.Count == 0) Ui.Notice("No games found in this category.");
        }

        private void AddToCart()
        {
            OwnerModel game = gamesGrid.CurrentRow == null ? null : context.CustomerService.SearchGame(Convert.ToString(gamesGrid.CurrentRow.Cells["Name"].Value));
            int parsedQuantity;
            if (game == null) { Ui.Notice("Select a game in the table first."); return; }
            if (!int.TryParse(quantity.Text, out parsedQuantity) || parsedQuantity <= 0) { Ui.Notice("Enter a quantity greater than zero."); return; }
            if (context.CustomerService.AddToCart(game, parsedQuantity)) { RefreshCart(); Ui.Notice("Game added to cart."); }
            else Ui.Notice("Unable to add the game. Check available stock.");
        }

        private void RefreshCart()
        {
            cartGrid.DataSource = context.CustomerService.GetCartItems().Select(i => new { Game = i.Game.Name, i.Game.Price, i.Quantity, Subtotal = i.Game.Price * i.Quantity }).ToList();
            cartTotal.Text = "Cart total: PKR " + context.CustomerService.GetCartTotal().ToString("0.##");
        }

        private void UpdateCart()
        {
            string gameName = SelectedCartGame(); int parsedQuantity;
            if (gameName == null) { Ui.Notice("Select a game in the cart first."); return; }
            if (!int.TryParse(cartQuantity.Text, out parsedQuantity) || parsedQuantity <= 0) { Ui.Notice("Enter a quantity greater than zero."); return; }
            if (context.CustomerService.UpdateCartQuantity(gameName, parsedQuantity)) RefreshCart();
            else Ui.Notice("Unable to update quantity. Check available stock.");
        }

        private void RemoveFromCart()
        {
            string gameName = SelectedCartGame();
            if (gameName == null) { Ui.Notice("Select a game in the cart first."); return; }
            if (context.CustomerService.RemoveFromCart(gameName)) RefreshCart();
            else Ui.Notice("Game was not found in your cart.");
        }

        private string SelectedCartGame()
        {
            return cartGrid.CurrentRow == null ? null : Convert.ToString(cartGrid.CurrentRow.Cells["Game"].Value);
        }

        private void Purchase()
        {
            if (activeCustomer == null) return;
            if (context.CustomerService.GetCartItems().Count == 0) { Ui.Notice("Your shopping cart is empty."); return; }
            if (!Ui.Confirm("Complete this purchase for PKR " + context.CustomerService.GetCartTotal().ToString("0.##") + "?")) return;
            if (context.CustomerService.Checkout(activeCustomer))
            { RefreshCart(); RefreshGames(); RefreshHistory(); Ui.Notice("Purchase completed successfully. Thank you for shopping!"); }
            else Ui.Notice("Purchase could not be completed. Please check stock and try again.");
        }

        private void RefreshHistory()
        {
            if (activeCustomer == null) { historyGrid.DataSource = null; return; }
            historyGrid.DataSource = context.CustomerService.GetCustomerPurchaseHistory(activeCustomer.CustomerId).Select(s => new { s.GameName, s.QuantitySold, s.SalePrice, s.TotalAmount }).ToList();
        }
    }
}
