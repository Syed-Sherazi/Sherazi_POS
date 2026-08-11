using SuperStorePOS.DataAccess;
using SuperStorePOS.Helpers;
using SuperStorePOS.Models;

namespace SuperStorePOS.Forms
{
    public class BillingForm : Form
    {
        private readonly User _currentUser;
        private readonly List<SaleItem> _cart = new();

        private TextBox txtBarcode = new() { PlaceholderText = "Scan barcode or search product... (press Enter)" };
        private DataGridView dgvCart = new() { Dock = DockStyle.Fill, ReadOnly = false, AllowUserToAddRows = false, AutoGenerateColumns = false };
        private Label lblSubTotal = new() { AutoSize = true, Font = new Font("Segoe UI", 12) };
        private Label lblGrandTotal = new() { AutoSize = true, Font = new Font("Segoe UI", 18, FontStyle.Bold), ForeColor = Color.DarkGreen };
        private NumericUpDown numDiscount = new() { Minimum = 0, Maximum = 999999, DecimalPlaces = 2 };
        private NumericUpDown numPaid = new() { Minimum = 0, Maximum = 9999999, DecimalPlaces = 2 };
        private ComboBox cmbPayment = new() { DropDownStyle = ComboBoxStyle.DropDownList };
        private ComboBox cmbCustomer = new() { DropDownStyle = ComboBoxStyle.DropDownList };
        private Label lblChange = new() { AutoSize = true, Font = new Font("Segoe UI", 11, FontStyle.Bold) };
        private Button btnCheckout = new() { Text = "Checkout (F12)", BackColor = Color.SeaGreen, ForeColor = Color.White, Height = 45 };
        private Button btnClear = new() { Text = "Clear Cart", BackColor = Color.IndianRed, ForeColor = Color.White, Height = 45 };

        public BillingForm(User currentUser)
        {
            _currentUser = currentUser;
            Text = "Billing";
            Dock = DockStyle.Fill;
            BuildUi();
        }

