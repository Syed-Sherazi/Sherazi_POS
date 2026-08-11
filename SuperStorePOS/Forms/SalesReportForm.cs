using SuperStorePOS.DataAccess;
using SuperStorePOS.Helpers;

namespace SuperStorePOS.Forms
{
    public class SalesReportForm : Form
    {
        private DateTimePicker dtFrom = new() { Format = DateTimePickerFormat.Short };
        private DateTimePicker dtTo = new() { Format = DateTimePickerFormat.Short };
        private Button btnRun = new() { Text = "Run Report", BackColor = Color.SteelBlue, ForeColor = Color.White };
        private Button btnExportPdf = new() { Text = "Export PDF", BackColor = Color.IndianRed, ForeColor = Color.White };
        private Button btnExportCsv = new() { Text = "Export Excel", BackColor = Color.SeaGreen, ForeColor = Color.White };
        private DataGridView dgv = new() { Dock = DockStyle.Fill, ReadOnly = true, AllowUserToAddRows = false };
        private Label lblTotal = new() { AutoSize = true, Font = new Font("Segoe UI", 12, FontStyle.Bold) };

        public SalesReportForm()
        {
            Text = "Sales Report";
            Dock = DockStyle.Fill;

            dtFrom.Value = DateTime.Today;
            dtTo.Value = DateTime.Today;

            var topPanel = new FlowLayoutPanel { Dock = DockStyle.Top, Height = 60, Padding = new Padding(10) };
            topPanel.Controls.Add(new Label { Text = "From:", AutoSize = true, Margin = new Padding(5, 12, 5, 0) });
            topPanel.Controls.Add(dtFrom);
            topPanel.Controls.Add(new Label { Text = "To:", AutoSize = true, Margin = new Padding(15, 12, 5, 0) });
            topPanel.Controls.Add(dtTo);
            btnRun.Margin = new Padding(20, 8, 0, 0);
            btnRun.Click += BtnRun_Click;
            topPanel.Controls.Add(btnRun);

            btnExportPdf.Margin = new Padding(15, 8, 0, 0);
            btnExportPdf.Click += (s, e) => PrintHelper.PrintGridReport(dgv, "Sales Report");
            topPanel.Controls.Add(btnExportPdf);

            btnExportCsv.Margin = new Padding(10, 8, 0, 0);
            btnExportCsv.Click += (s, e) => ExportHelper.ExportGridToCsv(dgv, $"SalesReport_{DateTime.Now:yyyyMMdd}.csv");
            topPanel.Controls.Add(btnExportCsv);

            dgv.Columns.Add("InvoiceNo", "Invoice No");
            dgv.Columns.Add("SaleDate", "Date");
            dgv.Columns.Add("CashierName", "Cashier");
            dgv.Columns.Add("CustomerName", "Customer");
            dgv.Columns.Add("GrandTotal", "Grand Total");
            dgv.Columns.Add("PaymentMethod", "Payment");

            var bottomPanel = new Panel { Dock = DockStyle.Bottom, Height = 40, Padding = new Padding(10) };
            bottomPanel.Controls.Add(lblTotal);

            Controls.Add(dgv);
            Controls.Add(bottomPanel);
            Controls.Add(topPanel);

            BtnRun_Click(this, EventArgs.Empty);
        }

        private void BtnRun_Click(object? sender, EventArgs e)
        {
            try
            {
                var rows = SalesDAL.GetSalesReport(dtFrom.Value.Date, dtTo.Value.Date.AddDays(1).AddSeconds(-1));
                dgv.Rows.Clear();
                decimal total = 0;
                foreach (var r in rows)
                {
                    dgv.Rows.Add(r.InvoiceNo, r.SaleDate.ToString("yyyy-MM-dd HH:mm"), r.CashierName, r.CustomerName, r.GrandTotal.ToString("N2"), r.PaymentMethod);
                    total += r.GrandTotal;
                }
                lblTotal.Text = $"Total Sales: {total:N2}  ({rows.Count} invoices)";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Could not load the report: " + ex.Message);
            }
        }
    }
}
