using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using Microsoft.Data.SqlClient;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Linq;

namespace RevShopDB_1
{
    public partial class FormProduct : Form
    {
        string connStr = "Data Source=LAPTOP-0FJQBHUB\\SQLEXPRESS;Initial Catalog=RevShopDB;Integrated Security=True;TrustServerCertificate=True;";

        int selectedProductID = -1;
        byte[] selectedImageBytes = null;
        DataGridViewRow selectedRow = null;

        public FormProduct()
        {
            InitializeComponent();
            LoadCategories();
            ReloadTable();
            dgvProducts.CellClick += dgvProducts_CellClick;
            StyleProducts();
        }




        private void StyleProducts()
        {

            dgvProducts.BackgroundColor = Color.FromArgb(25, 25, 45);
            dgvProducts.GridColor = Color.FromArgb(50, 50, 70);
            dgvProducts.BorderStyle = BorderStyle.None;
            dgvProducts.RowHeadersVisible = false;
            dgvProducts.EnableHeadersVisualStyles = false;
            dgvProducts.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgvProducts.RowTemplate.Height = 32;

            dgvProducts.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(20, 20, 50);
            dgvProducts.ColumnHeadersDefaultCellStyle.ForeColor = Color.FromArgb(255, 105, 180);
            dgvProducts.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9f, FontStyle.Bold);
            dgvProducts.ColumnHeadersDefaultCellStyle.SelectionBackColor = Color.FromArgb(20, 20, 50);

            dgvProducts.RowsDefaultCellStyle.BackColor = Color.FromArgb(28, 28, 50);
            dgvProducts.RowsDefaultCellStyle.ForeColor = Color.White;
            dgvProducts.RowsDefaultCellStyle.SelectionBackColor = Color.FromArgb(180, 0, 100);
            dgvProducts.RowsDefaultCellStyle.SelectionForeColor = Color.White;
            dgvProducts.GridColor = Color.FromArgb(40, 40, 65);
            dgvProducts.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;

            dgvProducts.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(33, 33, 58);
            dgvProducts.AlternatingRowsDefaultCellStyle.ForeColor = Color.White;


            StyleProdButton(btnAdd, "➕  Add", Color.FromArgb(0, 180, 140));
            StyleProdButton(btnEdit, "✏  Edit", Color.FromArgb(220, 150, 0));
            StyleProdButton(btnDelete, "🗑  Delete", Color.FromArgb(200, 40, 60));


            panelFormRight.BackColor = Color.FromArgb(22, 22, 45);
            panelFormRight.Paint += (s, e) =>
            {
                using (var brush = new SolidBrush(Color.FromArgb(255, 105, 180)))
                    e.Graphics.FillRectangle(brush, 0, 0, 4, panelFormRight.Height);
            };

            Color labelColor = Color.FromArgb(150, 150, 180);
            Font labelFont = new Font("Segoe UI", 8.5f, FontStyle.Bold);

            label3.ForeColor = labelColor; label3.Font = labelFont; label3.Text = "NAME";
            label4.ForeColor = labelColor; label4.Font = labelFont; label4.Text = "CATEGORY";
            label5.ForeColor = labelColor; label5.Font = labelFont; label5.Text = "BRAND";
            label6.ForeColor = labelColor; label6.Font = labelFont; label6.Text = "PRICE";
            label7.ForeColor = labelColor; label7.Font = labelFont; label7.Text = "STOCK";
            label8.ForeColor = labelColor; label8.Font = labelFont; label8.Text = "PART NUMBER";


            Color inputBg = Color.FromArgb(30, 30, 58);
            Color inputFg = Color.White;
            Font inputFont = new Font("Segoe UI", 10f);

            txtPartNumber.BackColor = inputBg; txtPartNumber.ForeColor = inputFg;
            txtPartNumber.Font = inputFont; txtPartNumber.BorderStyle = BorderStyle.FixedSingle;

            txtName.BackColor = inputBg; txtName.ForeColor = inputFg;
            txtName.Font = inputFont; txtName.BorderStyle = BorderStyle.FixedSingle;

            txtBrand.BackColor = inputBg; txtBrand.ForeColor = inputFg;
            txtBrand.Font = inputFont; txtBrand.BorderStyle = BorderStyle.FixedSingle;

            cmbCategory.BackColor = inputBg; cmbCategory.ForeColor = inputFg;
            cmbCategory.Font = inputFont; cmbCategory.FlatStyle = FlatStyle.Flat;

            numPrice.BackColor = inputBg; numPrice.ForeColor = inputFg;
            numPrice.Font = inputFont; numPrice.BorderStyle = BorderStyle.FixedSingle;

            numStock.BackColor = inputBg; numStock.ForeColor = inputFg;
            numStock.Font = inputFont; numStock.BorderStyle = BorderStyle.FixedSingle;


