using SuperStorePOS.DataAccess;

namespace SuperStorePOS.Forms
{
    public class CategoryForm : Form
    {
        private ListBox lstCategories = new() { Dock = DockStyle.Fill };
        private TextBox txtName = new() { PlaceholderText = "Category name", Dock = DockStyle.Top };
        private Button btnAdd = new() { Text = "Add", Dock = DockStyle.Top, Height = 35, BackColor = Color.SeaGreen, ForeColor = Color.White };
        private Button btnDelete = new() { Text = "Delete Selected", Dock = DockStyle.Top, Height = 35, BackColor = Color.IndianRed, ForeColor = Color.White };

        public CategoryForm()
        {
            Text = "Categories";
            Dock = DockStyle.Fill;

            var panel = new Panel { Dock = DockStyle.Fill, Padding = new Padding(15) };
            panel.Controls.Add(lstCategories);
            panel.Controls.Add(btnDelete);
            panel.Controls.Add(btnAdd);
            panel.Controls.Add(txtName);
            Controls.Add(panel);

            btnAdd.Click += (s, e) =>
            {
                if (string.IsNullOrWhiteSpace(txtName.Text)) return;
                try
                {
                    ProductDAL.InsertCategory(txtName.Text.Trim());
                    txtName.Clear();
                    LoadCategories();
                }
                catch (Exception ex) { MessageBox.Show("Error: " + ex.Message); }
            };

            btnDelete.Click += (s, e) =>
            {
                if (lstCategories.SelectedItem == null) return;
                try
                {
                    var cat = (Models.Category)lstCategories.SelectedItem;
                    ProductDAL.DeleteCategory(cat.CategoryId);
                    LoadCategories();
                }
                catch (Exception ex) { MessageBox.Show("Error: " + ex.Message); }
            };

            LoadCategories();
        }

        private void LoadCategories()
        {
            try
            {
                var cats = ProductDAL.GetAllCategories();
                lstCategories.DataSource = cats;
                lstCategories.DisplayMember = "CategoryName";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Could not load categories: " + ex.Message);
            }
        }
    }
}
