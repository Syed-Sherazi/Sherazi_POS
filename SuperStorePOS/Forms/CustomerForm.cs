using SuperStorePOS.DataAccess;
using SuperStorePOS.Models;

namespace SuperStorePOS.Forms
{
    public class CustomerForm : Form
    {
        private DataGridView dgv = new() { Dock = DockStyle.Fill, ReadOnly = true, AllowUserToAddRows = false, SelectionMode = DataGridViewSelectionMode.FullRowSelect, MultiSelect = false };
        private TextBox txtSearch = new() { PlaceholderText = "Search customer...", Dock = DockStyle.Top };
        private TextBox txtName = new() { PlaceholderText = "Customer Name" };
        private TextBox txtShop = new() { PlaceholderText = "Shop Name" };
        private TextBox txtAddress = new() { PlaceholderText = "Address" };
        private TextBox txtContact = new() { PlaceholderText = "Contact No" };
        private NumericUpDown numBalance = new() { Minimum = -9999999, Maximum = 9999999, DecimalPlaces = 2 };
        private Button btnAdd = new() { Text = "New" };
        private Button btnSave = new() { Text = "Save" };
        private Button btnDelete = new() { Text = "Delete" };
        private List<Customer> _customers = new();
        private int _editingId = 0;

        public CustomerForm()
        {
            Text = "Customers";
            Dock = DockStyle.Fill;
            BuildUi();
            LoadCustomers();
        }

        private void BuildUi()
        {
            var layout = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2 };
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 60));
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 40));

            var leftPanel = new Panel { Dock = DockStyle.Fill };
            txtSearch.TextChanged += (s, e) => LoadCustomers(txtSearch.Text);
            dgv.Columns.Add("CustomerId", "ID");
            dgv.Columns.Add("CustomerName", "Name");
            dgv.Columns.Add("ShopName", "Shop");
            dgv.Columns.Add("Contact", "Contact");
            dgv.Columns.Add("Balance", "Balance (Receivable)");
            dgv.Columns["CustomerId"].Visible = false;
            dgv.SelectionChanged += Dgv_SelectionChanged;
            leftPanel.Controls.Add(dgv);
            leftPanel.Controls.Add(txtSearch);

            var formPanel = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, Padding = new Padding(15), RowCount = 8 };
            AddRow(formPanel, "Name:", txtName, 0);
            AddRow(formPanel, "Shop Name:", txtShop, 1);
            AddRow(formPanel, "Address:", txtAddress, 2);
            AddRow(formPanel, "Contact:", txtContact, 3);
            AddRow(formPanel, "Balance:", numBalance, 4);

            var btnPanel = new FlowLayoutPanel { Dock = DockStyle.Fill, FlowDirection = FlowDirection.LeftToRight };
            btnAdd.Click += (s, e) => ClearForm();
            btnSave.Click += BtnSave_Click;
            btnSave.BackColor = Color.SeaGreen; btnSave.ForeColor = Color.White;
            btnDelete.Click += BtnDelete_Click;
            btnDelete.BackColor = Color.IndianRed; btnDelete.ForeColor = Color.White;
            foreach (var b in new[] { btnAdd, btnSave, btnDelete }) { b.Width = 100; b.Height = 35; btnPanel.Controls.Add(b); }
            formPanel.Controls.Add(btnPanel, 0, 6);
            formPanel.SetColumnSpan(btnPanel, 2);

            layout.Controls.Add(leftPanel, 0, 0);
            layout.Controls.Add(formPanel, 1, 0);
            Controls.Add(layout);
        }

        private void AddRow(TableLayoutPanel panel, string label, Control control, int row)
        {
            panel.Controls.Add(new Label { Text = label, AutoSize = true, Anchor = AnchorStyles.Left }, 0, row);
            control.Dock = DockStyle.Fill;
            panel.Controls.Add(control, 1, row);
        }

        private void LoadCustomers(string? search = null)
        {
            try
            {
                _customers = CustomerDAL.GetAll(search);
                dgv.Rows.Clear();
                foreach (var c in _customers)
                    dgv.Rows.Add(c.CustomerId, c.CustomerName, c.ShopName, c.Contact, c.Balance.ToString("N2"));
            }
            catch (Exception ex) { MessageBox.Show("Could not load customers: " + ex.Message); }
        }

        private void Dgv_SelectionChanged(object? sender, EventArgs e)
        {
            if (dgv.SelectedRows.Count == 0) return;
            int id = Convert.ToInt32(dgv.SelectedRows[0].Cells["CustomerId"].Value);
            var c = _customers.FirstOrDefault(x => x.CustomerId == id);
            if (c == null) return;

            _editingId = c.CustomerId;
            txtName.Text = c.CustomerName;
            txtShop.Text = c.ShopName;
            txtAddress.Text = c.Address;
            txtContact.Text = c.Contact;
            numBalance.Value = c.Balance;
        }

        private void BtnSave_Click(object? sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtName.Text)) { MessageBox.Show("Customer name required."); return; }

            var c = new Customer
            {
                CustomerId = _editingId,
                CustomerName = txtName.Text.Trim(),
                ShopName = txtShop.Text.Trim(),
                Address = txtAddress.Text.Trim(),
                Contact = txtContact.Text.Trim(),
                Balance = numBalance.Value
            };

            try
            {
                if (_editingId == 0) CustomerDAL.Insert(c);
                else CustomerDAL.Update(c);
                LoadCustomers();
                ClearForm();
            }
            catch (Exception ex) { MessageBox.Show("Save error: " + ex.Message); }
        }

        private void BtnDelete_Click(object? sender, EventArgs e)
        {
            if (_editingId == 0) { MessageBox.Show("Please select a customer first."); return; }
            if (MessageBox.Show("Delete this record?", "Confirm", MessageBoxButtons.YesNo) != DialogResult.Yes) return;
            try
            {
                CustomerDAL.Delete(_editingId);
                LoadCustomers();
                ClearForm();
            }
            catch (Exception ex) { MessageBox.Show("Delete error: " + ex.Message); }
        }

        private void ClearForm()
        {
            _editingId = 0;
            txtName.Clear(); txtShop.Clear(); txtAddress.Clear(); txtContact.Clear();
            numBalance.Value = 0;
            dgv.ClearSelection();
        }
    }
}