            StyleProdButton(btnSave, "💾  Save", Color.FromArgb(0, 180, 140));
            StyleProdButton(btnClear, "✖  Clear", Color.FromArgb(180, 30, 50));
            StyleProdButton(btnUploadImage, "📷  Upload Image", Color.FromArgb(220, 150, 0));


            picProductImage.BackColor = Color.FromArgb(20, 20, 40);
            picProductImage.BorderStyle = BorderStyle.FixedSingle;
            picProductImage.SizeMode = PictureBoxSizeMode.Zoom;
        }

        private void StyleProdButton(Button btn, string text, Color color)
        {
            btn.Text = text;
            btn.BackColor = color;
            btn.ForeColor = Color.White;
            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 0;
            btn.Font = new Font("Segoe UI", 9f, FontStyle.Bold);
            btn.Cursor = Cursors.Hand;
        }










        private void dgvProducts_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                selectedRow = dgvProducts.Rows[e.RowIndex];
            }
        }

        private void LoadCategories()
        {
            using (SqlConnection conn = new SqlConnection(connStr))
            {
                string query = "SELECT CategoryID, CategoryName FROM Categories";
                SqlDataAdapter da = new SqlDataAdapter(query, conn);
                DataTable dt = new DataTable();
                da.Fill(dt);

                cmbCategory.DisplayMember = "CategoryName";
                cmbCategory.ValueMember = "CategoryID";
                cmbCategory.DataSource = dt;
            }
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            selectedProductID = -1;
            selectedRow = null;
            panelFormRight.Width = 553;
            ClearFields();
        }

        private void picBoxRight_Click(object sender, EventArgs e)
        {
            panelFormRight.Width = 0;
            ClearFields();
        }

        private void picBoxLeft_Click(object sender, EventArgs e)
        {
            panelFormLeft.Width = 0;
            ClearFields();
        }

        private void picBoxRight_MouseEnter(object sender, EventArgs e) { picBoxRight.BackColor = Color.Teal; }
        private void picBoxRight_MouseLeave(object sender, EventArgs e) { picBoxRight.BackColor = Color.Transparent; }
        private void picBoxLeft_MouseEnter(object sender, EventArgs e) { picBoxLeft.BackColor = Color.Teal; }
        private void picBoxLeft_MouseLeave(object sender, EventArgs e) { picBoxLeft.BackColor = Color.Transparent; }

        private void btnUploadImage_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog ofd = new OpenFileDialog())
            {
                ofd.Filter = "Image Files|*.jpg;*.jpeg;*.png;*.bmp;*.gif";
                ofd.Title = "Select Product Image";

                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    selectedImageBytes = File.ReadAllBytes(ofd.FileName);
                    picProductImage.Image = Image.FromFile(ofd.FileName);
                    picProductImage.SizeMode = PictureBoxSizeMode.Zoom;
                }
            }
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (selectedRow == null)
            {
                MessageBox.Show("Please select a product from the list first.");
                return;
            }

            selectedProductID = Convert.ToInt32(selectedRow.Cells["ProductID"].Value);
            panelFormRight.Width = 553;
            LoadSelectedRow(selectedRow);
        }

        private void LoadSelectedRow(DataGridViewRow row)
        {
            txtPartNumber.Text = row.Cells["PartNumber"].Value?.ToString() ?? "";
            txtName.Text = row.Cells["Name"].Value?.ToString() ?? "";
            txtBrand.Text = row.Cells["Brand"].Value?.ToString() ?? "";


            int catID = Convert.ToInt32(row.Cells["CategoryID"].Value);
            cmbCategory.SelectedValue = catID;


            if (cmbCategory.SelectedValue == null || Convert.ToInt32(cmbCategory.SelectedValue) != catID)
            {
                foreach (DataRowView drv in cmbCategory.Items)
                {
                    if (Convert.ToInt32(drv["CategoryID"]) == catID)
                    {
                        cmbCategory.SelectedItem = drv;
                        break;
                    }
                }
            }

            numPrice.Value = Convert.ToDecimal(row.Cells["Price"].Value);
            numStock.Value = Convert.ToInt32(row.Cells["StockQuantity"].Value);


            var imgCell = row.Cells["ProductImageData"].Value;
            if (imgCell != null && imgCell != DBNull.Value)
            {
                selectedImageBytes = (byte[])imgCell;
                using (MemoryStream ms = new MemoryStream(selectedImageBytes))
                {
                    picProductImage.Image = Image.FromStream(ms);
                    picProductImage.SizeMode = PictureBoxSizeMode.Zoom;
                }
            }
            else
            {
                picProductImage.Image = null;
                selectedImageBytes = null;
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (txtPartNumber.Text == "" || txtName.Text == "" || cmbCategory.SelectedIndex == -1)
            {
                MessageBox.Show("Please fill all required fields!");
                return;
            }

            using (SqlConnection conn = new SqlConnection(connStr))
            {
                conn.Open();
                string query;

                if (selectedProductID == -1)
                {

                    query = @"INSERT INTO Products
                              (PartNumber, Name, Brand, Price, StockQuantity, CategoryID, ProductImageData)
                              VALUES (@part, @name, @brand, @price, @stock, @category, @image)";
                }
                else
                {

                    query = @"UPDATE Products SET
                              PartNumber=@part,
                              Name=@name,
                              Brand=@brand,
                              Price=@price,
                              StockQuantity=@stock,
                              CategoryID=@category,
                              ProductImageData=@image
                              WHERE ProductID=@id";
                }

                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@part", txtPartNumber.Text);
                cmd.Parameters.AddWithValue("@name", txtName.Text);
                cmd.Parameters.AddWithValue("@brand", txtBrand.Text);
                cmd.Parameters.AddWithValue("@price", numPrice.Value);
                cmd.Parameters.AddWithValue("@stock", numStock.Value);
                cmd.Parameters.AddWithValue("@category", cmbCategory.SelectedValue);

                SqlParameter imgParam = new SqlParameter("@image", SqlDbType.VarBinary, -1);
                imgParam.Value = selectedImageBytes != null ? (object)selectedImageBytes : DBNull.Value;
                cmd.Parameters.Add(imgParam);

                if (selectedProductID != -1)
                    cmd.Parameters.AddWithValue("@id", selectedProductID);

                cmd.ExecuteNonQuery();
            }

            MessageBox.Show("Saved successfully!");
            selectedRow = null;
            ReloadTable();
            panelFormRight.Width = 0;
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            selectedProductID = -1;
            ClearFields();
        }

        private void ClearFields()
        {
            txtPartNumber.Clear();
            txtName.Clear();
            txtBrand.Clear();
            cmbCategory.SelectedIndex = -1;
            numPrice.Value = 0;
            numStock.Value = 0;
            picProductImage.Image = null;
            selectedImageBytes = null;
        }

        private void ReloadTable()
        {
            using (SqlConnection conn = new SqlConnection(connStr))
            {
                conn.Open();
                string query = @"
                SELECT  
                    p.ProductID,
                    p.PartNumber,
                    p.Name,
                    p.Brand,
                    p.Price,
                    p.StockQuantity,
                    p.CategoryID,
                    p.ProductImageData,
                    c.CategoryName AS Category
                FROM Products p
                JOIN Categories c ON p.CategoryID = c.CategoryID";

                SqlDataAdapter da = new SqlDataAdapter(query, conn);
                DataTable dt = new DataTable();
                da.Fill(dt);
                dgvProducts.DataSource = dt;


                if (dgvProducts.Columns.Contains("ProductImageData"))
                    dgvProducts.Columns["ProductImageData"].Visible = false;
                if (dgvProducts.Columns.Contains("CategoryID"))
                    dgvProducts.Columns["CategoryID"].Visible = false;


                dgvProducts.RowsDefaultCellStyle.BackColor = Color.FromArgb(28, 28, 50);
                dgvProducts.RowsDefaultCellStyle.ForeColor = Color.White;
                dgvProducts.RowsDefaultCellStyle.SelectionBackColor = Color.FromArgb(180, 0, 100);
                dgvProducts.RowsDefaultCellStyle.SelectionForeColor = Color.White;
                dgvProducts.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(33, 33, 58);
                dgvProducts.AlternatingRowsDefaultCellStyle.ForeColor = Color.White;
                dgvProducts.GridColor = Color.FromArgb(40, 40, 65);


                int count = dt.Rows.Count;
                lblTotalProducts.Text = $"Total Products: {count}";
                lblTotalProducts.ForeColor = count == 0
                    ? Color.OrangeRed
                    : Color.SpringGreen;
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (selectedRow == null)
            {
                MessageBox.Show("Please select a product from the list first.");
                return;
            }

            int id = Convert.ToInt32(selectedRow.Cells["ProductID"].Value);
            string name = selectedRow.Cells["Name"].Value.ToString();

            if (MessageBox.Show($"Remove '{name}'?", "Confirm", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                using (SqlConnection conn = new SqlConnection(connStr))
                {
                    string query = "DELETE FROM Products WHERE ProductID = @id";
                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@id", id);
                    conn.Open();
                    cmd.ExecuteNonQuery();
                }
                selectedRow = null;
                ReloadTable();
            }
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            if (dgvProducts.DataSource is DataTable dt)
            {
                dt.DefaultView.RowFilter = string.Format(
                    "Name LIKE '%{0}%' OR PartNumber LIKE '%{0}%' OR Brand LIKE '%{0}%'",
                    txtSearch.Text);
            }
        }

        private void picSearch_MouseEnter(object sender, EventArgs e) { picSearch.BackColor = Color.FromArgb(45, 52, 71); }
        private void picSearch_MouseLeave(object sender, EventArgs e) { picSearch.BackColor = Color.Transparent; }

        private void picSearch_Click(object sender, EventArgs e)
        {
            if (!string.IsNullOrWhiteSpace(txtSearch.Text))
                txtSearch.Clear();
        }
    }
}