using System.Drawing;
using System.Windows.Forms;

namespace GamingStore.Frontend
{
    internal static class Ui
    {
        public static readonly Color Ink = Color.FromArgb(38, 48, 63);
        public static readonly Color Accent = Color.FromArgb(42, 104, 167);
        public static readonly Color Canvas = Color.FromArgb(244, 247, 250);

        public static Button Button(string text, System.Action action)
        {
            Button button = new Button();
            button.Text = text;
            button.AutoSize = true;
            button.MinimumSize = new Size(105, 34);
            button.Margin = new Padding(5);
            button.FlatStyle = FlatStyle.Flat;
            button.BackColor = Accent;
            button.ForeColor = Color.White;
            button.FlatAppearance.BorderSize = 0;
            button.Click += (s, e) => action();
            return button;
        }

        public static TextBox TextBox(string placeholder = "")
        {
            TextBox box = new TextBox();
            box.Width = 170;
            box.Margin = new Padding(5);
            box.Tag = placeholder;
            box.AccessibleName = placeholder;
            return box;
        }

        public static Label Label(string text)
        {
            return new Label { Text = text, AutoSize = true, Margin = new Padding(8, 12, 3, 3), ForeColor = Ink };
        }

        public static DataGridView Grid()
        {
            DataGridView grid = new DataGridView();
            grid.Dock = DockStyle.Fill;
            grid.ReadOnly = true;
            grid.AllowUserToAddRows = false;
            grid.AllowUserToDeleteRows = false;
            grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            grid.MultiSelect = false;
            grid.BackgroundColor = Color.White;
            grid.BorderStyle = BorderStyle.FixedSingle;
            grid.RowHeadersVisible = false;
            return grid;
        }

        public static FlowLayoutPanel Actions()
        {
            return new FlowLayoutPanel { Dock = DockStyle.Top, AutoSize = true, WrapContents = true, Padding = new Padding(6), BackColor = Canvas };
        }

        public static TabPage Page(string title)
        {
            return new TabPage(title) { BackColor = Canvas, Padding = new Padding(10) };
        }

        public static void SetScrollableContent(TabPage page, Control content, Size contentSize)
        {
            Panel viewport = new Panel { Dock = DockStyle.Fill, AutoScroll = true, BackColor = Canvas };
            content.Dock = DockStyle.None;
            content.Location = Point.Empty;
            content.Size = contentSize;
            content.MinimumSize = contentSize;
            viewport.Controls.Add(content);
            page.Controls.Add(viewport);
        }

        public static void Notice(string message, string title = "Gaming Store")
        {
            MessageBox.Show(message, title, MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        public static bool Confirm(string message)
        {
            return MessageBox.Show(message, "Please confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes;
        }
    }
}
