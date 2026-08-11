using SuperStorePOS.DataAccess;
using SuperStorePOS.Models;

namespace SuperStorePOS.Forms
{
    public class UserManagementForm : Form
    {
        private DataGridView dgv = new() { Dock = DockStyle.Fill, ReadOnly = true, AllowUserToAddRows = false, SelectionMode = DataGridViewSelectionMode.FullRowSelect, MultiSelect = false };
        private TextBox txtFullName = new() { PlaceholderText = "Full Name" };
        private TextBox txtUsername = new() { PlaceholderText = "Username" };
        private TextBox txtPassword = new() { PlaceholderText = "Password (required for new user)" };
        private ComboBox cmbRole = new() { DropDownStyle = ComboBoxStyle.DropDownList };
        private CheckBox chkActive = new() { Text = "Active", Checked = true };
        private Button btnAdd = new() { Text = "New" };
        private Button btnSave = new() { Text = "Save" };
        private Button btnResetPwd = new() { Text = "Reset Password" };
        private Button btnDelete = new() { Text = "Delete" };
        private List<User> _users = new();
        private int _editingId = 0;

        public UserManagementForm()
        {
            Text = "Users";
            Dock = DockStyle.Fill;
            BuildUi();
            LoadUsers();
        }

        private void BuildUi()
        {
            var layout = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2 };
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 60));
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 40));

            dgv.Columns.Add("UserId", "ID");
            dgv.Columns.Add("FullName", "Full Name");
            dgv.Columns.Add("Username", "Username");
            dgv.Columns.Add("Role", "Role");
            dgv.Columns.Add("IsActive", "Active");
            dgv.Columns["UserId"].Visible = false;
            dgv.SelectionChanged += Dgv_SelectionChanged;

            cmbRole.Items.AddRange(new object[] { "Admin", "Cashier" });
            cmbRole.SelectedIndex = 1;

            var formPanel = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, Padding = new Padding(15), RowCount = 8 };
            AddRow(formPanel, "Full Name:", txtFullName, 0);
            AddRow(formPanel, "Username:", txtUsername, 1);
            AddRow(formPanel, "Password:", txtPassword, 2);
            AddRow(formPanel, "Role:", cmbRole, 3);
            formPanel.Controls.Add(chkActive, 1, 4);

            var btnPanel = new FlowLayoutPanel { Dock = DockStyle.Fill, FlowDirection = FlowDirection.LeftToRight };
            btnAdd.Click += (s, e) => ClearForm();
            btnSave.Click += BtnSave_Click;
            btnSave.BackColor = Color.SeaGreen; btnSave.ForeColor = Color.White;
            btnResetPwd.Click += BtnResetPwd_Click;
            btnDelete.Click += BtnDelete_Click;
            btnDelete.BackColor = Color.IndianRed; btnDelete.ForeColor = Color.White;
            foreach (var b in new[] { btnAdd, btnSave, btnResetPwd, btnDelete }) { b.Width = 120; b.Height = 35; btnPanel.Controls.Add(b); }
            formPanel.Controls.Add(btnPanel, 0, 6);
            formPanel.SetColumnSpan(btnPanel, 2);

            layout.Controls.Add(dgv, 0, 0);
            layout.Controls.Add(formPanel, 1, 0);
            Controls.Add(layout);
        }

        private void AddRow(TableLayoutPanel panel, string label, Control control, int row)
        {
            panel.Controls.Add(new Label { Text = label, AutoSize = true, Anchor = AnchorStyles.Left }, 0, row);
            control.Dock = DockStyle.Fill;
            panel.Controls.Add(control, 1, row);
        }

        private void LoadUsers()
        {
            try
            {
                _users = UserDAL.GetAll();
                dgv.Rows.Clear();
                foreach (var u in _users)
                    dgv.Rows.Add(u.UserId, u.FullName, u.Username, u.Role, u.IsActive ? "Yes" : "No");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Could not load users: " + ex.Message);
            }
        }

        private void Dgv_SelectionChanged(object? sender, EventArgs e)
        {
            if (dgv.SelectedRows.Count == 0) return;
            int id = Convert.ToInt32(dgv.SelectedRows[0].Cells["UserId"].Value);
            var u = _users.FirstOrDefault(x => x.UserId == id);
            if (u == null) return;

            _editingId = u.UserId;
            txtFullName.Text = u.FullName;
            txtUsername.Text = u.Username;
            txtPassword.Text = "";
            cmbRole.SelectedItem = u.Role;
            chkActive.Checked = u.IsActive;
        }

        /// <summary>
        /// Returns the number of Active Admin accounts, excluding the given user ID
        /// (used to check "is this the last remaining admin" before a demote/deactivate/delete).
        /// </summary>
        private int CountOtherActiveAdmins(int excludingUserId)
        {
            return _users.Count(u => u.Role == "Admin" && u.IsActive && u.UserId != excludingUserId);
        }

        private void BtnSave_Click(object? sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtFullName.Text) || string.IsNullOrWhiteSpace(txtUsername.Text))
            {
                MessageBox.Show("Full name and username are required.");
                return;
            }
            if (_editingId == 0 && string.IsNullOrWhiteSpace(txtPassword.Text))
            {
                MessageBox.Show("Password is required for a new user.");
                return;
            }

            string newUsername = txtUsername.Text.Trim();
            string newRole = cmbRole.SelectedItem?.ToString() ?? "Cashier";

            // Friendly duplicate-username check (new user, or renaming an existing one).
            bool usernameChanged = _editingId == 0 ||
                !string.Equals(_users.FirstOrDefault(u => u.UserId == _editingId)?.Username, newUsername, StringComparison.OrdinalIgnoreCase);
            if (usernameChanged && UserDAL.UsernameExists(newUsername))
            {
                MessageBox.Show("This username is already taken. Please choose another.", "Duplicate Username", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Safeguard: block changes that would leave the system with zero active Admins.
            if (_editingId != 0)
            {
                var existing = _users.FirstOrDefault(x => x.UserId == _editingId);
                bool wasActiveAdmin = existing != null && existing.Role == "Admin" && existing.IsActive;
                bool willStillBeActiveAdmin = newRole == "Admin" && chkActive.Checked;

                if (wasActiveAdmin && !willStillBeActiveAdmin && CountOtherActiveAdmins(_editingId) == 0)
                {
                    MessageBox.Show(
                        "This is the only active Admin account. You cannot change its role or deactivate it, " +
                        "because that would lock everyone out of the Admin panel.",
                        "Action Blocked", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
            }

            var u = new User
            {
                UserId = _editingId,
                FullName = txtFullName.Text.Trim(),
                Username = newUsername,
                Password = txtPassword.Text,
                Role = newRole,
                IsActive = chkActive.Checked
            };

            try
            {
                if (_editingId == 0) UserDAL.Insert(u);
                else UserDAL.Update(u);

                LoadUsers();
                ClearForm();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Save error: " + ex.Message);
            }
        }

        private void BtnResetPwd_Click(object? sender, EventArgs e)
        {
            if (_editingId == 0) { MessageBox.Show("Please select a user first."); return; }
            if (string.IsNullOrWhiteSpace(txtPassword.Text)) { MessageBox.Show("Please enter a new password."); return; }

            try
            {
                UserDAL.ResetPassword(_editingId, txtPassword.Text);
                MessageBox.Show("Password has been reset.");
                txtPassword.Clear();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private void BtnDelete_Click(object? sender, EventArgs e)
        {
            if (_editingId == 0) { MessageBox.Show("Please select a user first."); return; }

            var existing = _users.FirstOrDefault(x => x.UserId == _editingId);
            bool isActiveAdmin = existing != null && existing.Role == "Admin" && existing.IsActive;

            if (isActiveAdmin && CountOtherActiveAdmins(_editingId) == 0)
            {
                MessageBox.Show(
                    "This is the only active Admin account. It cannot be deleted, " +
                    "because that would lock everyone out of the Admin panel.",
                    "Action Blocked", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (MessageBox.Show("Delete this user?", "Confirm", MessageBoxButtons.YesNo) != DialogResult.Yes) return;

            try
            {
                UserDAL.Delete(_editingId);
                LoadUsers();
                ClearForm();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Delete error: " + ex.Message);
            }
        }

        private void ClearForm()
        {
            _editingId = 0;
            txtFullName.Clear();
            txtUsername.Clear();
            txtPassword.Clear();
            cmbRole.SelectedIndex = 1;
            chkActive.Checked = true;
            dgv.ClearSelection();
        }
    }
}
