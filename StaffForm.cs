using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Text;
using System.Drawing;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;

namespace RevShopDB_1
{
    public partial class StaffForm : Form
    {
        string connStr = "Data Source=LAPTOP-0FJQBHUB\\SQLEXPRESS;" +
                         "Initial Catalog=RevShopDB;Integrated Security=True;" +
                         "TrustServerCertificate=True;";

        private string _username;



        private int _lastTxnID = 0;
        private decimal _lastTotal = 0;
        private decimal _lastChange = 0;
        private string _lastPayment = "";
        private string _lastCustomer = "";
        private List<CartItem> _lastCartItems = new List<CartItem>();



        private decimal _shiftTotal = 0;
        private int _shiftTxns = 0;
        private decimal _discountedTotal = 0;

        private class CartItem
        {
            public int ProductID { get; set; }
            public string Name { get; set; }
            public string Brand { get; set; }
            public decimal UnitPrice { get; set; }
            public int Quantity { get; set; }
            public decimal Subtotal => UnitPrice * Quantity;
        }

        private List<CartItem> cartItems = new List<CartItem>();

        private enum PanelMode { None, Inventory, ProductDetail }
        private PanelMode currentPanelMode = PanelMode.None;



        public StaffForm(string user)
        {
            InitializeComponent();
            _username = user;
            lblCashier.Text = "Cashier: " + user;

            LoadCategoryFilter();
            LoadProductCards();
            LoadRecentSales();
            GenerateInvoiceNumber();
            UpdateCartCount();
            StyleStaffForm();
            dgvSales.CellPainting += dgvSales_CellPainting;

            cartPanel.Width = 0;
            cartPanel.Visible = false;
            inventoryPanelLeft.Width = 0;
            inventoryPanelLeft.Visible = false;
            inventoryPanel.Height = 0;
            inventoryPanel.Visible = false;

            HideLeftPanelControls();

            txtCashTendered.TextChanged += txtCashTendered_TextChanged;
            txtTxnSearch.TextChanged += txtTxnSearch_TextChanged;



            dgvSales.CellClick -= dgvSales_CellClick;
            dgvSales.CellClick += dgvSales_CellClick;



            this.KeyPreview = true;
            this.KeyDown += (s, e) =>
            {
                if (e.KeyCode == Keys.F12) btnbtnCheckout_Click(s, e);
            };

            timer1.Start();
        }




