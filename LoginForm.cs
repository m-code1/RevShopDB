using Microsoft.Data.SqlClient;
using System.Data;

namespace RevShopDB_1
{
    public partial class LoginForm : Form
    {
        string connStr = "Data Source=LAPTOP-0FJQBHUB\\SQLEXPRESS;" +
                 "Initial Catalog=RevShopDB;Integrated Security=True;" +
                 "TrustServerCertificate=True;";

        public LoginForm()
        {
            InitializeComponent();
        }

        private void LoginForm_Load(object sender, EventArgs e)
        {
            LoadProductCards();
            txtPass.UseSystemPasswordChar = true;
            checkBoxSeePass.Checked = false;

            cmbRole.Items.Clear();
            cmbRole.Items.Add("Admin");
            cmbRole.Items.Add("Staff");
            cmbRole.Items.Add("User");
            cmbRole.SelectedIndex = 1;

            LoadCategoryFilter();
            StyleLoginForm();
        }

        private void StyleLoginForm()
        {
            lblCart.Cursor = Cursors.Hand;
            lblCart.ForeColor = Color.White;
            lblCart.MouseEnter += (s, e) => lblCart.ForeColor = Color.FromArgb(255, 200, 0);
            lblCart.MouseLeave += (s, e) => lblCart.ForeColor = Color.White;

            lblLogin.Cursor = Cursors.Hand;
            lblLogin.ForeColor = Color.White;
            lblLogin.MouseEnter += (s, e) => lblLogin.ForeColor = Color.FromArgb(0, 200, 150);
            lblLogin.MouseLeave += (s, e) => lblLogin.ForeColor = Color.White;

            cmbCategory.BackColor = Color.FromArgb(25, 25, 50);
            cmbCategory.ForeColor = Color.White;
            cmbCategory.FlatStyle = FlatStyle.Flat;
            cmbCategory.Font = new Font("Segoe UI", 9.5f);

            txtSearch.Font = new Font("Segoe UI", 10f);
            txtSearch.PlaceholderText = "Search products...";

            flpProducts.BackColor = Color.FromArgb(22, 22, 45);
            flpProducts.Padding = new Padding(10);

            loginPanel.BackColor = Color.FromArgb(14, 14, 30);
            loginPanel.Paint += (s, e) =>
            {
                using (var brush = new SolidBrush(Color.FromArgb(0, 200, 150)))
                    e.Graphics.FillRectangle(brush, 0, 0, 4, loginPanel.Height);
            };

            createAccountPanel.BackColor = Color.FromArgb(14, 14, 30);
            createAccountPanel.Paint += (s, e) =>
            {
                using (var brush = new SolidBrush(Color.FromArgb(0, 200, 150)))
                    e.Graphics.FillRectangle(brush, createAccountPanel.Width - 4, 0,
                                             4, createAccountPanel.Height);
            };

            btnLogin.BackColor = Color.FromArgb(0, 180, 140);
            btnLogin.ForeColor = Color.White;
            btnLogin.FlatStyle = FlatStyle.Flat;
            btnLogin.FlatAppearance.BorderSize = 0;
            btnLogin.Font = new Font("Segoe UI", 10f, FontStyle.Bold);
            btnLogin.Cursor = Cursors.Hand;
            btnLogin.MouseEnter += (s, e) => btnLogin.BackColor = Color.FromArgb(0, 210, 160);
            btnLogin.MouseLeave += (s, e) => btnLogin.BackColor = Color.FromArgb(0, 180, 140);

            btnCreateAccount.BackColor = Color.FromArgb(30, 30, 60);
            btnCreateAccount.ForeColor = Color.White;
            btnCreateAccount.FlatStyle = FlatStyle.Flat;
            btnCreateAccount.FlatAppearance.BorderColor = Color.FromArgb(60, 60, 100);
            btnCreateAccount.FlatAppearance.BorderSize = 1;
            btnCreateAccount.Font = new Font("Segoe UI", 10f, FontStyle.Bold);
            btnCreateAccount.Cursor = Cursors.Hand;

            btnClear.BackColor = Color.FromArgb(200, 100, 0);
            btnClear.ForeColor = Color.White;
            btnClear.FlatStyle = FlatStyle.Flat;
            btnClear.FlatAppearance.BorderSize = 0;
            btnClear.Font = new Font("Segoe UI", 10f, FontStyle.Bold);
            btnClear.Cursor = Cursors.Hand;

            btnCreateAcc.BackColor = Color.FromArgb(0, 180, 140);
            btnCreateAcc.ForeColor = Color.White;
            btnCreateAcc.FlatStyle = FlatStyle.Flat;
            btnCreateAcc.FlatAppearance.BorderSize = 0;
            btnCreateAcc.Font = new Font("Segoe UI", 10f, FontStyle.Bold);
            btnCreateAcc.Cursor = Cursors.Hand;

            btnClear2.BackColor = Color.FromArgb(200, 100, 0);
            btnClear2.ForeColor = Color.White;
            btnClear2.FlatStyle = FlatStyle.Flat;
            btnClear2.FlatAppearance.BorderSize = 0;
            btnClear2.Font = new Font("Segoe UI", 10f, FontStyle.Bold);
            btnClear2.Cursor = Cursors.Hand;

            Color inputBg = Color.FromArgb(25, 25, 50);
            foreach (var txt in new[] { txtName, txtPass, txtFullName,
                                 txtUsername, txtEmail,
                                 txtPassword, txtConfirmPassword })
            {
                txt.BackColor = inputBg;
                txt.ForeColor = Color.White;
                txt.Font = new Font("Segoe UI", 10f);
            }

            flpProducts.AutoScroll = true;
        }

