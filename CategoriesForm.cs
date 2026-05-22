using System;
using Microsoft.Data.SqlClient;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace RevShopDB_1
{
    public partial class CategoriesForm : Form
    {

        string connStr = "Data Source=LAPTOP-0FJQBHUB\\SQLEXPRESS;Initial Catalog=RevShopDB;Integrated Security=True;TrustServerCertificate=True;";
        public CategoriesForm()
        {
            InitializeComponent();
        }

        private void btnBackCat_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void LoadCategories()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connStr))
                {
                    string query = "SELECT CategoryID, CategoryName FROM Categories";
                    SqlDataAdapter da = new SqlDataAdapter(query, conn);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    dgvCategories.DataSource = dt;
                    lblTotalCategories.Text = "Total Categories: " + dt.Rows.Count;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Failed to load: " + ex.Message);
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtCategoryName.Text)) return;

            using (SqlConnection conn = new SqlConnection(connStr))
            {
                string query = "INSERT INTO Categories (CategoryName) VALUES (@name)";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@name", txtCategoryName.Text);

                conn.Open();
                cmd.ExecuteNonQuery();
                MessageBox.Show("Category added!");
                LoadCategories();
                ClearInputs();
            }
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (dgvCategories.CurrentRow == null || dgvCategories.CurrentRow.Index < 0)
            {
                MessageBox.Show("Please select a category from the list first!", "Selection Required", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using (SqlConnection conn = new SqlConnection(connStr))
            {
                int id = Convert.ToInt32(dgvCategories.CurrentRow.Cells["CategoryID"].Value);

                string query = "UPDATE Categories SET CategoryName=@name WHERE CategoryID=@id";

                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@name", txtCategoryName.Text);
                cmd.Parameters.AddWithValue("@id", id);

                conn.Open();
                cmd.ExecuteNonQuery();

                MessageBox.Show("Updated!");
                LoadCategories();
                ClearInputs();
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dgvCategories.CurrentRow == null) return;

            try
            {
                using (SqlConnection conn = new SqlConnection(connStr))
                {
                    int id = Convert.ToInt32(dgvCategories.CurrentRow.Cells["CategoryID"].Value);
                    string query = "DELETE FROM Categories WHERE CategoryID=@id";

                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@id", id);

                    conn.Open();
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Deleted!");
                    LoadCategories();
                    ClearInputs();
                }
            }
            catch (SqlException ex) when (ex.Number == 547)
            {
                MessageBox.Show("Cannot delete: This category is still linked to products!", "RevShop DB", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }








        private void CategoriesForm_Load(object sender, EventArgs e)
        {
            StyleCategories();
            LoadCategories();
        }


        private void StyleCategories()
        {

            dgvCategories.BackgroundColor = Color.FromArgb(25, 25, 45);
            dgvCategories.GridColor = Color.FromArgb(50, 50, 70);
            dgvCategories.BorderStyle = BorderStyle.None;
            dgvCategories.RowHeadersVisible = false;
            dgvCategories.EnableHeadersVisualStyles = false;
            dgvCategories.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;

            dgvCategories.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(20, 20, 50);
            dgvCategories.ColumnHeadersDefaultCellStyle.ForeColor = Color.FromArgb(0, 200, 150);
            dgvCategories.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9f, FontStyle.Bold);
            dgvCategories.ColumnHeadersDefaultCellStyle.SelectionBackColor = Color.FromArgb(20, 20, 50);


            dgvCategories.DefaultCellStyle.BackColor = Color.FromArgb(28, 28, 50);
            dgvCategories.DefaultCellStyle.ForeColor = Color.White;
            dgvCategories.DefaultCellStyle.SelectionBackColor = Color.FromArgb(0, 150, 120);
            dgvCategories.DefaultCellStyle.SelectionForeColor = Color.White;
            dgvCategories.DefaultCellStyle.Font = new Font("Segoe UI", 9.5f);
            dgvCategories.DefaultCellStyle.Padding = new Padding(5, 0, 0, 0);

            
            dgvCategories.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(33, 33, 58);
            dgvCategories.AlternatingRowsDefaultCellStyle.ForeColor = Color.White;
            dgvCategories.RowsDefaultCellStyle.BackColor = Color.FromArgb(28, 28, 50);
            dgvCategories.RowTemplate.Height = 32; 

            
            label7.Text = "📋  CATEGORY LIST";
            label7.Font = new Font("Segoe UI", 10f, FontStyle.Bold);
            label7.ForeColor = Color.FromArgb(0, 200, 150);
            label7.BackColor = Color.Transparent;
            label7.AutoSize = true;

            lblTotalCategories.Font = new Font("Segoe UI", 9f, FontStyle.Bold);
            lblTotalCategories.ForeColor = Color.FromArgb(0, 230, 180);

            label4.Text = "⚙️  CATEGORY DETAILS";
            label4.Font = new Font("Segoe UI", 10f, FontStyle.Bold);
            label4.ForeColor = Color.FromArgb(0, 200, 150);
            label4.BackColor = Color.Transparent;
            label4.AutoSize = true;

            label5.ForeColor = Color.FromArgb(150, 150, 180);
            label5.Font = new Font("Segoe UI", 8.5f, FontStyle.Bold);

            
            txtCategoryName.BackColor = Color.FromArgb(28, 28, 55);
            txtCategoryName.ForeColor = Color.White;
            txtCategoryName.Font = new Font("Segoe UI", 11f);
            txtCategoryName.BorderStyle = BorderStyle.FixedSingle;
            txtCategoryName.Size = new Size(287, 28);

            
            StyleCatButton(btnSave, "💾  Save", Color.FromArgb(0, 180, 140));
            StyleCatButton(btnClear, "✖  Clear", Color.FromArgb(90, 100, 120));
            StyleCatButton(btnEdit, "✏  Edit", Color.FromArgb(220, 150, 0));
            StyleCatButton(btnDelete, "🗑  Delete", Color.FromArgb(200, 40, 60));

            
            splitContainer1.Panel1.Paint += (s, e) =>
            {
                using (var pen = new Pen(Color.FromArgb(0, 200, 150), 2))
                    e.Graphics.DrawLine(pen, 32, 48, 32 + 200, 48);
            };

            splitContainer1.Panel2.Paint += (s, e) =>
            {
                using (var brush = new SolidBrush(Color.FromArgb(0, 200, 150)))
                    e.Graphics.FillRectangle(brush, 0, 0, 4, splitContainer1.Panel2.Height);
                using (var pen = new Pen(Color.FromArgb(0, 200, 150), 2))
                    e.Graphics.DrawLine(pen, 38, 120, 38 + 289, 120);
            };
        }

        private void StyleCatButton(Button btn, string text, Color color)
        {
            btn.Text = text;
            btn.BackColor = color;
            btn.ForeColor = Color.White;
            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 0;
            btn.Font = new Font("Segoe UI", 9.5f, FontStyle.Bold);
            btn.Cursor = Cursors.Hand;
            btn.Size = new Size(110, 44);
        }



        private void dgvCategories_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (dgvCategories.CurrentRow != null)
            {
                txtCategoryName.Text = dgvCategories.CurrentRow.Cells["CategoryName"].Value.ToString();
            }
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            DataTable dt = dgvCategories.DataSource as DataTable;
            if (dt != null)
            {
                dt.DefaultView.RowFilter = string.Format("CategoryName LIKE '%{0}%'", txtSearch.Text.Replace("'", "''"));

                lblTotalCategories.Text = "Total Categories: " + dt.DefaultView.Count;
            }
        }

        private void ClearInputs()
        {
            txtCategoryName.Clear();

            txtSearch.Clear();

            if (dgvCategories.DataSource != null)
            {
                (dgvCategories.DataSource as DataTable).DefaultView.RowFilter = string.Empty;
            }

            dgvCategories.ClearSelection();
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearInputs();

            txtCategoryName.Focus();
        }
    }
}