        private void StyleStaffForm()
        {
            panelNav.BackColor = Color.FromArgb(12, 12, 28);
            panelNav.Paint += (s, e) =>
            {
                using (var pen = new Pen(Color.FromArgb(50, 50, 100), 1))
                    e.Graphics.DrawLine(pen, 0, panelNav.Height - 1,
                                        panelNav.Width, panelNav.Height - 1);
            };

            lblTitle.ForeColor = Color.FromArgb(0, 200, 180);
            lblTitle.Font = new Font("Segoe UI", 15f, FontStyle.Bold);
            lblCashier.ForeColor = Color.FromArgb(0, 200, 180);
            lblCashier.Font = new Font("Segoe UI", 11f, FontStyle.Bold);
            label2.ForeColor = Color.White;
            label2.Font = new Font("Segoe UI", 10f, FontStyle.Bold);

            panelSearch.BackColor = Color.FromArgb(18, 18, 38);
            label3.ForeColor = Color.FromArgb(130, 130, 170);
            label3.Font = new Font("Segoe UI", 8.5f, FontStyle.Bold);
            lblInvoice.ForeColor = Color.FromArgb(255, 200, 0);
            lblInvoice.Font = new Font("Segoe UI", 9f, FontStyle.Bold);
            lblDateTime.ForeColor = Color.FromArgb(130, 130, 170);
            lblDateTime.Font = new Font("Segoe UI", 8.5f);

            cmbCategory.BackColor = Color.FromArgb(25, 25, 50);
            cmbCategory.ForeColor = Color.White;
            cmbCategory.FlatStyle = FlatStyle.Flat;
            StyleStaffBtn(btnInventory, "📦 Inventory", Color.FromArgb(0, 150, 130));

            lblCartBadge.ForeColor = Color.White;
            lblCartBadge.Font = new Font("Segoe UI", 9f, FontStyle.Bold);
            lblCartBadge.Cursor = Cursors.Hand;
            lblCartBadge.MouseEnter += (s, e) => lblCartBadge.ForeColor = Color.FromArgb(255, 200, 0);
            lblCartBadge.MouseLeave += (s, e) => lblCartBadge.ForeColor = Color.White;



            lblRecentSales.Text = "📋  RECENT SALES TODAY";
            lblRecentSales.ForeColor = Color.FromArgb(0, 200, 180);
            lblRecentSales.Font = new Font("Segoe UI", 10f, FontStyle.Bold);

            StyleDgv(dgvSales);



            if (dgvSales.Columns.Contains("colView"))
            {
                dgvSales.Columns["colView"].DefaultCellStyle.BackColor = Color.FromArgb(15, 90, 160);
                dgvSales.Columns["colView"].DefaultCellStyle.ForeColor = Color.White;
                dgvSales.Columns["colView"].DefaultCellStyle.SelectionBackColor = Color.FromArgb(30, 110, 190);
                dgvSales.Columns["colView"].DefaultCellStyle.Font = new Font("Segoe UI", 8.5f, FontStyle.Bold);
                dgvSales.Columns["colView"].Width = 70;
            }



            if (dgvSales.Columns.Contains("colVoid"))
            {
                dgvSales.Columns["colVoid"].DefaultCellStyle.BackColor = Color.FromArgb(160, 30, 50);
                dgvSales.Columns["colVoid"].DefaultCellStyle.ForeColor = Color.White;
                dgvSales.Columns["colVoid"].DefaultCellStyle.SelectionBackColor = Color.FromArgb(190, 50, 70);
                dgvSales.Columns["colVoid"].DefaultCellStyle.Font = new Font("Segoe UI", 8.5f, FontStyle.Bold);
                dgvSales.Columns["colVoid"].Width = 70;
            }



            if (dgvSales.Columns.Contains("Column6"))
                dgvSales.Columns["Column6"].Visible = false;

            lblShiftTotal.ForeColor = Color.FromArgb(255, 159, 67);
            lblShiftTotal.Font = new Font("Segoe UI Black", 9f, FontStyle.Bold);


            flpProducts.BackColor = Color.FromArgb(22, 22, 45);
            flpProducts.Padding = new Padding(8);
            lblProdCount.ForeColor = Color.SpringGreen;
            lblProdCount.Font = new Font("Segoe UI Black", 9f, FontStyle.Bold);


            cartPanel.BackColor = Color.FromArgb(14, 14, 30);
            cartPanel.Paint += (s, e) =>
            {
                using (var brush = new SolidBrush(Color.FromArgb(0, 200, 180)))
                    e.Graphics.FillRectangle(brush, 0, 0, 4, cartPanel.Height);
            };

            lblCartTitle.Text = "🛒  CURRENT CART";
            lblCartTitle.ForeColor = Color.FromArgb(0, 200, 180);
            lblCartTitle.Font = new Font("Segoe UI", 10f, FontStyle.Bold);
            lblCloseCart.ForeColor = Color.FromArgb(200, 80, 80);
            lblCloseCart.Cursor = Cursors.Hand;

            Font sumFont = new Font("Segoe UI", 9f, FontStyle.Bold);
            Color sumColor = Color.FromArgb(130, 130, 170);

            label1.ForeColor = sumColor; label1.Font = sumFont;
            label3.ForeColor = sumColor; label3.Font = sumFont;
            label5.ForeColor = sumColor; label5.Font = sumFont;
            label6.ForeColor = sumColor; label6.Font = sumFont;
            label7.ForeColor = sumColor; label7.Font = sumFont;
            label8.ForeColor = sumColor; label8.Font = sumFont;

            lblChange.ForeColor = Color.FromArgb(0, 230, 180);
            lblChange.Font = new Font("Segoe UI", 9f, FontStyle.Bold);
            lblTotal.ForeColor = Color.FromArgb(255, 200, 0);
            lblTotal.Font = new Font("Segoe UI", 10f, FontStyle.Bold);

            txtCashTendered.BackColor = Color.FromArgb(25, 25, 55);
            txtCashTendered.ForeColor = Color.White;
            txtCashTendered.BorderStyle = BorderStyle.FixedSingle;
            txtCashTendered.Font = new Font("Segoe UI", 10f, FontStyle.Bold);

            foreach (var rb in new[] { rbCash, rbGCash, rbCard })
            {
                rb.ForeColor = Color.White;
                rb.Font = new Font("Segoe UI", 9f);
                rb.BackColor = Color.Transparent;
            }

            StyleStaffBtn(btnbtnCheckout, "✔  CHECKOUT", Color.FromArgb(0, 180, 140));
            StyleStaffBtn(btnPrint, "🖨  PRINT", Color.FromArgb(70, 100, 140));
            StyleStaffBtn(btnClearCart, "✖  CLEAR CART", Color.FromArgb(180, 50, 50));


            inventoryPanelLeft.BackColor = Color.FromArgb(14, 14, 30);
            lblProductDetails.Text = "📦  PRODUCT DETAILS";
            lblProductDetails.ForeColor = Color.FromArgb(255, 105, 180);
            lblProductDetails.Font = new Font("Segoe UI", 10f, FontStyle.Bold);
            lblCloseInvLeft.ForeColor = Color.FromArgb(200, 80, 80);
            lblCloseInvLeft.Cursor = Cursors.Hand;
            picDetailImage.BackColor = Color.FromArgb(20, 20, 40);
            picDetailImage.BorderStyle = BorderStyle.FixedSingle;

            Color detailColor = Color.FromArgb(150, 150, 190);
            Font detailFont = new Font("Segoe UI", 9f);
            foreach (var lbl in new[] { lblDetailName, lblDetailBrand,
                                        lblDetailCat, lblDetailPrice, lblDetailStock })
            {
                lbl.ForeColor = detailColor;
                lbl.Font = detailFont;
            }


            inventoryPanel.BackColor = Color.FromArgb(14, 14, 30);
            lblInventoryTitle.Text = "📋  INVENTORY";
            lblInventoryTitle.ForeColor = Color.FromArgb(0, 200, 180);
            lblInventoryTitle.Font = new Font("Segoe UI", 10f, FontStyle.Bold);
            lblCloseInventory.ForeColor = Color.FromArgb(200, 80, 80);
            lblCloseInventory.Cursor = Cursors.Hand;
            StyleDgv(dgvInventory);
        }