        private void LoadCategoryFilter()
        {
            using (var conn = new Microsoft.Data.SqlClient.SqlConnection(connStr))
            {
                string sql = "SELECT CategoryID, CategoryName FROM Categories ORDER BY CategoryName";
                var da = new Microsoft.Data.SqlClient.SqlDataAdapter(sql, conn);
                DataTable dt = new DataTable();
                da.Fill(dt);

                DataRow allRow = dt.NewRow();
                allRow["CategoryID"] = DBNull.Value;
                allRow["CategoryName"] = "All Categories";
                dt.Rows.InsertAt(allRow, 0);

                cmbCategory.DisplayMember = "CategoryName";
                cmbCategory.ValueMember = "CategoryID";
                cmbCategory.DataSource = dt;
                cmbCategory.SelectedIndex = 0;
            }
        }


        private async void btnLogin_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtName.Text) || string.IsNullOrWhiteSpace(txtPass.Text))
            {
                MessageBox.Show("Please fill in all fields.", "Validation Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (SqlConnection conn = new SqlConnection(connStr))
                {
                    await conn.OpenAsync();


                    string sql = @"SELECT Role FROM Users 
                                   WHERE Username = @username 
                                   AND Password = CONVERT(VARCHAR(64), HASHBYTES('SHA2_256', @password), 2)";

                    using (SqlCommand cmd = new SqlCommand(sql, conn))
                    {
                        cmd.Parameters.Add("@username", SqlDbType.NVarChar).Value = txtName.Text.Trim();
                        cmd.Parameters.Add("@password", SqlDbType.NVarChar).Value = txtPass.Text.Trim();

                        object result = await cmd.ExecuteScalarAsync();

                        if (result != null)
                        {
                            string userRole = result.ToString();
                            MessageBox.Show($"Login Successful! Welcome {userRole}", "Success",
                                MessageBoxButtons.OK, MessageBoxIcon.Information);
                            HandleRoleRedirection(userRole);
                        }
                        else
                        {
                            MessageBox.Show("Invalid username or password.", "Access Denied",
                                MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                }
            }
            catch (SqlException ex)
            {
                MessageBox.Show($"Database Error: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"General Error: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void HandleRoleRedirection(string role)
        {
            if (role == "Admin")
            {
                MainForm adminDashboard = new MainForm(txtName.Text);
                adminDashboard.Show();
            }
            else if (role == "Staff")
            {
                StaffForm staffDashboard = new StaffForm(txtName.Text);
                staffDashboard.Show();
            }
            else if (role == "User")
            {
                CustomerForm customerDashboard = new CustomerForm(txtName.Text);
                customerDashboard.Show();
            }

            this.Hide();
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            txtName.Clear();
            txtPass.Clear();
            checkBoxSeePass.Checked = false;
            txtPass.UseSystemPasswordChar = true;
            txtName.Focus();
        }

        private void checkBoxSeePass_CheckedChanged(object sender, EventArgs e)
        {
            txtPass.UseSystemPasswordChar = !checkBoxSeePass.Checked;
        }

        private void btnCreateAcc_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtFullName.Text) ||
                string.IsNullOrWhiteSpace(txtUsername.Text) ||
                string.IsNullOrWhiteSpace(txtEmail.Text) ||
                string.IsNullOrWhiteSpace(txtPassword.Text) ||
                string.IsNullOrWhiteSpace(txtConfirmPassword.Text))
            {
                MessageBox.Show("Please fill in all fields.", "Validation Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (txtPassword.Text != txtConfirmPassword.Text)
            {
                MessageBox.Show("Passwords do not match!", "Validation Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (cmbRole.SelectedIndex == -1)
            {
                MessageBox.Show("Please select a role.", "Validation Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!chkTerms.Checked)
            {
                MessageBox.Show("You must agree to the Terms and Conditions.", "Validation Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using (SqlConnection conn = new SqlConnection(connStr))
            {
                try
                {
                    conn.Open();

                    string checkSql = "SELECT COUNT(*) FROM Users WHERE Username = @username";
                    SqlCommand checkCmd = new SqlCommand(checkSql, conn);
                    checkCmd.Parameters.AddWithValue("@username", txtUsername.Text.Trim());

                    int exists = (int)checkCmd.ExecuteScalar();
                    if (exists > 0)
                    {
                        MessageBox.Show("Username already exists. Please choose another.",
                            "Duplicate Username", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    string insertSql = @"INSERT INTO Users (Username, Password, Role)
                                         VALUES (
                                             @username,
                                             CONVERT(VARCHAR(64), HASHBYTES('SHA2_256', @password), 2),
                                             @role
                                         )";

                    SqlCommand insertCmd = new SqlCommand(insertSql, conn);
                    insertCmd.Parameters.AddWithValue("@username", txtUsername.Text.Trim());
                    insertCmd.Parameters.AddWithValue("@password", txtPassword.Text.Trim());
                    insertCmd.Parameters.AddWithValue("@role", cmbRole.SelectedItem.ToString());

                    insertCmd.ExecuteNonQuery();

                    MessageBox.Show("Account created successfully! You can now log in.", "Success",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);

                    ClearCreateAccountFields();

                    createAccountPanel.Width = 0;
                    createAccountPanel.Visible = false;
                    isCreateAccountOpen = false;

                    loginPanel.Width = 455;
                    loginPanel.Visible = true;
                    loginPanel.Left = this.ClientSize.Width - loginPanel.Width;
                    isLoginOpen = true;
                }
                catch (SqlException ex)
                {
                    MessageBox.Show($"Database Error: {ex.Message}", "Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btnClear2_Click(object sender, EventArgs e)
        {
            ClearCreateAccountFields();
        }

        private void ClearCreateAccountFields()
        {
            txtFullName.Clear();
            txtUsername.Clear();
            txtEmail.Clear();
            txtPassword.Clear();
            txtConfirmPassword.Clear();
            chkTerms.Checked = false;
            cmbRole.SelectedIndex = 1;
        }

        private void LoadProductCards(string search = null, int? categoryId = null)
        {
            flpProducts.Controls.Clear();
            flpProducts.SuspendLayout();

            using (var conn = new Microsoft.Data.SqlClient.SqlConnection(connStr))
            {
                string sql = @"SELECT p.ProductID, p.Brand, p.Name, p.Price, 
                              p.ProductImageData, p.CategoryID,
                              c.CategoryName, p.StockQuantity
                       FROM Products p
                       JOIN Categories c ON p.CategoryID = c.CategoryID
                       WHERE (@search IS NULL OR p.Name LIKE '%'+@search+'%')
                         AND (@catId  IS NULL OR p.CategoryID = @catId)";

                var cmd = new Microsoft.Data.SqlClient.SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@search", (object)search ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@catId", (object)categoryId ?? DBNull.Value);

                conn.Open();
                var rdr = cmd.ExecuteReader();

                while (rdr.Read())
                {
                    var card = new ProductCard();
                    card.Margin = new Padding(10);

                    byte[] imgBytes = rdr.IsDBNull(4) ? null : (byte[])rdr[4];

                    card.SetData(
                        rdr.GetInt32(0),
                        rdr.GetString(1),
                        rdr.GetString(2),
                        rdr.GetDecimal(3),
                        imgBytes,
                        rdr.GetString(6)
                    );
                    int stock = rdr.IsDBNull(5) ? 99 : rdr.GetInt32(5);
                    if (stock <= 5) card.SetStockBadge(stock);

                    card.AddToCartClicked += (s, productId) =>
                    {
                        PromptLogin("add this item to your cart");
                    };

                    card.ViewClicked += (s, productId) =>
                    {
                        PromptLogin("view product details");
                    };

                    flpProducts.Controls.Add(card);
                }
            }

            flpProducts.ResumeLayout();
        }

        private void PromptLogin(string action)
        {
            var result = MessageBox.Show(
                $"You need to log in to {action}.\n\nWould you like to log in now?",
                "Login Required",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Information
            );

            if (result == DialogResult.Yes)
            {
                loginPanel.Width = 455;
                loginPanel.Visible = true;
                loginPanel.Left = this.ClientSize.Width - loginPanel.Width;
                isLoginOpen = true;
            }
        }

        bool isLoginOpen = false;
        private void lblLogin_Click(object sender, EventArgs e)
        {
            if (!isLoginOpen)
            {
                loginPanel.Width = 455;
                loginPanel.Visible = true;
                loginPanel.Left = this.ClientSize.Width - loginPanel.Width;
                isLoginOpen = true;
            }
            else
            {
                loginPanel.Width = 0;
                loginPanel.Visible = false;
                isLoginOpen = false;
            }
        }

        bool isCreateAccountOpen = false;
        private void btnCreateAccount_Click(object sender, EventArgs e)
        {
            if (!isCreateAccountOpen)
            {
                createAccountPanel.Width = 417;
                createAccountPanel.Visible = true;
                createAccountPanel.Left = 0;
                isCreateAccountOpen = true;
            }
            else
            {
                createAccountPanel.Width = 0;
                createAccountPanel.Visible = false;
                isCreateAccountOpen = false;
            }
        }

        private void lblLoginLink_Click(object sender, EventArgs e)
        {
            createAccountPanel.Width = 0;
            createAccountPanel.Visible = false;
            isCreateAccountOpen = false;

            loginPanel.Width = 455;
            loginPanel.Visible = true;
            loginPanel.Left = this.ClientSize.Width - loginPanel.Width;
            isLoginOpen = true;
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            LoadProductCards(search: txtSearch.Text);
        }

        private void cmbCategory_SelectedIndexChanged(object sender, EventArgs e)
        {
            int? catId = null;

            if (cmbCategory.SelectedValue != null && cmbCategory.SelectedValue != DBNull.Value)
            {
                if (int.TryParse(cmbCategory.SelectedValue.ToString(), out int id))
                    catId = id;
            }

            LoadProductCards(categoryId: catId);
        }

        private void lblCart_Click(object sender, EventArgs e)
        {
            PromptLogin("view your cart");
        }
    }
}