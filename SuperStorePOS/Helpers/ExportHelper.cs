namespace SuperStorePOS.Helpers
{
    /// <summary>
    /// Exports DataGridView content to CSV, which opens directly in Excel.
    /// No external libraries needed - keeps the project dependency-free.
    /// </summary>
    public static class ExportHelper
    {
        public static void ExportGridToCsv(DataGridView grid, string suggestedFileName)
        {
            if (grid.Rows.Count == 0)
            {
                MessageBox.Show("There is no data to export.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            using var sfd = new SaveFileDialog
            {
                Filter = "Excel CSV file (*.csv)|*.csv",
                FileName = suggestedFileName
            };
            if (sfd.ShowDialog() != DialogResult.OK) return;

            var visibleCols = grid.Columns.Cast<DataGridViewColumn>().Where(c => c.Visible).ToList();
            var sb = new System.Text.StringBuilder();
            sb.AppendLine(string.Join(",", visibleCols.Select(c => Escape(c.HeaderText))));

            foreach (DataGridViewRow row in grid.Rows)
            {
                if (row.IsNewRow) continue;
                sb.AppendLine(string.Join(",", visibleCols.Select(c => Escape(row.Cells[c.Index].Value?.ToString() ?? ""))));
            }

            File.WriteAllText(sfd.FileName, sb.ToString(), System.Text.Encoding.UTF8);
            MessageBox.Show("Excel (CSV) file save ho gayi:\n" + sfd.FileName, "Export Successful", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private static string Escape(string value)
        {
            if (value.Contains(',') || value.Contains('"') || value.Contains('\n'))
                return "\"" + value.Replace("\"", "\"\"") + "\"";
            return value;
        }
    }
}