        private void StyleDgv(DataGridView dgv)
        {
            dgv.BackgroundColor = Color.FromArgb(18, 18, 32);
            dgv.GridColor = Color.FromArgb(40, 40, 65);
            dgv.BorderStyle = BorderStyle.None;
            dgv.RowHeadersVisible = false;
            dgv.EnableHeadersVisualStyles = false;
            dgv.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgv.RowTemplate.Height = 30;

            dgv.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(20, 20, 50);
            dgv.ColumnHeadersDefaultCellStyle.ForeColor = Color.FromArgb(0, 200, 180);
            dgv.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 8.5f, FontStyle.Bold);
            dgv.ColumnHeadersDefaultCellStyle.SelectionBackColor = Color.FromArgb(20, 20, 50);

            dgv.DefaultCellStyle.BackColor = Color.FromArgb(25, 25, 45);
            dgv.DefaultCellStyle.ForeColor = Color.White;
            dgv.DefaultCellStyle.SelectionBackColor = Color.FromArgb(0, 130, 110);
            dgv.DefaultCellStyle.SelectionForeColor = Color.White;
            dgv.DefaultCellStyle.Font = new Font("Segoe UI", 9f);

            dgv.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(30, 30, 55);
            dgv.AlternatingRowsDefaultCellStyle.ForeColor = Color.White;
        }

        private void StyleStaffBtn(Button btn, string text, Color color)
        {
            btn.Text = text;
            btn.BackColor = color;
            btn.ForeColor = Color.White;
            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 0;
            btn.Font = new Font("Segoe UI", 9f, FontStyle.Bold);
            btn.Cursor = Cursors.Hand;
            btn.MouseEnter += (s, e) => btn.BackColor = ControlPaint.Light(color, 0.1f);
            btn.MouseLeave += (s, e) => btn.BackColor = color;
        }




        private void HideLeftPanelControls()
        {
            picDetailImage.Visible = false;
            lblDetailName.Visible = false;
            lblDetailBrand.Visible = false;
            lblDetailCat.Visible = false;
            lblDetailPrice.Visible = false;
            lblDetailStock.Visible = false;
        }

        private void GenerateInvoiceNumber()
        {
            Random rnd = new Random();
            lblInvoice.Text = "Invoice #" + rnd.Next(100000, 999999).ToString();
        }

        private void UpdateCartCount()
        {
            int total = 0;
            foreach (var item in cartItems) total += item.Quantity;
            lblCartBadge.Text = $"Cart ({total})";
        }

        private void UpdateShiftTotal()
        {
            lblShiftTotal.Text = $"Shift Total: ₱{_shiftTotal:N2}  |  Txns: {_shiftTxns}";
        }

        private void UpdateCartTotal()
        {
            decimal total = 0;
            foreach (var item in cartItems) total += item.Subtotal;
            _discountedTotal = 0;
            txtDiscount.Clear();

            lblTotal.Text = $"₱ {total:N2}";
            RecalcChange();
        }




        private void LoadCategoryFilter()
        {
            using (var conn = new SqlConnection(connStr))
            {
                string sql = "SELECT CategoryName FROM Categories ORDER BY CategoryName";
                var da = new SqlDataAdapter(sql, conn);
                DataTable dt = new DataTable();
                da.Fill(dt);

                cmbCategory.Items.Clear();
                cmbCategory.Items.Add("All");
                foreach (DataRow row in dt.Rows)
                    cmbCategory.Items.Add(row["CategoryName"].ToString());
                cmbCategory.SelectedIndex = 0;
            }
        }





        private void LoadProductCards(string search = null, string category = "All")
        {
            flpProducts.Controls.Clear();
            flpProducts.SuspendLayout();
            int count = 0;

            using (var conn = new SqlConnection(connStr))
            {
                string sql = @"SELECT p.ProductID, p.Brand, p.Name, p.Price,
                                      p.ProductImageData, c.CategoryName,
                                      p.StockQuantity
                               FROM Products p
                               JOIN Categories c ON p.CategoryID = c.CategoryID
                               WHERE p.StockQuantity > 0
                                 AND (@search IS NULL OR p.Name LIKE '%'+@search+'%')
                                 AND (@cat = 'All' OR c.CategoryName = @cat)";

                var cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@search", (object)search ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@cat", category);
                conn.Open();
                var rdr = cmd.ExecuteReader();

                while (rdr.Read())
                {
                    var card = new ProductCard();
                    card.Margin = new Padding(10);
                    byte[] img = rdr.IsDBNull(4) ? null : (byte[])rdr[4];
                    int stock = rdr.GetInt32(6);
                    int pid = rdr.GetInt32(0);
                    string name = rdr.GetString(2);
                    string brand = rdr.GetString(1);
                    decimal price = rdr.GetDecimal(3);


                    card.SetData(pid, brand, name, price, img, rdr.GetString(5));
                    if (stock <= 5)
                        card.SetStockBadge(stock);


                    card.AddToCartClicked += (s, _) => AddToCart(pid, name, brand, price, stock);
                    card.ViewClicked += (s, _) => ShowProductDetails(pid);
                    flpProducts.Controls.Add(card);
                    count++;
                }
            }

