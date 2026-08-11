using SuperStorePOS.Models;

namespace SuperStorePOS.Forms
{
    public class AdminDashboardForm : Form
    {
        private readonly User _currentUser;
        private Panel sidePanel = new() { Dock = DockStyle.Left, Width = 220, BackColor = Color.FromArgb(33, 37, 41), AutoScroll = true };
        private Panel topPanel = new() { Dock = DockStyle.Top, Height = 50, BackColor = Color.FromArgb(52, 58, 64) };
        private Label lblWelcome = new() { ForeColor = Color.White, AutoSize = true, Font = new Font("Segoe UI", 11, FontStyle.Bold) };

        public AdminDashboardForm(User user)
        {
            _currentUser = user;
            Text = "Admin Panel - Super Store POS";
            WindowState = FormWindowState.Maximized;
            IsMdiContainer = true;
            StartPosition = FormStartPosition.CenterScreen;

            lblWelcome.Text = $"Welcome, {user.FullName}  (Admin)";
            lblWelcome.Location = new Point(20, 14);
            topPanel.Controls.Add(lblWelcome);

            BuildSidebar();

            Controls.Add(topPanel);
            Controls.Add(sidePanel);
        }

        private void BuildSidebar()
        {
            var buttons = new (string text, EventHandler handler)[]
            {
                ("🛒 Billing / Sales", (s, e) => OpenChild(new BillingForm(_currentUser))),
                ("📦 Products", (s, e) => OpenChild(new ProductForm())),
                ("🏷️ Categories", (s, e) => OpenChild(new CategoryForm())),
                ("🧑‍🤝‍🧑 Customers", (s, e) => OpenChild(new CustomerForm())),
                ("🚚 Dealers", (s, e) => OpenChild(new DealerForm())),
                ("🏦 Bank Accounts", (s, e) => OpenChild(new BankForm())),
                ("💸 Expenses", (s, e) => OpenChild(new ExpenseForm())),
                ("📊 Sales Report", (s, e) => OpenChild(new SalesReportForm())),
                ("📉 Stock Report", (s, e) => OpenChild(new StockReportForm())),
                ("👤 Users / Cashiers", (s, e) => OpenChild(new UserManagementForm())),
            };

            int y = 20;
            foreach (var (text, handler) in buttons)
            {
                var btn = new Button
                {
                    Text = text,
                    Location = new Point(10, y),
                    Width = 200,
                    Height = 45,
                    FlatStyle = FlatStyle.Flat,
                    ForeColor = Color.White,
                    BackColor = Color.FromArgb(52, 58, 64),
                    TextAlign = ContentAlignment.MiddleLeft,
                    Padding = new Padding(10, 0, 0, 0)
                };
                btn.FlatAppearance.BorderSize = 0;
                btn.FlatAppearance.MouseOverBackColor = Color.SteelBlue;
                btn.Click += handler;
                sidePanel.Controls.Add(btn);
                y += 55;
            }

            var btnLogout = new Button
            {
                Text = "🚪 Logout",
                Location = new Point(10, y + 20),
                Width = 200,
                Height = 45,
                FlatStyle = FlatStyle.Flat,
                ForeColor = Color.White,
                BackColor = Color.Firebrick,
                TextAlign = ContentAlignment.MiddleLeft,
                Padding = new Padding(10, 0, 0, 0)
            };
            btnLogout.FlatAppearance.BorderSize = 0;
            btnLogout.Click += (s, e) =>
            {
                var login = new LoginForm();
                login.Show();
                Close();
            };
            sidePanel.Controls.Add(btnLogout);
        }

        private void OpenChild(Form childForm)
        {
            // Close any existing MDI child of the same type before opening a fresh one.
            foreach (var child in MdiChildren)
            {
                if (child.GetType() == childForm.GetType())
                {
                    child.Close();
                }
            }

            childForm.MdiParent = this;
            childForm.WindowState = FormWindowState.Maximized;
            childForm.Show();
        }
    }
}
