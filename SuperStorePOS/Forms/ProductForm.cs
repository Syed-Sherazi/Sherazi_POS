using SuperStorePOS.DataAccess;
using SuperStorePOS.Models;

namespace SuperStorePOS.Forms
{
    public class ProductForm : Form
    {
        private DataGridView dgv = new() { Dock = DockStyle.Fill, ReadOnly = true, AllowUserToAddRows = false, SelectionMode = DataGridViewSelectionMode.FullRowSelect, MultiSelect = false };
        private TextBox txtSearch = new() { PlaceholderText = "Search product..." };
        private TextBox txtBarcode = new() { PlaceholderText = "Barcode" };
        private TextBox txtName = new() { PlaceholderText = "Product Name" };
        private TextBox txtNameUrdu = new() { PlaceholderText = "Urdu Name (optional)", RightToLeft = RightToLeft.Yes };
        private TextBox txtPackSize = new() { PlaceholderText = "e.g. 1kg, 500ml, Dozen" };
        private ComboBox cmbCategory = new() { DropDownStyle = ComboBoxStyle.DropDownList };
        private NumericUpDown numPurchase = new() { Maximum = 9999999, DecimalPlaces = 2 };
        private NumericUpDown numSale = new() { Maximum = 9999999, DecimalPlaces = 2 };
        private NumericUpDown numQty = new() { Maximum = 999999 };
        private NumericUpDown numReorder = new() { Maximum = 999999, Value = 10 };
        private Button btnAdd = new() { Text = "Add New" };
        private Button btnSave = new() { Text = "Save" };
        private Button btnDelete = new() { Text = "Delete" };
        private List<Product> _products = new();
        private int _editingId = 0;

        public ProductForm()
        {
            Text = "Products";
            Dock = DockStyle.Fill;
            BuildUi();
            LoadCategories();
            LoadProducts();
        }

        private void BuildUi()
        {
            var layout = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2 };
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 65));
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 35));

            var leftPanel = new Panel { Dock = DockStyle.Fill };
            txtSearch.Dock = DockStyle.Top;
            txtSearch.Font = new Font("Segoe UI", 10);
            txtSearch.TextChanged += (s, e) => LoadProducts(txtSearch.Text);
            dgv.Columns.Add("ProductId", "ID");
            dgv.Columns.Add("Barcode", "Barcode");
            dgv.Columns.Add("ProductName", "Name");
            dgv.Columns.Add("ProductNameUrdu", "Urdu Name");
            dgv.Columns.Add("PackSize", "Pack Size");
            dgv.Columns.Add("CategoryName", "Category");
            dgv.Columns.Add("PurchasePrice", "Purchase");
            dgv.Columns.Add("SalePrice", "Sale");
            dgv.Columns.Add("QuantityInStock", "Qty");
            dgv.Columns.Add("ReorderLevel", "Reorder Lvl");
            dgv.Columns["ProductId"].Visible = false;
            dgv.SelectionChanged += Dgv_SelectionChanged;
            leftPanel.Controls.Add(dgv);
            leftPanel.Controls.Add(txtSearch);

            var formPanel = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, Padding = new Padding(15), RowCount = 11 };
            AddRow(formPanel, "Barcode:", txtBarcode, 0);
            AddRow(formPanel, "Name:", txtName, 1);
            AddRow(formPanel, "Urdu Name:", txtNameUrdu, 2);
            AddRow(formPanel, "Pack Size:", txtPackSize, 3);
            AddRow(formPanel, "Category:", cmbCategory, 4);
            AddRow(formPanel, "Purchase Price:", numPurchase, 5);
            AddRow(formPanel, "Sale Price:", numSale, 6);
            AddRow(formPanel, "Qty In Stock:", numQty, 7);
            AddRow(formPanel, "Reorder Level:", numReorder, 8);

            var btnPanel = new FlowLayoutPanel { Dock = DockStyle.Fill, FlowDirection = FlowDirection.LeftToRight };
            btnAdd.Click += (s, e) => ClearForm();
            btnSave.Click += BtnSave_Click;
            btnSave.BackColor = Color.SeaGreen; btnSave.ForeColor = Color.White;
            btnDelete.Click += BtnDelete_Click;
            btnDelete.BackColor = Color.IndianRed; btnDelete.ForeColor = Color.White;
            foreach (var b in new[] { btnAdd, btnSave, btnDelete }) { b.Width = 100; b.Height = 35; btnPanel.Controls.Add(b); }
            formPanel.Controls.Add(btnPanel, 0, 9);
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

        private void LoadCategories()
        {
            cmbCategory.DataSource = ProductDAL.GetAllCategories();
            cmbCategory.DisplayMember = "CategoryName";
            cmbCategory.ValueMember = "CategoryId";
        }

        private void LoadProducts(string? search = null)
        {
            try
            {
                _products = ProductDAL.GetAll(search);
                dgv.Rows.Clear();
                foreach (var p in _products)
                    dgv.Rows.Add(p.ProductId, p.Barcode, p.ProductName, p.ProductNameUrdu, p.PackSize, p.CategoryName, p.PurchasePrice.ToString("N2"), p.SalePrice.ToString("N2"), p.QuantityInStock, p.ReorderLevel);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Could not load products: " + ex.Message);
            }
        }

        private void Dgv_SelectionChanged(object? sender, EventArgs e)
        {
            if (dgv.SelectedRows.Count == 0) return;
            int id = Convert.ToInt32(dgv.SelectedRows[0].Cells["ProductId"].Value);
            var p = _products.FirstOrDefault(x => x.ProductId == id);
            if (p == null) return;

            _editingId = p.ProductId;
            txtBarcode.Text = p.Barcode;
            txtName.Text = p.ProductName;
            txtNameUrdu.Text = p.ProductNameUrdu;
            txtPackSize.Text = p.PackSize;
            cmbCategory.SelectedValue = p.CategoryId;
            numPurchase.Value = p.PurchasePrice;
            numSale.Value = p.SalePrice;
            numQty.Value = p.QuantityInStock;
            numReorder.Value = p.ReorderLevel;
        }

        private void BtnSave_Click(object? sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtName.Text))
            {
                MessageBox.Show("Product name required.");
                return;
            }

            var p = new Product
            {
                ProductId = _editingId,
                Barcode = txtBarcode.Text.Trim(),
                ProductName = txtName.Text.Trim(),
                ProductNameUrdu = txtNameUrdu.Text.Trim(),
                PackSize = txtPackSize.Text.Trim(),
                CategoryId = cmbCategory.SelectedValue is int cid ? cid : 0,
                PurchasePrice = numPurchase.Value,
                SalePrice = numSale.Value,
                QuantityInStock = (int)numQty.Value,
                ReorderLevel = (int)numReorder.Value,
                IsActive = true
            };

            try
            {
                if (_editingId == 0) ProductDAL.Insert(p);
                else ProductDAL.Update(p);

                LoadProducts();
                ClearForm();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Save error: " + ex.Message);
            }
        }

        private void BtnDelete_Click(object? sender, EventArgs e)
        {
            if (_editingId == 0) { MessageBox.Show("Please select a product first."); return; }
            if (MessageBox.Show("Delete this product?", "Confirm", MessageBoxButtons.YesNo) != DialogResult.Yes) return;

            try
            {
                ProductDAL.Delete(_editingId);
                LoadProducts();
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
            txtBarcode.Clear();
            txtName.Clear();
            txtNameUrdu.Clear();
            txtPackSize.Clear();
            numPurchase.Value = 0;
            numSale.Value = 0;
            numQty.Value = 0;
            numReorder.Value = 10;
            dgv.ClearSelection();
        }
    }
}
