using SuperStorePOS.DataAccess;
using SuperStorePOS.Models;

namespace SuperStorePOS.Forms
{
    public class DealerForm : Form
    {
        private DataGridView dgvDealers = new() { Dock = DockStyle.Fill, ReadOnly = true, AllowUserToAddRows = false, SelectionMode = DataGridViewSelectionMode.FullRowSelect, MultiSelect = false };
        private DataGridView dgvLedger = new() { Dock = DockStyle.Fill, ReadOnly = true, AllowUserToAddRows = false };
        private TextBox txtName = new() { PlaceholderText = "Dealer Name" };
        private TextBox txtAddress = new() { PlaceholderText = "Address" };
        private TextBox txtContact = new() { PlaceholderText = "Contact No" };
        private Button btnAdd = new() { Text = "New" };
        private Button btnSave = new() { Text = "Save" };
        private Button btnDelete = new() { Text = "Delete" };

        private TextBox txtLedgerDesc = new() { PlaceholderText = "Description (e.g. Stock Purchase / Payment)" };
        private NumericUpDown numDebit = new() { Maximum = 9999999, DecimalPlaces = 2 };
        private NumericUpDown numCredit = new() { Maximum = 9999999, DecimalPlaces = 2 };
        private Button btnAddLedger = new() { Text = "Add Ledger Entry", BackColor = Color.SteelBlue, ForeColor = Color.White };
        private Label lblBalance = new() { AutoSize = true, Font = new Font("Segoe UI", 11, FontStyle.Bold) };

        private List<Dealer> _dealers = new();
        private int _editingId = 0;
        private int _selectedDealerId = 0;

        public DealerForm()
        {
            Text = "Dealers";
            Dock = DockStyle.Fill;
            BuildUi();
            LoadDealers();
        }

