using SuperStorePOS.Models;

namespace SuperStorePOS.Forms
{
    public class CashierDashboardForm : Form
    {
        private readonly User _currentUser;
        private Panel topPanel = new() { Dock = DockStyle.Top, Height = 50, BackColor = Color.FromArgb(52, 58, 64) };
        private Label lblWelcome = new() { ForeColor = Color.White, AutoSize = true, Font = new Font("Segoe UI", 11, FontStyle.Bold) };
        private Button btnLogout = new() { Text = "Logout", BackColor = Color.Firebrick, ForeColor = Color.White, FlatStyle = FlatStyle.Flat };

        public CashierDashboardForm(User user)
        {
            _currentUser = user;
            Text = "Cashier Panel - Super Store POS";
            WindowState = FormWindowState.Maximized;
            StartPosition = FormStartPosition.CenterScreen;

            lblWelcome.Text = $"Welcome, {user.FullName}  (Cashier)";
            lblWelcome.Location = new Point(20, 14);

            btnLogout.Location = new Point(0, 8);
            btnLogout.Width = 100;
            btnLogout.Height = 34;
            btnLogout.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnLogout.FlatAppearance.BorderSize = 0;
            btnLogout.Click += (s, e) =>
            {
                var login = new LoginForm();
                login.Show();
                Close();
            };

            topPanel.Controls.Add(lblWelcome);
            topPanel.Controls.Add(btnLogout);
            Load += (s, e) => btnLogout.Location = new Point(topPanel.Width - 120, 8);
            topPanel.Resize += (s, e) => btnLogout.Location = new Point(topPanel.Width - 120, 8);

            var billing = new BillingForm(_currentUser) { TopLevel = false, Dock = DockStyle.Fill, FormBorderStyle = FormBorderStyle.None };
            Controls.Add(billing);
            Controls.Add(topPanel);
            billing.Show();
        }
    }
}
