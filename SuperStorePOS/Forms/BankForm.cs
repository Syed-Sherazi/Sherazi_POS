using SuperStorePOS.DataAccess;
using SuperStorePOS.Models;

namespace SuperStorePOS.Forms
{
    public class BankForm : Form
    {
        private DataGridView dgvAccounts = new() { Dock = DockStyle.Fill, ReadOnly = true, AllowUserToAddRows = false, SelectionMode = DataGridViewSelectionMode.FullRowSelect, MultiSelect = false };
        private DataGridView dgvTransactions = new() { Dock = DockStyle.Fill, ReadOnly = true, AllowUserToAddRows = false };

        private TextBox txtBankName = new() { PlaceholderText = "Bank Name" };
        private TextBox txtAccountNo = new() { PlaceholderText = "Account No" };
        private ComboBox cmbAccountType = new() { DropDownStyle = ComboBoxStyle.DropDownList };
        private NumericUpDown numOpeningBalance = new() { Maximum = 99999999, DecimalPlaces = 2 };
        private Button btnAddAccount = new() { Text = "Add Account", BackColor = Color.SeaGreen, ForeColor = Color.White };
        private Button btnDeleteAccount = new() { Text = "Delete Account", BackColor = Color.IndianRed, ForeColor = Color.White };

        private ComboBox cmbTxnType = new() { DropDownStyle = ComboBoxStyle.DropDownList };
        private NumericUpDown numAmount = new() { Maximum = 99999999, DecimalPlaces = 2 };
        private TextBox txtTxnDesc = new() { PlaceholderText = "Description" };
        private Button btnAddTxn = new() { Text = "Add Transaction", BackColor = Color.SteelBlue, ForeColor = Color.White };
        private Label lblBalance = new() { AutoSize = true, Font = new Font("Segoe UI", 11, FontStyle.Bold) };

        private List<BankAccount> _accounts = new();
        private int _selectedAccountId = 0;

        public BankForm()
        {
            Text = "Bank Accounts";
            Dock = DockStyle.Fill;
            BuildUi();
            LoadAccounts();
        }