        private void BuildUi()
        {
            var mainLayout = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2 };
            mainLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 45));
            mainLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 55));

            // Left: dealer list + edit form
            var leftLayout = new TableLayoutPanel { Dock = DockStyle.Fill, RowCount = 2 };
            leftLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 55));
            leftLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 45));

            dgvDealers.Columns.Add("DealerId", "ID");
            dgvDealers.Columns.Add("DealerName", "Name");
            dgvDealers.Columns.Add("Contact", "Contact");
            dgvDealers.Columns.Add("Balance", "Balance (Payable)");
            dgvDealers.Columns["DealerId"].Visible = false;
            dgvDealers.SelectionChanged += DgvDealers_SelectionChanged;

            var formPanel = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, Padding = new Padding(10), RowCount = 6 };
            AddRow(formPanel, "Name:", txtName, 0);
            AddRow(formPanel, "Address:", txtAddress, 1);
            AddRow(formPanel, "Contact:", txtContact, 2);
            var btnPanel = new FlowLayoutPanel { Dock = DockStyle.Fill };
            btnAdd.Click += (s, e) => ClearForm();
            btnSave.Click += BtnSave_Click;
            btnSave.BackColor = Color.SeaGreen; btnSave.ForeColor = Color.White;
            btnDelete.Click += BtnDelete_Click;
            btnDelete.BackColor = Color.IndianRed; btnDelete.ForeColor = Color.White;
            foreach (var b in new[] { btnAdd, btnSave, btnDelete }) { b.Width = 90; b.Height = 32; btnPanel.Controls.Add(b); }
            formPanel.Controls.Add(btnPanel, 0, 4);
            formPanel.SetColumnSpan(btnPanel, 2);

            leftLayout.Controls.Add(dgvDealers, 0, 0);
            leftLayout.Controls.Add(formPanel, 0, 1);

            // Right: ledger for selected dealer
            var rightLayout = new TableLayoutPanel { Dock = DockStyle.Fill, RowCount = 3 };
            rightLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 30));
            rightLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            rightLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 80));

            rightLayout.Controls.Add(lblBalance, 0, 0);

            dgvLedger.Columns.Add("EntryDate", "Date");
            dgvLedger.Columns.Add("Description", "Description");
            dgvLedger.Columns.Add("Debit", "Debit (Purchase)");
            dgvLedger.Columns.Add("Credit", "Credit (Paid)");
            rightLayout.Controls.Add(dgvLedger, 0, 1);

            var ledgerEntryPanel = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 5 };
            ledgerEntryPanel.Controls.Add(new Label { Text = "Desc:", AutoSize = true, Anchor = AnchorStyles.Left }, 0, 0);
            txtLedgerDesc.Width = 180;
            ledgerEntryPanel.Controls.Add(txtLedgerDesc, 1, 0);
            ledgerEntryPanel.Controls.Add(new Label { Text = "Debit:", AutoSize = true, Anchor = AnchorStyles.Left }, 2, 0);
            ledgerEntryPanel.Controls.Add(numDebit, 3, 0);
            ledgerEntryPanel.Controls.Add(new Label { Text = "Credit:", AutoSize = true, Anchor = AnchorStyles.Left }, 4, 0);
            var creditRow = new FlowLayoutPanel { Dock = DockStyle.Fill };
            creditRow.Controls.Add(numCredit);
            btnAddLedger.Click += BtnAddLedger_Click;
            btnAddLedger.Width = 150; btnAddLedger.Height = 30;
            creditRow.Controls.Add(btnAddLedger);
            ledgerEntryPanel.Controls.Add(creditRow, 5, 0);
            rightLayout.Controls.Add(ledgerEntryPanel, 0, 2);

            mainLayout.Controls.Add(leftLayout, 0, 0);
            mainLayout.Controls.Add(rightLayout, 1, 0);
            Controls.Add(mainLayout);
        }

        private void AddRow(TableLayoutPanel panel, string label, Control control, int row)
        {
            panel.Controls.Add(new Label { Text = label, AutoSize = true, Anchor = AnchorStyles.Left }, 0, row);
            control.Dock = DockStyle.Fill;
            panel.Controls.Add(control, 1, row);
        }

        private void LoadDealers()
        {
            try
            {
                _dealers = DealerDAL.GetAll();
                dgvDealers.Rows.Clear();
                foreach (var d in _dealers)
                    dgvDealers.Rows.Add(d.DealerId, d.DealerName, d.Contact, d.Balance.ToString("N2"));
            }
            catch (Exception ex) { MessageBox.Show("Could not load dealers: " + ex.Message); }
        }

        private void DgvDealers_SelectionChanged(object? sender, EventArgs e)
        {
            if (dgvDealers.SelectedRows.Count == 0) return;
            int id = Convert.ToInt32(dgvDealers.SelectedRows[0].Cells["DealerId"].Value);
            var d = _dealers.FirstOrDefault(x => x.DealerId == id);
            if (d == null) return;

            _editingId = d.DealerId;
            _selectedDealerId = d.DealerId;
            txtName.Text = d.DealerName;
            txtAddress.Text = d.Address;
            txtContact.Text = d.Contact;
            LoadLedger(d.DealerId);
            lblBalance.Text = $"Current Balance (Payable): {d.Balance:N2}";
        }

        private void LoadLedger(int dealerId)
        {
            try
            {
                var entries = DealerDAL.GetLedger(dealerId);
                dgvLedger.Rows.Clear();
                foreach (var entry in entries)
                    dgvLedger.Rows.Add(entry.EntryDate.ToString("yyyy-MM-dd"), entry.Description, entry.Debit.ToString("N2"), entry.Credit.ToString("N2"));
            }
            catch (Exception ex) { MessageBox.Show("Could not load ledger: " + ex.Message); }
        }

        private void BtnSave_Click(object? sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtName.Text)) { MessageBox.Show("Dealer name required."); return; }

            var d = new Dealer { DealerId = _editingId, DealerName = txtName.Text.Trim(), Address = txtAddress.Text.Trim(), Contact = txtContact.Text.Trim() };

            try
            {
                if (_editingId == 0) DealerDAL.Insert(d);
                else { d.Balance = _dealers.First(x => x.DealerId == _editingId).Balance; DealerDAL.Update(d); }
                LoadDealers();
                ClearForm();
            }
            catch (Exception ex) { MessageBox.Show("Save error: " + ex.Message); }
        }

        private void BtnDelete_Click(object? sender, EventArgs e)
        {
            if (_editingId == 0) { MessageBox.Show("Please select a dealer first."); return; }
            if (MessageBox.Show("Delete this record?", "Confirm", MessageBoxButtons.YesNo) != DialogResult.Yes) return;
            try
            {
                DealerDAL.Delete(_editingId);
                LoadDealers();
                ClearForm();
            }
            catch (Exception ex) { MessageBox.Show("Delete error: " + ex.Message); }
        }

        private void BtnAddLedger_Click(object? sender, EventArgs e)
        {
            if (_selectedDealerId == 0) { MessageBox.Show("Please select a dealer first."); return; }
            if (numDebit.Value == 0 && numCredit.Value == 0) { MessageBox.Show("Please enter a Debit or Credit amount."); return; }

            try
            {
                DealerDAL.AddLedgerEntry(new DealerLedgerEntry
                {
                    DealerId = _selectedDealerId,
                    EntryDate = DateTime.Now,
                    Description = txtLedgerDesc.Text.Trim(),
                    Debit = numDebit.Value,
                    Credit = numCredit.Value
                });

                txtLedgerDesc.Clear();
                numDebit.Value = 0;
                numCredit.Value = 0;
                LoadDealers();
                LoadLedger(_selectedDealerId);
                var d = DealerDAL.GetAll().FirstOrDefault(x => x.DealerId == _selectedDealerId);
                if (d != null) lblBalance.Text = $"Current Balance (Payable): {d.Balance:N2}";
            }
            catch (Exception ex) { MessageBox.Show("Ledger entry error: " + ex.Message); }
        }

        private void ClearForm()
        {
            _editingId = 0;
            txtName.Clear(); txtAddress.Clear(); txtContact.Clear();
            dgvDealers.ClearSelection();
        }
    }
}
