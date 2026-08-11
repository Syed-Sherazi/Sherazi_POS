using SuperStorePOS.DataAccess;
using SuperStorePOS.Models;

namespace SuperStorePOS.Forms
{
    public class ExpenseForm : Form
    {
        private DataGridView dgv = new() { Dock = DockStyle.Fill, ReadOnly = true, AllowUserToAddRows = false, SelectionMode = DataGridViewSelectionMode.FullRowSelect, MultiSelect = false };
        private DateTimePicker dtFrom = new() { Format = DateTimePickerFormat.Short };
        private DateTimePicker dtTo = new() { Format = DateTimePickerFormat.Short };
        private ComboBox cmbCategory = new() { DropDownStyle = ComboBoxStyle.DropDown };
        private TextBox txtDescription = new() { PlaceholderText = "Description" };
        private NumericUpDown numAmount = new() { Maximum = 9999999, DecimalPlaces = 2 };
        private Button btnAdd = new() { Text = "Add Expense", BackColor = Color.SeaGreen, ForeColor = Color.White };
        private Button btnDelete = new() { Text = "Delete Selected", BackColor = Color.IndianRed, ForeColor = Color.White };
        private Button btnFilter = new() { Text = "Filter", BackColor = Color.SteelBlue, ForeColor = Color.White };
        private Label lblTotal = new() { AutoSize = true, Font = new Font("Segoe UI", 12, FontStyle.Bold) };
        private List<Expense> _expenses = new();

        public ExpenseForm()
        {
            Text = "Expenses";
            Dock = DockStyle.Fill;
            BuildUi();
            LoadExpenses();
        }

        private void BuildUi()
        {
            dtFrom.Value = DateTime.Today.AddMonths(-1);
            dtTo.Value = DateTime.Today;
            cmbCategory.Items.AddRange(new object[] { "Rent", "Utility Bills", "Salary", "Transport", "Maintenance", "Other" });

            var topPanel = new FlowLayoutPanel { Dock = DockStyle.Top, Height = 60, Padding = new Padding(10) };
            topPanel.Controls.Add(new Label { Text = "From:", AutoSize = true, Margin = new Padding(5, 12, 5, 0) });
            topPanel.Controls.Add(dtFrom);
            topPanel.Controls.Add(new Label { Text = "To:", AutoSize = true, Margin = new Padding(15, 12, 5, 0) });
            topPanel.Controls.Add(dtTo);
            btnFilter.Margin = new Padding(15, 8, 0, 0);
            btnFilter.Click += (s, e) => LoadExpenses();
            topPanel.Controls.Add(btnFilter);

            dgv.Columns.Add("ExpenseId", "ID");
            dgv.Columns.Add("ExpenseDate", "Date");
            dgv.Columns.Add("Category", "Category");
            dgv.Columns.Add("Description", "Description");
            dgv.Columns.Add("Amount", "Amount");
            dgv.Columns["ExpenseId"].Visible = false;

            var entryPanel = new TableLayoutPanel { Dock = DockStyle.Bottom, Height = 90, ColumnCount = 5, Padding = new Padding(10) };
            entryPanel.Controls.Add(new Label { Text = "Category:", AutoSize = true, Anchor = AnchorStyles.Left }, 0, 0);
            entryPanel.Controls.Add(cmbCategory, 0, 1);
            entryPanel.Controls.Add(new Label { Text = "Description:", AutoSize = true, Anchor = AnchorStyles.Left }, 1, 0);
            txtDescription.Width = 200;
            entryPanel.Controls.Add(txtDescription, 1, 1);
            entryPanel.Controls.Add(new Label { Text = "Amount:", AutoSize = true, Anchor = AnchorStyles.Left }, 2, 0);
            entryPanel.Controls.Add(numAmount, 2, 1);
            btnAdd.Click += BtnAdd_Click;
            btnAdd.Width = 120; btnAdd.Height = 32;
            entryPanel.Controls.Add(btnAdd, 3, 1);
            btnDelete.Click += BtnDelete_Click;
            btnDelete.Width = 130; btnDelete.Height = 32;
            entryPanel.Controls.Add(btnDelete, 4, 1);

            var bottomPanel = new Panel { Dock = DockStyle.Bottom, Height = 35, Padding = new Padding(10) };
            bottomPanel.Controls.Add(lblTotal);

            Controls.Add(dgv);
            Controls.Add(bottomPanel);
            Controls.Add(entryPanel);
            Controls.Add(topPanel);
        }

        private void LoadExpenses()
        {
            try
            {
                _expenses = ExpenseDAL.GetByDateRange(dtFrom.Value.Date, dtTo.Value.Date.AddDays(1).AddSeconds(-1));
                dgv.Rows.Clear();
                decimal total = 0;
                foreach (var ex in _expenses)
                {
                    dgv.Rows.Add(ex.ExpenseId, ex.ExpenseDate.ToString("yyyy-MM-dd"), ex.Category, ex.Description, ex.Amount.ToString("N2"));
                    total += ex.Amount;
                }
                lblTotal.Text = $"Total Expenses: {total:N2}";
            }
            catch (Exception ex) { MessageBox.Show("Could not load expenses: " + ex.Message); }
        }

        private void BtnAdd_Click(object? sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(cmbCategory.Text) || numAmount.Value <= 0)
            {
                MessageBox.Show("Category and amount are required.");
                return;
            }

            try
            {
                ExpenseDAL.Insert(new Expense
                {
                    ExpenseDate = DateTime.Now,
                    Category = cmbCategory.Text.Trim(),
                    Description = txtDescription.Text.Trim(),
                    Amount = numAmount.Value
                });

                cmbCategory.Text = "";
                txtDescription.Clear();
                numAmount.Value = 0;
                LoadExpenses();
            }
            catch (Exception ex) { MessageBox.Show("Save error: " + ex.Message); }
        }

        private void BtnDelete_Click(object? sender, EventArgs e)
        {
            if (dgv.SelectedRows.Count == 0) { MessageBox.Show("Please select an expense first."); return; }
            if (MessageBox.Show("Delete this expense?", "Confirm", MessageBoxButtons.YesNo) != DialogResult.Yes) return;

            try
            {
                int id = Convert.ToInt32(dgv.SelectedRows[0].Cells["ExpenseId"].Value);
                ExpenseDAL.Delete(id);
                LoadExpenses();
            }
            catch (Exception ex) { MessageBox.Show("Delete error: " + ex.Message); }
        }
    }
}