        private void BuildUi()
        {
            var mainLayout = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2 };
            mainLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 45));
            mainLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 55));

            var leftLayout = new TableLayoutPanel { Dock = DockStyle.Fill, RowCount = 2 };
            leftLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 55));
            leftLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 45));

            dgvAccounts.Columns.Add("AccountId", "ID");
            dgvAccounts.Columns.Add("BankName", "Bank");
            dgvAccounts.Columns.Add("AccountNo", "Account No");
            dgvAccounts.Columns.Add("AccountType", "Type");
            dgvAccounts.Columns.Add("Balance", "Balance");
            dgvAccounts.Columns["AccountId"].Visible = false;
            dgvAccounts.SelectionChanged += DgvAccounts_SelectionChanged;

            cmbAccountType.Items.AddRange(new object[] { "Current", "Savings" });
            cmbAccountType.SelectedIndex = 0;

            var formPanel = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, Padding = new Padding(10), RowCount = 6 };
            AddRow(formPanel, "Bank Name:", txtBankName, 0);
            AddRow(formPanel, "Account No:", txtAccountNo, 1);
            AddRow(formPanel, "Type:", cmbAccountType, 2);
            AddRow(formPanel, "Opening Balance:", numOpeningBalance, 3);
            var btnPanel = new FlowLayoutPanel { Dock = DockStyle.Fill };
            btnAddAccount.Click += BtnAddAccount_Click;
            btnDeleteAccount.Click += BtnDeleteAccount_Click;
            btnAddAccount.Width = 120; btnAddAccount.Height = 32;
            btnDeleteAccount.Width = 120; btnDeleteAccount.Height = 32;
            btnPanel.Controls.Add(btnAddAccount);
            btnPanel.Controls.Add(btnDeleteAccount);
            formPanel.Controls.Add(btnPanel, 0, 4);
            formPanel.SetColumnSpan(btnPanel, 2);

            leftLayout.Controls.Add(dgvAccounts, 0, 0);
            leftLayout.Controls.Add(formPanel, 0, 1);

            var rightLayout = new TableLayoutPanel { Dock = DockStyle.Fill, RowCount = 3 };
            rightLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 30));
            rightLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            rightLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 80));

            rightLayout.Controls.Add(lblBalance, 0, 0);

            dgvTransactions.Columns.Add("TransactionDate", "Date");
            dgvTransactions.Columns.Add("TransactionType", "Type");
            dgvTransactions.Columns.Add("Amount", "Amount");
            dgvTransactions.Columns.Add("Description", "Description");
            rightLayout.Controls.Add(dgvTransactions, 0, 1);

            var txnPanel = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 4 };
            cmbTxnType.Items.AddRange(new object[] { "Deposit", "Withdraw" });
            cmbTxnType.SelectedIndex = 0;
            txnPanel.Controls.Add(cmbTxnType, 0, 0);
            txnPanel.Controls.Add(numAmount, 1, 0);
            txtTxnDesc.Width = 150;
            txnPanel.Controls.Add(txtTxnDesc, 2, 0);
            btnAddTxn.Click += BtnAddTxn_Click;
            btnAddTxn.Width = 130; btnAddTxn.Height = 30;
            txnPanel.Controls.Add(btnAddTxn, 3, 0);
            rightLayout.Controls.Add(txnPanel, 0, 2);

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

        private void LoadAccounts()
        {
            try
            {
                _accounts = BankDAL.GetAllAccounts();
                dgvAccounts.Rows.Clear();
                foreach (var a in _accounts)
                    dgvAccounts.Rows.Add(a.AccountId, a.BankName, a.AccountNo, a.AccountType, a.Balance.ToString("N2"));
            }
            catch (Exception ex) { MessageBox.Show("Could not load accounts: " + ex.Message); }
        }

        private void DgvAccounts_SelectionChanged(object? sender, EventArgs e)
        {
            if (dgvAccounts.SelectedRows.Count == 0) return;
            int id = Convert.ToInt32(dgvAccounts.SelectedRows[0].Cells["AccountId"].Value);
            var a = _accounts.FirstOrDefault(x => x.AccountId == id);
            if (a == null) return;

            _selectedAccountId = a.AccountId;
            lblBalance.Text = $"Current Balance: {a.Balance:N2}";
            LoadTransactions(a.AccountId);
        }

        private void LoadTransactions(int accountId)
        {
            try
            {
                var txns = BankDAL.GetTransactions(accountId);
                dgvTransactions.Rows.Clear();
                foreach (var t in txns)
                    dgvTransactions.Rows.Add(t.TransactionDate.ToString("yyyy-MM-dd"), t.TransactionType, t.Amount.ToString("N2"), t.Description);
            }
            catch (Exception ex) { MessageBox.Show("Could not load transactions: " + ex.Message); }
        }

        private void BtnAddAccount_Click(object? sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtBankName.Text)) { MessageBox.Show("Bank name required."); return; }
            try
            {
                BankDAL.InsertAccount(new BankAccount
                {
                    BankName = txtBankName.Text.Trim(),
                    AccountNo = txtAccountNo.Text.Trim(),
                    AccountType = cmbAccountType.SelectedItem?.ToString() ?? "Current",
                    Balance = numOpeningBalance.Value
                });
                txtBankName.Clear(); txtAccountNo.Clear(); numOpeningBalance.Value = 0;
                LoadAccounts();
            }
            catch (Exception ex) { MessageBox.Show("Save error: " + ex.Message); }
        }

        private void BtnDeleteAccount_Click(object? sender, EventArgs e)
        {
            if (_selectedAccountId == 0) { MessageBox.Show("Please select an account first."); return; }
            if (MessageBox.Show("Delete this account?", "Confirm", MessageBoxButtons.YesNo) != DialogResult.Yes) return;
            try
            {
                BankDAL.DeleteAccount(_selectedAccountId);
                _selectedAccountId = 0;
                LoadAccounts();
                dgvTransactions.Rows.Clear();
                lblBalance.Text = "";
            }
            catch (Exception ex) { MessageBox.Show("Delete error: " + ex.Message); }
        }

        private void BtnAddTxn_Click(object? sender, EventArgs e)
        {
            if (_selectedAccountId == 0) { MessageBox.Show("Please select an account first."); return; }
            if (numAmount.Value <= 0) { MessageBox.Show("Please enter an amount."); return; }

            try
            {
                BankDAL.AddTransaction(new BankTransaction
                {
                    AccountId = _selectedAccountId,
                    TransactionDate = DateTime.Now,
                    TransactionType = cmbTxnType.SelectedItem?.ToString() ?? "Deposit",
                    Amount = numAmount.Value,
                    Description = txtTxnDesc.Text.Trim()
                });

                numAmount.Value = 0;
                txtTxnDesc.Clear();
                LoadAccounts();
                LoadTransactions(_selectedAccountId);
                var a = _accounts.FirstOrDefault(x => x.AccountId == _selectedAccountId);
                if (a != null) lblBalance.Text = $"Current Balance: {a.Balance:N2}";
            }
            catch (Exception ex) { MessageBox.Show("Transaction error: " + ex.Message); }
        }
    }
}
