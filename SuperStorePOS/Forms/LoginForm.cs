using SuperStorePOS.DataAccess;

namespace SuperStorePOS.Forms
{
    public class LoginForm : Form
    {
        private TextBox txtUsername = new() { PlaceholderText = "Username" };
        private TextBox txtPassword = new() { PlaceholderText = "Password", UseSystemPasswordChar = true };
        private Button btnLogin = new() { Text = "Login" };
        private Label lblStatus = new() { ForeColor = Color.Red, AutoSize = true };
        private Label lblTitle = new() { Text = "Super Store POS", Font = new Font("Segoe UI", 20, FontStyle.Bold), AutoSize = true };

        public LoginForm()
        {
            Text = "Login - Super Store POS";
            Width = 420;
            Height = 340;
            StartPosition = FormStartPosition.CenterScreen;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;

            lblTitle.Location = new Point(60, 30);

            var lblUser = new Label { Text = "Username:", Location = new Point(50, 100), AutoSize = true };
            txtUsername.Location = new Point(150, 97);
            txtUsername.Width = 200;

            var lblPass = new Label { Text = "Password:", Location = new Point(50, 140), AutoSize = true };
            txtPassword.Location = new Point(150, 137);
            txtPassword.Width = 200;

            btnLogin.Location = new Point(150, 180);
            btnLogin.Width = 120;
            btnLogin.Height = 35;
            btnLogin.BackColor = Color.SteelBlue;
            btnLogin.ForeColor = Color.White;
            btnLogin.Click += BtnLogin_Click;

            lblStatus.Location = new Point(50, 230);
            lblStatus.MaximumSize = new Size(320, 0);

            AcceptButton = btnLogin;

            Controls.AddRange(new Control[] { lblTitle, lblUser, txtUsername, lblPass, txtPassword, btnLogin, lblStatus });
        }

        private void BtnLogin_Click(object? sender, EventArgs e)
        {
            lblStatus.Text = "";

            if (string.IsNullOrWhiteSpace(txtUsername.Text) || string.IsNullOrWhiteSpace(txtPassword.Text))
            {
                lblStatus.Text = "Please enter both username and password.";
                return;
            }

            if (!DBHelper.TestConnection(out string connError))
            {
                lblStatus.Text = "Could not connect to the database. Please check your connection " +
                                  "string in App.config and make sure SQL Server is running.\n" + connError;
                return;
            }

            Form? dashboard = null;

            try
            {
                var user = UserDAL.ValidateLogin(txtUsername.Text.Trim(), txtPassword.Text);
                if (user == null)
                {
                    lblStatus.Text = "Invalid username or password.";
                    return;
                }

                // Build the dashboard fully BEFORE hiding this form, so if something
                // goes wrong here, the login screen stays visible with a clear error
                // instead of silently disappearing.
                dashboard = user.Role == "Admin"
                    ? new AdminDashboardForm(user)
                    : new CashierDashboardForm(user);
            }
            catch (Exception ex)
            {
                lblStatus.Text = "An error occurred while logging in:\n" + ex.Message;
                return;
            }

            dashboard.FormClosed += (s, args) => Close();
            Hide();
            dashboard.Show();
        }
    }
}
