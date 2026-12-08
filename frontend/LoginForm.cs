using System.Drawing;
using System.Windows.Forms;

namespace GamingStore.Frontend
{
    internal sealed class LoginForm : Form
    {
        private readonly TextBox username = Ui.TextBox();
        private readonly TextBox password = Ui.TextBox();
        public string Username { get { return username.Text.Trim(); } }
        public string Password { get { return password.Text; } }

        public LoginForm(string title)
        {
            Text = title;
            StartPosition = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MinimizeBox = false;
            MaximizeBox = false;
            ClientSize = new Size(380, 190);
            TableLayoutPanel layout = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 3, Padding = new Padding(12) };
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 105));
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            layout.Controls.Add(Ui.Label("Username"), 0, 0);
            layout.Controls.Add(username, 1, 0);
            layout.Controls.Add(Ui.Label("Password"), 0, 1);
            password.UseSystemPasswordChar = true;
            layout.Controls.Add(password, 1, 1);
            FlowLayoutPanel buttons = new FlowLayoutPanel { Dock = DockStyle.Fill, FlowDirection = FlowDirection.RightToLeft };
            Button login = Ui.Button("Login", () => { DialogResult = DialogResult.OK; Close(); });
            Button cancel = Ui.Button("Cancel", () => { DialogResult = DialogResult.Cancel; Close(); });
            buttons.Controls.Add(login);
            buttons.Controls.Add(cancel);
            layout.Controls.Add(buttons, 0, 2);
            layout.SetColumnSpan(buttons, 2);
            Controls.Add(layout);
            AcceptButton = login;
            CancelButton = cancel;
        }
    }
}
