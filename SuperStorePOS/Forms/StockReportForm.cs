using SuperStorePOS.DataAccess;
using SuperStorePOS.Helpers;

namespace SuperStorePOS.Forms
{
    public class StockReportForm : Form
    {
        private DataGridView dgv = new() { Dock = DockStyle.Fill, ReadOnly = true, AllowUserToAddRows = false };
        private Button btnRefresh = new() { Text = "Refresh", BackColor = Color.SteelBlue, ForeColor = Color.White };
        private Button btnExportPdf = new() { Text = "Export PDF", BackColor = Color.IndianRed, ForeColor = Color.White };
        private Button btnExportCsv = new() { Text = "Export Excel", BackColor = Color.SeaGreen, ForeColor = Color.White };
        private Label lblValue = new() { AutoSize = true, Font = new Font("Segoe UI", 12, FontStyle.Bold) };

        public StockReportForm()
        {
            Text = "Stock Report";
            Dock = DockStyle.Fill;

            var topPanel = new Panel { Dock = DockStyle.Top, Height = 50, Padding = new Padding(10) };
            btnRefresh.Click += (s, e) => LoadReport();
            btnRefresh.Location = new Point(0, 8);
            btnRefresh.Width = 90;
            topPanel.Controls.Add(btnRefresh);

            btnExportPdf.Location = new Point(100, 8);
            btnExportPdf.Width = 100;
            btnExportPdf.Click += (s, e) => PrintHelper.PrintGridReport(dgv, "Stock Report");
            topPanel.Controls.Add(btnExportPdf);

            btnExportCsv.Location = new Point(210, 8);
            btnExportCsv.Width = 100;
            btnExportCsv.Click += (s, e) => ExportHelper.ExportGridToCsv(dgv, $"StockReport_{DateTime.Now:yyyyMMdd}.csv");
            topPanel.Controls.Add(btnExportCsv);

            dgv.Columns.Add("ProductName", "Product");
            dgv.Columns.Add("CategoryName", "Category");
            dgv.Columns.Add("QuantityInStock", "Qty In Stock");
            dgv.Columns.Add("ReorderLevel", "Reorder Level");
            dgv.Columns.Add("StockValue", "Stock Value");
            dgv.CellFormatting += (s, e) =>
            {
                if (e.RowIndex < 0) return;
                var qtyCell = dgv.Rows[e.RowIndex].Cells["QuantityInStock"].Value;
                var reorderCell = dgv.Rows[e.RowIndex].Cells["ReorderLevel"].Value;
                if (qtyCell != null && reorderCell != null &&
                    int.TryParse(qtyCell.ToString(), out int qty) && int.TryParse(reorderCell.ToString(), out int reorder) &&
                    qty <= reorder)
                {
                    dgv.Rows[e.RowIndex].DefaultCellStyle.BackColor = Color.MistyRose;
                }
            };

            var bottomPanel = new Panel { Dock = DockStyle.Bottom, Height = 40, Padding = new Padding(10) };
            bottomPanel.Controls.Add(lblValue);

            Controls.Add(dgv);
            Controls.Add(bottomPanel);
            Controls.Add(topPanel);

            LoadReport();
        }

        private void LoadReport()
        {
            try
            {
                var rows = SalesDAL.GetStockReport();
                dgv.Rows.Clear();
                decimal totalValue = 0;
                foreach (var r in rows)
                {
                    dgv.Rows.Add(r.ProductName, r.CategoryName, r.QuantityInStock, r.ReorderLevel, r.StockValue.ToString("N2"));
                    totalValue += r.StockValue;
                }
                lblValue.Text = $"Total Stock Value: {totalValue:N2}   (Pink rows = at/below reorder level)";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Could not load the stock report: " + ex.Message);
            }
        }
    }
}
