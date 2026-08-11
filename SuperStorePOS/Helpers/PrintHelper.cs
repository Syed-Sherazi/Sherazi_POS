using System.Drawing.Printing;

namespace SuperStorePOS.Helpers
{
    /// <summary>
    /// Prints DataGridView content as a simple tabular report, and prints
    /// plain-text receipts. Works with any installed Windows printer -
    /// including the built-in "Microsoft Print to PDF" printer, which lets
    /// the user save the output as a PDF file instead of printing on paper.
    /// </summary>
    public static class PrintHelper
    {
        public static void PrintGridReport(DataGridView grid, string title)
        {
            var rows = new List<string[]>();
            var visibleCols = grid.Columns.Cast<DataGridViewColumn>().Where(c => c.Visible).ToList();
            rows.Add(visibleCols.Select(c => c.HeaderText).ToArray());

            foreach (DataGridViewRow row in grid.Rows)
            {
                if (row.IsNewRow) continue;
                rows.Add(visibleCols.Select(c => row.Cells[c.Index].Value?.ToString() ?? "").ToArray());
            }

            if (rows.Count <= 1)
            {
                MessageBox.Show("There is no data to print.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            PrintTable(title, rows);
        }

        private static void PrintTable(string title, List<string[]> rows)
        {
            int rowIndex = 0;
            var doc = new PrintDocument();
            doc.DocumentName = title;

            doc.PrintPage += (s, e) =>
            {
                var g = e.Graphics!;
                var headerFont = new Font("Segoe UI", 9, FontStyle.Bold);
                var cellFont = new Font("Segoe UI", 9);
                var titleFont = new Font("Segoe UI", 14, FontStyle.Bold);
                float y = e.MarginBounds.Top;

                if (rowIndex == 0)
                {
                    g.DrawString(title, titleFont, Brushes.Black, e.MarginBounds.Left, y);
                    y += 35;
                }

                int colCount = rows[0].Length;
                float colWidth = e.MarginBounds.Width / (float)colCount;

                while (rowIndex < rows.Count)
                {
                    float x = e.MarginBounds.Left;
                    var cells = rows[rowIndex];
                    var font = rowIndex == 0 ? headerFont : cellFont;

                    foreach (var cell in cells)
                    {
                        g.DrawString(cell, font, Brushes.Black, new RectangleF(x, y, colWidth, 20));
                        x += colWidth;
                    }

                    y += 22;
                    rowIndex++;

                    if (y > e.MarginBounds.Bottom)
                    {
                        e.HasMorePages = true;
                        return;
                    }
                }

                e.HasMorePages = false;
            };

            RunPrintDialog(doc);
        }

        public static void PrintReceipt(string receiptText, string invoiceNo)
        {
            var lines = receiptText.Split('\n');
            int lineIndex = 0;
            var doc = new PrintDocument();
            doc.DocumentName = $"Receipt-{invoiceNo}";

            doc.PrintPage += (s, e) =>
            {
                var g = e.Graphics!;
                var font = new Font("Consolas", 10);
                float y = e.MarginBounds.Top;

                while (lineIndex < lines.Length)
                {
                    g.DrawString(lines[lineIndex], font, Brushes.Black, e.MarginBounds.Left, y);
                    y += 18;
                    lineIndex++;

                    if (y > e.MarginBounds.Bottom)
                    {
                        e.HasMorePages = true;
                        return;
                    }
                }

                e.HasMorePages = false;
            };

            RunPrintDialog(doc);
        }

        private static void RunPrintDialog(PrintDocument doc)
        {
            using var printDialog = new PrintDialog { Document = doc, AllowSomePages = false, UseEXDialog = true };
            if (printDialog.ShowDialog() == DialogResult.OK)
            {
                doc.PrinterSettings = printDialog.PrinterSettings;
                doc.Print();
            }
        }
    }
}