            lblProdCount.Text = $"Total Products: {count}";
            lblProdCount.ForeColor = count == 0 ? Color.OrangeRed : Color.SpringGreen;
            flpProducts.ResumeLayout();
        }

        private void LoadRecentSales()
        {
            dgvSales.Rows.Clear();

            using (var conn = new SqlConnection(connStr))
            {
                string sql = @"SELECT TransactionID, CustomerName, TotalAmount,
                                      PaymentMethod, TransactionTime
                               FROM Transactions
                               WHERE CAST(TransactionTime AS DATE) = CAST(GETDATE() AS DATE)
                               ORDER BY TransactionTime DESC";

                var da = new SqlDataAdapter(sql, conn);
                DataTable dt = new DataTable();
                da.Fill(dt);

                _shiftTotal = 0;
                _shiftTxns = dt.Rows.Count;

                foreach (DataRow row in dt.Rows)
                {
                    decimal amt = Convert.ToDecimal(row["TotalAmount"]);
                    _shiftTotal += amt;

                    dgvSales.Rows.Add(
                        row["TransactionID"],                                              
                        row["CustomerName"],                                               
                        $"₱ {amt:N2}",                                                    
                        row["PaymentMethod"],                                               
                        Convert.ToDateTime(row["TransactionTime"]).ToString("h:mm tt"),   
                        "",                                                                 
                        "👁 View",                                                          
                        "✖ Void"                                                            
                    );
                }

                UpdateShiftTotal();
            }
        }

        private void LoadInventory()
        {
            using (var conn = new SqlConnection(connStr))
            {
                string sql = @"SELECT p.PartNumber AS [Part #], p.Name AS [Product Name],
                                      p.Brand, c.CategoryName AS [Category],
                                      p.Price AS [Price], p.StockQuantity AS [Stock]
                               FROM Products p
                               JOIN Categories c ON p.CategoryID = c.CategoryID
                               ORDER BY p.StockQuantity ASC";

                var da = new SqlDataAdapter(sql, conn);
                DataTable dt = new DataTable();
                da.Fill(dt);
                dgvInventory.DataSource = dt;
                dgvInventory.ReadOnly = true;
                dgvInventory.AllowUserToAddRows = false;
                dgvInventory.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

                if (dgvInventory.Columns.Contains("Stock"))
                {
                    dgvInventory.Columns["Stock"].AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
                    dgvInventory.Columns["Stock"].Width = 70;
                }

                ApplyInventoryColors();
                dgvInventory.SelectionChanged -= OnInventorySelectionChanged;
                dgvInventory.SelectionChanged += OnInventorySelectionChanged;

                lblOutOfStock.ForeColor = Color.Red; lblOutOfStock.Text = "🔴 Out of Stock";
                lblLowStock.ForeColor = Color.OrangeRed; lblLowStock.Text = "🟠 Low Stock (<5)";
                lblInStock.ForeColor = Color.LightGreen; lblInStock.Text = "🟢 In Stock";
            }
        }

        private void ApplyInventoryColors()
        {
            foreach (DataGridViewRow row in dgvInventory.Rows)
            {
                if (row.IsNewRow) continue;
                int stock = Convert.ToInt32(row.Cells["Stock"].Value);
                Color bg, fg;
                if (stock == 0) { bg = Color.FromArgb(100, 20, 20); fg = Color.Red; }
                else if (stock < 5) { bg = Color.FromArgb(80, 40, 20); fg = Color.OrangeRed; }
                else { bg = Color.FromArgb(20, 60, 20); fg = Color.LightGreen; }
                row.DefaultCellStyle.BackColor = bg;
                row.DefaultCellStyle.ForeColor = fg;
                row.DefaultCellStyle.SelectionBackColor = bg;
                row.DefaultCellStyle.SelectionForeColor = fg;
            }
        }

        private void OnInventorySelectionChanged(object s, EventArgs e) => ApplyInventoryColors();



        private void AddToCart(int pid, string name, string brand, decimal price, int stock)
        {
            var existing = cartItems.Find(c => c.ProductID == pid);
            if (existing != null)
            {
                if (existing.Quantity >= stock)
                {
                    MessageBox.Show($"Only {stock} units available!", "Stock Limit",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                existing.Quantity++;
            }
            else
            {
                cartItems.Add(new CartItem
                {
                    ProductID = pid,
                    Name = name,
                    Brand = brand,
                    UnitPrice = price,
                    Quantity = 1
                });
            }

            UpdateCartCount();
            RefreshCartPanel();

            if (cartPanel.Width == 0)
            {
                cartPanel.Width = 461;
                cartPanel.Visible = true;
            }
        }

        private void RefreshCartPanel()
        {
            flpCartItems.Controls.Clear();
            flpCartItems.SuspendLayout();

            foreach (var item in cartItems)
            {
                Panel row = new Panel
                {
                    Width = flpCartItems.Width - 20,
                    Height = 75,
                    BackColor = Color.FromArgb(40, 40, 60),
                    Margin = new Padding(0, 0, 0, 5)
                };

                Label lblN = new Label
                {
                    Text = item.Name,
                    ForeColor = Color.White,
                    Font = new Font("Segoe UI", 9f, FontStyle.Bold),
                    Location = new Point(8, 5),
                    AutoSize = true
                };
                Label lblB = new Label
                {
                    Text = item.Brand,
                    ForeColor = Color.LightSteelBlue,
                    Font = new Font("Segoe UI", 8f),
                    Location = new Point(8, 23),
                    AutoSize = true
                };
                Label lblS = new Label
                {
                    Text = $"₱ {item.Subtotal:N2}",
                    ForeColor = Color.SpringGreen,
                    Font = new Font("Segoe UI", 8.5f, FontStyle.Bold),
                    Location = new Point(8, 42),
                    AutoSize = true
                };

                Button bMinus = MakeQtyBtn("-", row.Width - 120, 25, Color.FromArgb(60, 60, 80));
                Label lblQty = new Label
                {
                    Text = item.Quantity.ToString(),
                    ForeColor = Color.White,
                    Font = new Font("Segoe UI", 9f, FontStyle.Bold),
                    Size = new Size(28, 24),
                    Location = new Point(row.Width - 88, 28),
                    TextAlign = ContentAlignment.MiddleCenter
                };
                Button bPlus = MakeQtyBtn("+", row.Width - 58, 25, Color.FromArgb(0, 150, 136));
                Button bRemove = MakeQtyBtn("🗑", row.Width - 28, 25, Color.FromArgb(180, 50, 50));

                var cap = item;
                bPlus.Click += (s, e) => { cap.Quantity++; UpdateCartCount(); RefreshCartPanel(); };
                bMinus.Click += (s, e) =>
                {
                    if (cap.Quantity > 1) cap.Quantity--;
                    else cartItems.Remove(cap);
                    UpdateCartCount(); RefreshCartPanel();
                };
                bRemove.Click += (s, e) => { cartItems.Remove(cap); UpdateCartCount(); RefreshCartPanel(); };

                row.Controls.AddRange(new Control[] { lblN, lblB, lblS, bMinus, lblQty, bPlus, bRemove });
                flpCartItems.Controls.Add(row);
            }

            flpCartItems.ResumeLayout();
            UpdateCartTotal();
        }

        private Button MakeQtyBtn(string text, int x, int y, Color color)
        {
            var btn = new Button
            {
                Text = text,
                Size = new Size(28, 24),
                Location = new Point(x, y),
                BackColor = color,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 10f, FontStyle.Bold)
            };
            btn.FlatAppearance.BorderColor = color;
            return btn;
        }


        private void ShowProductDetails(int productId)
        {
            using (var conn = new SqlConnection(connStr))
            {
                conn.Open();
                string sql = @"SELECT p.Name, p.Brand, p.Price, p.StockQuantity,
                                      c.CategoryName, p.ProductImageData
                               FROM Products p
                               JOIN Categories c ON p.CategoryID = c.CategoryID
                               WHERE p.ProductID = @id";
                var cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@id", productId);
                var rdr = cmd.ExecuteReader();

                if (rdr.Read())
                {
                    lblDetailName.Text = "Name:      " + rdr["Name"];
                    lblDetailBrand.Text = "Brand:     " + rdr["Brand"];
                    lblDetailCat.Text = "Category:  " + rdr["CategoryName"];
                    lblDetailPrice.Text = "Price:     ₱ " +
                        Convert.ToDecimal(rdr["Price"]).ToString("N2");
                    lblDetailStock.Text = "In Stock:  " + rdr["StockQuantity"] + " units";

                    if (!rdr.IsDBNull(5))
                    {
                        byte[] img = (byte[])rdr[5];
                        using (var ms = new MemoryStream(img))
                            picDetailImage.Image = Image.FromStream(ms);
                        picDetailImage.SizeMode = PictureBoxSizeMode.Zoom;
                    }
                    else picDetailImage.Image = null;

                    HideLeftPanelControls();
                    picDetailImage.Visible = lblDetailName.Visible = lblDetailBrand.Visible =
                        lblDetailCat.Visible = lblDetailPrice.Visible = lblDetailStock.Visible = true;

                    inventoryPanelLeft.Width = 368;
                    inventoryPanelLeft.Visible = true;
                    currentPanelMode = PanelMode.ProductDetail;
                }
            }
        }


        private void ShowTransactionDetails(int txnID)
        {
            var sb = new StringBuilder();
            using (var conn = new SqlConnection(connStr))
            {
                conn.Open();

                
                string hSql = @"SELECT CustomerName, TotalAmount, PaymentMethod, TransactionTime
                                FROM Transactions WHERE TransactionID=@id";
                var hCmd = new SqlCommand(hSql, conn);
                hCmd.Parameters.AddWithValue("@id", txnID);
                var rdr = hCmd.ExecuteReader();
                if (rdr.Read())
                {
                    sb.AppendLine($"Transaction : #{txnID}");
                    sb.AppendLine($"Customer    : {rdr["CustomerName"]}");
                    sb.AppendLine($"Date        : {Convert.ToDateTime(rdr["TransactionTime"]):MM/dd/yyyy h:mm tt}");
                    sb.AppendLine($"Payment     : {rdr["PaymentMethod"]}");
                    sb.AppendLine("──────────────────────────────");
                }
                rdr.Close();

                
                string dSql = @"SELECT p.Name, od.Quantity, od.Subtotal
                                FROM OrderDetails od
                                JOIN Products p ON od.ProductID = p.ProductID
                                WHERE od.OrderID = @id";
                var dCmd = new SqlCommand(dSql, conn);
                dCmd.Parameters.AddWithValue("@id", txnID);
                var drdr = dCmd.ExecuteReader();
                decimal total = 0;
                while (drdr.Read())
                {
                    decimal sub = Convert.ToDecimal(drdr["Subtotal"]);
                    sb.AppendLine($"{drdr["Name"]} x{drdr["Quantity"]}   ₱{sub:N2}");
                    total += sub;
                }
                drdr.Close();

                sb.AppendLine("──────────────────────────────");
                sb.AppendLine($"TOTAL : ₱{total:N2}");
            }

            MessageBox.Show(sb.ToString(), $"Order Details — TXN #{txnID}",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void VoidTransaction(int txnID)
        {
            using (var conn = new SqlConnection(connStr))
            {
                conn.Open();
                var sqlTx = conn.BeginTransaction();
                try
                {
                    string restore = @"UPDATE Products
                                       SET StockQuantity = StockQuantity + od.Quantity
                                       FROM Products p
                                       JOIN OrderDetails od ON p.ProductID = od.ProductID
                                       WHERE od.OrderID = @id";
                    var r = new SqlCommand(restore, conn, sqlTx);
                    r.Parameters.AddWithValue("@id", txnID);
                    r.ExecuteNonQuery();

                    var d1 = new SqlCommand(
                        "DELETE FROM OrderDetails WHERE OrderID=@id", conn, sqlTx);
                    d1.Parameters.AddWithValue("@id", txnID);
                    d1.ExecuteNonQuery();

                    var d2 = new SqlCommand(
                        "DELETE FROM Transactions WHERE TransactionID=@id", conn, sqlTx);
                    d2.Parameters.AddWithValue("@id", txnID);
                    d2.ExecuteNonQuery();

                    sqlTx.Commit();
                    MessageBox.Show($"Transaction #{txnID} voided successfully.",
                        "Voided", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    sqlTx.Rollback();
                    MessageBox.Show("Void failed: " + ex.Message, "Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }






        private void btnbtnCheckout_Click(object sender, EventArgs e)
        {
            if (cartItems.Count == 0)
            {
                MessageBox.Show("Cart is empty!", "RevShopDB",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            decimal total = _discountedTotal > 0 ? _discountedTotal : 0;
            if (total == 0)
                foreach (var item in cartItems) total += item.Subtotal;

            string pay = rbGCash.Checked ? "GCash" : rbCard.Checked ? "Card" : "Cash";

            decimal change = 0;
            if (pay == "Cash")
            {
                if (!decimal.TryParse(txtCashTendered.Text, out decimal cash) || cash < total)
                {
                    MessageBox.Show("Insufficient cash amount!", "Payment Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
                change = cash - total;
            }

            string customer = string.IsNullOrWhiteSpace(txtCustomerName.Text)
                ? "Walk-in Customer" : txtCustomerName.Text.Trim();

            using (var conn = new SqlConnection(connStr))
            {
                conn.Open();
                var sqlTx = conn.BeginTransaction();
                try
                {
                    string ins = @"INSERT INTO Transactions
                                   (CustomerName,TotalAmount,TransactionTime,PaymentMethod)
                                   VALUES(@c,@t,@dt,@p); SELECT SCOPE_IDENTITY();";
                    var cmd = new SqlCommand(ins, conn, sqlTx);
                    cmd.Parameters.AddWithValue("@c", customer);
                    cmd.Parameters.AddWithValue("@t", total);
                    cmd.Parameters.AddWithValue("@dt", DateTime.Now);
                    cmd.Parameters.AddWithValue("@p", pay);
                    int txnID = Convert.ToInt32(cmd.ExecuteScalar());

                    foreach (var item in cartItems)
                    {
                        var cd = new SqlCommand(
                            "INSERT INTO OrderDetails(OrderID,ProductID,Quantity,Subtotal) VALUES(@o,@p,@q,@s)",
                            conn, sqlTx);
                        cd.Parameters.AddWithValue("@o", txnID);
                        cd.Parameters.AddWithValue("@p", item.ProductID);
                        cd.Parameters.AddWithValue("@q", item.Quantity);
                        cd.Parameters.AddWithValue("@s", item.Subtotal);
                        cd.ExecuteNonQuery();

                        var cs = new SqlCommand(
                            "UPDATE Products SET StockQuantity=StockQuantity-@q WHERE ProductID=@p",
                            conn, sqlTx);
                        cs.Parameters.AddWithValue("@q", item.Quantity);
                        cs.Parameters.AddWithValue("@p", item.ProductID);
                        cs.ExecuteNonQuery();
                    }

                    sqlTx.Commit();


                    _lastTxnID = txnID;
                    _lastTotal = total;
                    _lastChange = change;
                    _lastPayment = pay;
                    _lastCustomer = customer;
                    _lastCartItems = new List<CartItem>(cartItems);

                    _shiftTotal += total;
                    _shiftTxns++;
                    UpdateShiftTotal();

                    OpenReceiptForm();

                    cartItems.Clear();
                    UpdateCartCount();
                    RefreshCartPanel();
                    cartPanel.Width = 0;
                    cartPanel.Visible = false;
                    txtCashTendered.Clear();
                    txtCustomerName.Clear();
                    txtDiscount.Clear();
                    GenerateInvoiceNumber();
                    LoadRecentSales();
                    LoadProductCards();
                }
                catch (Exception ex)
                {
                    sqlTx.Rollback();
                    MessageBox.Show("Error: " + ex.Message, "Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }



        private void OpenReceiptForm()
        {
            var receiptItems = new List<ReceiptForm.CartItem>();
            foreach (var i in _lastCartItems)
                receiptItems.Add(new ReceiptForm.CartItem
                {
                    Name = i.Name,
                    Brand = i.Brand,
                    Quantity = i.Quantity,
                    UnitPrice = i.UnitPrice
                });

            var rf = new ReceiptForm(
                _lastTxnID, _username, _lastCustomer,
                _lastPayment, _lastTotal, _lastChange, receiptItems);
            rf.ShowDialog();
        }

        private void btnClearCart_Click(object sender, EventArgs e)
        {
            if (cartItems.Count == 0) return;
            if (MessageBox.Show("Clear the cart?", "RevShopDB",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                cartItems.Clear();
                UpdateCartCount();
                RefreshCartPanel();
                txtCashTendered.Clear();
                GenerateInvoiceNumber();
            }
        }

        private void btnApplyDiscount_Click(object sender, EventArgs e)
        {
            string input = txtDiscount.Text.Trim();
            if (string.IsNullOrEmpty(input)) return;

            decimal original = 0;
            foreach (var item in cartItems) original += item.Subtotal;

            if (input.EndsWith("%") &&
                decimal.TryParse(input.TrimEnd('%'), out decimal pct) &&
                pct > 0 && pct < 100)
            {
                _discountedTotal = original - (original * pct / 100);
                lblTotal.Text = $"₱ {_discountedTotal:N2}";

                RecalcChange();
                MessageBox.Show($"{pct}% discount applied! Saved ₱{(original - _discountedTotal):N2}",
                    "Discount Applied", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                MessageBox.Show("Enter a valid percentage e.g. 10%",
                    "Invalid", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void RecalcChange()
        {

            decimal total = _discountedTotal > 0 ? _discountedTotal : 0;
            if (total == 0)
                foreach (var item in cartItems) total += item.Subtotal;

            if (decimal.TryParse(txtCashTendered.Text, out decimal cash))
            {
                decimal change = cash - total;
                lblChange.Text = $"₱ {(change >= 0 ? change : 0):N2}";
                lblChange.ForeColor = change >= 0
                    ? Color.FromArgb(0, 230, 180) : Color.OrangeRed;
            }
            else
            {
                lblChange.Text = "₱ 0.00";
                lblChange.ForeColor = Color.FromArgb(0, 230, 180);
            }
        }




        private void btnExportCSV_Click(object sender, EventArgs e)
        {
            using (var sfd = new SaveFileDialog())
            {
                sfd.Filter = "CSV Files|*.csv";
                sfd.FileName = $"SalesReport_{DateTime.Now:yyyyMMdd}";
                if (sfd.ShowDialog() != DialogResult.OK) return;

                var sb = new StringBuilder();
                sb.AppendLine("TxnID,Customer,Amount,Payment,Time");

                using (var conn = new SqlConnection(connStr))
                {
                    string sql = @"SELECT TransactionID, CustomerName, TotalAmount,
                                          PaymentMethod, TransactionTime
                                   FROM Transactions
                                   WHERE CAST(TransactionTime AS DATE) = CAST(GETDATE() AS DATE)
                                   ORDER BY TransactionTime DESC";
                    var da = new SqlDataAdapter(sql, conn);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    foreach (DataRow row in dt.Rows)
                        sb.AppendLine(
                            $"{row["TransactionID"]}," +
                            $"\"{row["CustomerName"]}\"," +
                            $"{row["TotalAmount"]}," +
                            $"{row["PaymentMethod"]}," +
                            $"{Convert.ToDateTime(row["TransactionTime"]):MM/dd/yyyy h:mm tt}");
                }

                File.WriteAllText(sfd.FileName, sb.ToString());
                MessageBox.Show("Exported successfully!", "Export CSV",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }



        private void txtTxnSearch_TextChanged(object sender, EventArgs e)
        {
            string q = txtTxnSearch.Text.ToLower().Trim();
            foreach (DataGridViewRow row in dgvSales.Rows)
            {
                if (row.IsNewRow) continue;
                bool match = false;
                foreach (DataGridViewCell cell in row.Cells)
                {
                    if (cell.Value != null &&
                        cell.Value.ToString().ToLower().Contains(q))
                    { match = true; break; }
                }
                row.Visible = match;
            }
        }




        private void txtCashTendered_TextChanged(object sender, EventArgs e) => RecalcChange();

        private void txtSearch_TextChanged(object sender, EventArgs e)
            => LoadProductCards(search: txtSearch.Text, category: cmbCategory.Text ?? "All");

        private void cmbCategory_SelectedIndexChanged(object sender, EventArgs e)
            => LoadProductCards(category: cmbCategory.Text ?? "All");

        private void timer1_Tick(object sender, EventArgs e)
            => lblDateTime.Text = DateTime.Now.ToString("MM/dd/yyyy hh:mm tt");

        private void lblCartCount_Click(object sender, EventArgs e) => ToggleCart();


        private void ToggleCart()
        {
            if (cartPanel.Width == 0)
            {
                cartPanel.Width = 461;
                cartPanel.Visible = true;
                RefreshCartPanel();
            }
            else
            {
                cartPanel.Width = 0;
                cartPanel.Visible = false;
            }
        }


        private void lblCloseCart_Click(object sender, EventArgs e)
        {
            cartPanel.Width = 0;
            cartPanel.Visible = false;
        }


        private void btnInventory_Click(object sender, EventArgs e)
        {
            if (currentPanelMode == PanelMode.Inventory)
            {
                inventoryPanel.Height = 0;
                inventoryPanel.Visible = false;
                currentPanelMode = PanelMode.None;
                return;
            }
            LoadInventory();
            inventoryPanel.Height = 360;
            inventoryPanel.Visible = true;
            currentPanelMode = PanelMode.Inventory;
        }

        private void lblCloseInventory_Click(object sender, EventArgs e)
        {
            inventoryPanel.Height = 0;
            inventoryPanel.Visible = false;
            currentPanelMode = PanelMode.None;
        }

        private void lblCloseInvLeft_Click(object sender, EventArgs e)
        {
            inventoryPanelLeft.Width = 0;
            inventoryPanelLeft.Visible = false;
            picDetailImage.Image = null;
            currentPanelMode = PanelMode.None;
        }

        private void picClose_Click(object sender, EventArgs e)
        {
            new LoginForm().Show();
            this.Dispose();
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Log out?", "RevShopDB",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                new LoginForm().Show();
                this.Close();
            }
        }




        private void dgvSales_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;


            if (dgvSales.Columns[e.ColumnIndex].Name == "colView")
            {
                var cell = dgvSales.Rows[e.RowIndex].Cells["Column1"].Value;
                if (cell == null) return;
                ShowTransactionDetails(Convert.ToInt32(cell));
            }


            if (dgvSales.Columns[e.ColumnIndex].Name == "colVoid")
            {
                var cell = dgvSales.Rows[e.RowIndex].Cells["Column1"].Value;
                if (cell == null) return;
                int txnID = Convert.ToInt32(cell);

                if (MessageBox.Show($"Void transaction #{txnID}?\nThis will restore stock.",
                    "Confirm Void", MessageBoxButtons.YesNo, MessageBoxIcon.Warning)
                    == DialogResult.Yes)
                {
                    VoidTransaction(txnID);
                    LoadRecentSales();
                    LoadProductCards();
                }
            }
        }

        private void dgvSales_CellPainting(object sender, DataGridViewCellPaintingEventArgs e)
        {
            if (e.RowIndex < 0) return;

            bool isView = dgvSales.Columns[e.ColumnIndex].Name == "colView";
            bool isVoid = dgvSales.Columns[e.ColumnIndex].Name == "colVoid";

            if (!isView && !isVoid) return;

            
            Color borderColor = isView ? Color.FromArgb(0, 150, 200) : Color.FromArgb(200, 50, 50);
            Color textColor = isView ? Color.FromArgb(0, 180, 220) : Color.FromArgb(220, 70, 70);
            string btnText = isView ? "View" : "Void";


            Color rowBg = e.RowIndex % 2 == 0
                ? Color.FromArgb(25, 25, 45)
                : Color.FromArgb(30, 30, 55);

            e.Paint(e.ClipBounds, DataGridViewPaintParts.Background);


            using (var bgBrush = new SolidBrush(rowBg))
                e.Graphics.FillRectangle(bgBrush, e.CellBounds);


            var btnRect = new Rectangle(
                e.CellBounds.X + 6,
                e.CellBounds.Y + 5,
                e.CellBounds.Width - 12,
                e.CellBounds.Height - 10);


            using (var fillBrush = new SolidBrush(Color.FromArgb(20, 20, 40)))
                e.Graphics.FillRectangle(fillBrush, btnRect);


            using (var pen = new Pen(borderColor, 1.5f))
                e.Graphics.DrawRectangle(pen, btnRect);


            using (var sf = new StringFormat
            { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center })
            using (var textBrush = new SolidBrush(textColor))
                e.Graphics.DrawString(
                    btnText,
                    new Font("Segoe UI", 8.5f, FontStyle.Bold),
                    textBrush,
                    btnRect,
                    sf);

            e.Handled = true;
        }

        private void btnPrint_Click(object sender, EventArgs e)
        {
            if (_lastTxnID == 0)
            {
                MessageBox.Show("No recent order to print. Please checkout first.",
                    "No Receipt", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            OpenReceiptForm();
        }
    }
}