        private void BuildUi()
        {
            var mainLayout = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 3 };
            mainLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 50));
            mainLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            mainLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 220));

            txtBarcode.Dock = DockStyle.Fill;
            txtBarcode.Font = new Font("Segoe UI", 12);
            txtBarcode.KeyDown += TxtBarcode_KeyDown;
            var barcodePanel = new Panel { Dock = DockStyle.Fill, Padding = new Padding(10) };
            barcodePanel.Controls.Add(txtBarcode);

            SetupGrid();

            var bottomPanel = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, Padding = new Padding(10) };
            bottomPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 60));
            bottomPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 40));

            var totalsPanel = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 5 };
            totalsPanel.Controls.Add(new Label { Text = "Sub Total:", AutoSize = true, Font = new Font("Segoe UI", 11) }, 0, 0);
            totalsPanel.Controls.Add(lblSubTotal, 1, 0);
            totalsPanel.Controls.Add(new Label { Text = "Discount:", AutoSize = true, Font = new Font("Segoe UI", 11) }, 0, 1);
            numDiscount.ValueChanged += (s, e) => RecalculateTotals();
            totalsPanel.Controls.Add(numDiscount, 1, 1);
            totalsPanel.Controls.Add(new Label { Text = "Grand Total:", AutoSize = true, Font = new Font("Segoe UI", 12) }, 0, 2);
            totalsPanel.Controls.Add(lblGrandTotal, 1, 2);
            totalsPanel.Controls.Add(new Label { Text = "Amount Paid:", AutoSize = true, Font = new Font("Segoe UI", 11) }, 0, 3);
            numPaid.ValueChanged += (s, e) => RecalculateTotals();
            totalsPanel.Controls.Add(numPaid, 1, 3);
            totalsPanel.Controls.Add(new Label { Text = "Change:", AutoSize = true, Font = new Font("Segoe UI", 11) }, 0, 4);
            totalsPanel.Controls.Add(lblChange, 1, 4);

            cmbPayment.Items.AddRange(new object[] { "Cash", "Card", "Mobile Wallet" });
            cmbPayment.SelectedIndex = 0;

            var actionsPanel = new TableLayoutPanel { Dock = DockStyle.Fill, RowCount = 4 };
            actionsPanel.Controls.Add(new Label { Text = "Customer:", AutoSize = true }, 0, 0);
            LoadCustomers();
            actionsPanel.Controls.Add(cmbCustomer, 0, 1);
            actionsPanel.Controls.Add(new Label { Text = "Payment Method:", AutoSize = true }, 0, 2);
            actionsPanel.Controls.Add(cmbPayment, 0, 3);
            btnCheckout.Dock = DockStyle.Fill;
            btnCheckout.Click += BtnCheckout_Click;
            btnClear.Dock = DockStyle.Fill;
            btnClear.Click += (s, e) => ClearCart();
            var btnRow = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2 };
            btnRow.Controls.Add(btnCheckout, 0, 0);
            btnRow.Controls.Add(btnClear, 1, 0);
            actionsPanel.RowCount = 5;
            actionsPanel.Controls.Add(btnRow, 0, 4);

            bottomPanel.Controls.Add(totalsPanel, 0, 0);
            bottomPanel.Controls.Add(actionsPanel, 1, 0);

            mainLayout.Controls.Add(barcodePanel, 0, 0);
            mainLayout.Controls.Add(dgvCart, 0, 1);
            mainLayout.Controls.Add(bottomPanel, 0, 2);

            Controls.Add(mainLayout);
            KeyPreview = true;
            KeyDown += (s, e) => { if (e.KeyCode == Keys.F12) BtnCheckout_Click(s, e); };

            RecalculateTotals();
        }

        private void LoadCustomers()
        {
            cmbCustomer.Items.Clear();
            cmbCustomer.Items.Add(new CustomerComboItem(null, "Walk-in Customer"));

            try
            {
                var customers = CustomerDAL.GetAll();
                foreach (var c in customers)
                    cmbCustomer.Items.Add(new CustomerComboItem(c.CustomerId, c.CustomerName));
            }
            catch
            {
                // Customer module optional - billing still works without it.
            }

            cmbCustomer.SelectedIndex = 0;
        }

        private class CustomerComboItem
        {
            public int? CustomerId { get; }
            public string CustomerName { get; }
            public CustomerComboItem(int? customerId, string customerName)
            {
                CustomerId = customerId;
                CustomerName = customerName;
            }
            public override string ToString() => CustomerName;
        }

        private void SetupGrid()
        {
            dgvCart.Columns.Add(new DataGridViewTextBoxColumn { Name = "ProductName", HeaderText = "Product", ReadOnly = true, Width = 250 });
            dgvCart.Columns.Add(new DataGridViewTextBoxColumn { Name = "UnitPrice", HeaderText = "Unit Price", ReadOnly = true, Width = 100 });
            dgvCart.Columns.Add(new DataGridViewTextBoxColumn { Name = "Quantity", HeaderText = "Qty", Width = 80 });
            dgvCart.Columns.Add(new DataGridViewTextBoxColumn { Name = "Discount", HeaderText = "Discount", Width = 90 });
            dgvCart.Columns.Add(new DataGridViewTextBoxColumn { Name = "Total", HeaderText = "Total", ReadOnly = true, Width = 100 });
            dgvCart.Columns.Add(new DataGridViewButtonColumn { Name = "Remove", HeaderText = "", Text = "Remove", UseColumnTextForButtonValue = true, Width = 90 });

            dgvCart.CellClick += DgvCart_CellClick;
            dgvCart.CellEndEdit += DgvCart_CellEndEdit;
        }

        private void TxtBarcode_KeyDown(object? sender, KeyEventArgs e)
        {
            if (e.KeyCode != Keys.Enter) return;
            e.SuppressKeyPress = true;

            string code = txtBarcode.Text.Trim();
            if (string.IsNullOrEmpty(code)) return;

            try
            {
                var product = ProductDAL.GetByBarcode(code);
                if (product == null)
                {
                    MessageBox.Show("No product found with this barcode.", "Not Found", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtBarcode.Clear();
                    return;
                }

                if (product.QuantityInStock <= 0)
                {
                    MessageBox.Show($"'{product.ProductName}' is out of stock.", "Out of Stock", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtBarcode.Clear();
                    return;
                }

                AddToCart(product);
                txtBarcode.Clear();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Database error: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void AddToCart(Product product)
        {
            var existing = _cart.FirstOrDefault(i => i.ProductId == product.ProductId);
            if (existing != null)
            {
                if (existing.Quantity + 1 > existing.AvailableStock)
                {
                    MessageBox.Show(
                        $"Only {existing.AvailableStock} unit(s) of '{product.ProductName}' are in stock, " +
                        $"and {existing.Quantity} are already in the cart.",
                        "Insufficient Stock", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                existing.Quantity += 1;
            }
            else
            {
                _cart.Add(new SaleItem
                {
                    ProductId = product.ProductId,
                    ProductName = product.ProductName,
                    UnitPrice = product.SalePrice,
                    Quantity = 1,
                    Discount = 0,
                    AvailableStock = product.QuantityInStock
                });
            }
            RefreshGrid();
        }

        private void RefreshGrid()
        {
            dgvCart.Rows.Clear();
            foreach (var item in _cart)
            {
                dgvCart.Rows.Add(item.ProductName, item.UnitPrice.ToString("N2"), item.Quantity, item.Discount.ToString("N2"), item.Total.ToString("N2"), "Remove");
            }
            RecalculateTotals();
        }

        private void DgvCart_CellClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            if (dgvCart.Columns[e.ColumnIndex].Name == "Remove")
            {
                _cart.RemoveAt(e.RowIndex);
                RefreshGrid();
            }
        }

        private void DgvCart_CellEndEdit(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || e.RowIndex >= _cart.Count) return;
            var colName = dgvCart.Columns[e.ColumnIndex].Name;
            var cellValue = dgvCart.Rows[e.RowIndex].Cells[e.ColumnIndex].Value?.ToString();

            if (colName == "Quantity" && int.TryParse(cellValue, out int qty) && qty > 0)
            {
                var item = _cart[e.RowIndex];
                if (qty > item.AvailableStock)
                {
                    MessageBox.Show(
                        $"Only {item.AvailableStock} unit(s) of '{item.ProductName}' are in stock.",
                        "Insufficient Stock", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
                else
                {
                    item.Quantity = qty;
                }
            }
            else if (colName == "Discount" && decimal.TryParse(cellValue, out decimal disc) && disc >= 0)
                _cart[e.RowIndex].Discount = disc;

            RefreshGrid();
        }

        private void RecalculateTotals()
        {
            decimal subTotal = _cart.Sum(i => i.UnitPrice * i.Quantity);
            decimal lineDiscounts = _cart.Sum(i => i.Discount);
            decimal grandTotal = subTotal - lineDiscounts - numDiscount.Value;
            if (grandTotal < 0) grandTotal = 0;

            lblSubTotal.Text = subTotal.ToString("N2");
            lblGrandTotal.Text = grandTotal.ToString("N2");

            decimal change = numPaid.Value - grandTotal;
            lblChange.Text = change.ToString("N2");
            lblChange.ForeColor = change < 0 ? Color.Red : Color.DarkGreen;
        }

        private void BtnCheckout_Click(object? sender, EventArgs e)
        {
            if (_cart.Count == 0)
            {
                MessageBox.Show("Cart is empty.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            decimal subTotal = _cart.Sum(i => i.UnitPrice * i.Quantity);
            decimal lineDiscounts = _cart.Sum(i => i.Discount);
            decimal grandTotal = Math.Max(0, subTotal - lineDiscounts - numDiscount.Value);

            if (numPaid.Value < grandTotal)
            {
                MessageBox.Show("Paid amount is less than the grand total.", "Insufficient Payment", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                var selectedCustomer = cmbCustomer.SelectedItem as CustomerComboItem;
                var sale = new SaleTransaction
                {
                    InvoiceNo = SalesDAL.GenerateInvoiceNo(),
                    SaleDate = DateTime.Now,
                    CashierId = _currentUser.UserId,
                    CustomerId = selectedCustomer?.CustomerId,
                    CustomerName = selectedCustomer?.CustomerName ?? "Walk-in Customer",
                    SubTotal = subTotal,
                    DiscountTotal = lineDiscounts + numDiscount.Value,
                    GrandTotal = grandTotal,
                    AmountPaid = numPaid.Value,
                    ChangeReturned = numPaid.Value - grandTotal,
                    PaymentMethod = cmbPayment.SelectedItem?.ToString() ?? "Cash"
                };

                int saleId = SalesDAL.SaveSale(sale, _cart);

                var result = MessageBox.Show(
                    $"Sale complete!\nInvoice: {sale.InvoiceNo}\nGrand Total: {grandTotal:N2}\nChange: {sale.ChangeReturned:N2}\n\nDo you want to print the receipt?",
                    "Checkout Successful", MessageBoxButtons.YesNo, MessageBoxIcon.Information);

                if (result == DialogResult.Yes)
                {
                    string receiptText = BuildReceiptText(sale, _cart);
                    PrintHelper.PrintReceipt(receiptText, sale.InvoiceNo);
                }

                ClearCart();
            }
            catch (Exception ex)
            {
                MessageBox.Show("An error occurred during checkout: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private string BuildReceiptText(SaleTransaction sale, List<SaleItem> items)
        {
            var sb = new System.Text.StringBuilder();
            sb.AppendLine("          SUPER STORE POS");
            sb.AppendLine(new string('-', 42));
            sb.AppendLine($"Invoice: {sale.InvoiceNo}");
            sb.AppendLine($"Date: {sale.SaleDate:yyyy-MM-dd HH:mm}");
            sb.AppendLine($"Cashier: {_currentUser.FullName}");
            sb.AppendLine($"Customer: {sale.CustomerName}");
            sb.AppendLine(new string('-', 42));
            sb.AppendLine(string.Format("{0,-18}{1,4}{2,9}{3,9}", "Item", "Qty", "Price", "Total"));
            foreach (var item in items)
            {
                string name = item.ProductName.Length > 18 ? item.ProductName[..18] : item.ProductName;
                sb.AppendLine(string.Format("{0,-18}{1,4}{2,9:N2}{3,9:N2}", name, item.Quantity, item.UnitPrice, item.Total));
            }
            sb.AppendLine(new string('-', 42));
            sb.AppendLine(string.Format("{0,-25}{1,17:N2}", "Sub Total:", sale.SubTotal));
            sb.AppendLine(string.Format("{0,-25}{1,17:N2}", "Discount:", sale.DiscountTotal));
            sb.AppendLine(string.Format("{0,-25}{1,17:N2}", "Grand Total:", sale.GrandTotal));
            sb.AppendLine(string.Format("{0,-25}{1,17:N2}", "Paid:", sale.AmountPaid));
            sb.AppendLine(string.Format("{0,-25}{1,17:N2}", "Change:", sale.ChangeReturned));
            sb.AppendLine($"Payment Method: {sale.PaymentMethod}");
            sb.AppendLine(new string('-', 42));
            sb.AppendLine("       Thank you for shopping!");
            return sb.ToString();
        }

        private void ClearCart()
        {
            _cart.Clear();
            numDiscount.Value = 0;
            numPaid.Value = 0;
            if (cmbCustomer.Items.Count > 0) cmbCustomer.SelectedIndex = 0;
            RefreshGrid();
            txtBarcode.Focus();
        }
    }
}
