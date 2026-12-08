using System.Drawing;
using System.Windows.Forms;

namespace GamingStore.Frontend
{
    internal sealed class MainForm : Form
    {
        private readonly StoreContext context;

        public MainForm(StoreContext context)
        {
            this.context = context;
            Text = "Gaming Store System";
            StartPosition = FormStartPosition.CenterScreen;
            MinimumSize = new Size(560, 390);
            Size = new Size(720, 470);
            BackColor = Ui.Canvas;

            TableLayoutPanel layout = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 5, Padding = new Padding(35) };
            layout.RowStyles.Add(new RowStyle(SizeType.Percent, 30));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 48));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 55));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 55));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 55));
            Label title = new Label { Text = "GAMING STORE SYSTEM", Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleCenter, Font = new Font("Segoe UI", 22, FontStyle.Bold), ForeColor = Ui.Ink };
            Label subtitle = new Label { Text = "Choose a panel to continue", Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleCenter, ForeColor = Ui.Ink };
            Button owner = Ui.Button("Owner Login", OpenOwner);
            owner.Anchor = AnchorStyles.None;
            Button customer = Ui.Button("Customer Panel", OpenCustomer);
            customer.Anchor = AnchorStyles.None;
            Button exit = Ui.Button("Exit", Close);
            exit.Anchor = AnchorStyles.None;
            layout.Controls.Add(title, 0, 0);
            layout.Controls.Add(subtitle, 0, 1);
            layout.Controls.Add(owner, 0, 2);
            layout.Controls.Add(customer, 0, 3);
            layout.Controls.Add(exit, 0, 4);
            Controls.Add(layout);
        }

        private void OpenOwner()
        {
            using (LoginForm login = new LoginForm("Owner login"))
            {
                if (login.ShowDialog(this) != DialogResult.OK) return;
                if (login.Username != "admin" || login.Password != "admin")
                {
                    Ui.Notice("Invalid username or password.", "Owner login");
                    return;
                }
            }

            using (OwnerForm form = new OwnerForm(context)) form.ShowDialog(this);
        }

        private void OpenCustomer()
        {
            using (CustomerForm form = new CustomerForm(context)) form.ShowDialog(this);
        }
    }
}
