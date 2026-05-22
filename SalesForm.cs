using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.IO;
using System.Text;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;

namespace RevShopDB_1
{
    public partial class SalesForm : Form
    {
        string connStr = "Data Source=LAPTOP-0FJQBHUB\\SQLEXPRESS;" +
                         "Initial Catalog=RevShopDB;Integrated Security=True;" +
                         "TrustServerCertificate=True;";

        private class CartItem
        {
            public int ProductID { get; set; }
            public string Name { get; set; }
            public string Brand { get; set; }
            public decimal Price { get; set; }
            public int Quantity { get; set; }
            public int StockAvailable { get; set; }
            public decimal Subtotal => Price * Quantity;
        }

        private List<CartItem> cartItems = new List<CartItem>();
        private List<CartItem> _lastCartItems = new List<CartItem>();

        private int _lastTxnID = 0;
        private decimal _lastTotal = 0;
        private decimal _lastChange = 0;
        private string _lastPayment = "";
        private string _lastCustomer = "";

        private decimal _shiftTotal = 0;
        private int _shiftTxns = 0;

        private int _viewingProductId = 0;
        private bool _rightPanelOpen = true;
        private int _rightPanelWidth = 501;


        public SalesForm()
        {
            InitializeComponent();
        }

        private void SalesForm_Load(object sender, EventArgs e)
        {
            StyleSalesForm();
            LoadCategories();
            LoadProductCards();
            LoadRecentSales();
            GenerateInvoiceNumber();
            UpdateOrderID();

            dgvRecentSales1.CellClick -= dgvRecentSales1_CellClick;
            dgvRecentSales1.CellClick += dgvRecentSales1_CellClick;
            dgvRecentSales1.CellPainting -= dgvRecentSales1_CellPainting;
            dgvRecentSales1.CellPainting += dgvRecentSales1_CellPainting;

            rbCash.CheckedChanged += (s, ev) => CalculateTotal();
            rbGCash.CheckedChanged += (s, ev) => CalculateTotal();
            rbCard.CheckedChanged += (s, ev) => CalculateTotal();

            lblCloseDetail.Click += (s, ev) => CloseProductDetail();
            btnDetailAddCart.Click += (s, ev) =>
            {
                if (_viewingProductId > 0)
                    AddToCartFromDetail(_viewingProductId);
            };

            lblCloseOrder.Click += ToggleRightPanel;
            lblCloseOrder.Text = "◀";
            lblCloseOrder.Font = new Font("Segoe UI", 9f, FontStyle.Bold);
            lblCloseOrder.ForeColor = Color.FromArgb(0, 200, 180);
            lblCloseOrder.Cursor = Cursors.Hand;
        }



        private void ToggleRightPanel(object sender, EventArgs e)
        {
            if (_rightPanelOpen)
            {
                _rightPanelWidth = panelRight.Width;
                panelRight.Width = 28;
                orderPanel.Visible = false;
                lblCloseOrder.Text = "▶";
                _rightPanelOpen = false;
            }
            else
            {
                OpenRightPanel();
            }
        }


        private void OpenRightPanel()
        {
            if (!_rightPanelOpen)
            {
                panelRight.Width = _rightPanelWidth;
                orderPanel.Visible = true;
                lblCloseOrder.Text = "◀";
                _rightPanelOpen = true;
            }
        }


        private void StyleSalesForm()
        {
            this.BackColor = Color.FromArgb(14, 14, 30);

            panelTop.BackColor = Color.FromArgb(12, 12, 28);
            panelTop.Paint += (s, e) =>
            {
                using (var pen = new Pen(Color.FromArgb(40, 40, 80), 1))
                    e.Graphics.DrawLine(pen, 0, panelTop.Height - 1,
                                        panelTop.Width, panelTop.Height - 1);
            };

            lblInvoiceNumber.ForeColor = Color.FromArgb(255, 200, 0);
            lblInvoiceNumber.Font = new Font("Segoe UI", 9f, FontStyle.Bold);
            labelCategory.ForeColor = Color.FromArgb(130, 130, 170);
            cmbCategory.BackColor = Color.FromArgb(25, 25, 50);
            cmbCategory.ForeColor = Color.White;
            cmbCategory.FlatStyle = FlatStyle.Flat;
            StyleSalesBtn(btnRefresh, "🔄 Refresh", Color.FromArgb(0, 150, 130));

            labelProductList.Text = "📦  PRODUCT LIST";
            labelProductList.ForeColor = Color.FromArgb(255, 105, 180);
            labelProductList.Font = new Font("Segoe UI", 10f, FontStyle.Bold);
            lblTotalProductCard.ForeColor = Color.SpringGreen;
            lblTotalProductCard.Font = new Font("Segoe UI Black", 9f, FontStyle.Bold);
            flpProducts.BackColor = Color.FromArgb(18, 18, 35);
            flpProducts.Padding = new Padding(8);

            labelRecentsalestoday.Text = "📋  RECENT SALES TODAY";
            labelRecentsalestoday.ForeColor = Color.FromArgb(0, 200, 180);
            labelRecentsalestoday.Font = new Font("Segoe UI", 10f, FontStyle.Bold);

            StyleDgv(dgvRecentSales1);

            foreach (var n in new[]
                { "colTxnID","colCustomer","colAmount","colPayment","colTime","colView","colVoid" })
            {
                if (!dgvRecentSales1.Columns.Contains(n)) continue;
                dgvRecentSales1.Columns[n].Visible = true;
                if (n == "colView" || n == "colVoid")
                    dgvRecentSales1.Columns[n].Width = 65;
            }

            panelRight.BackColor = Color.FromArgb(8, 8, 24);
            panelRight.Paint += (s, e) =>
            {
                using (var brush = new SolidBrush(Color.FromArgb(0, 200, 180)))
                    e.Graphics.FillRectangle(brush, 0, 0, 3, panelRight.Height);
            };

            productDetailPanel.BackColor = Color.FromArgb(12, 12, 28);
            productDetailPanel.Paint += (s, e) =>
            {
                using (var pen = new Pen(Color.FromArgb(83, 74, 183), 3))
                    e.Graphics.DrawLine(pen, 0, productDetailPanel.Height - 1,
                        productDetailPanel.Width, productDetailPanel.Height - 1);
            };

            lblDetailTitle.Text = "📦  Product Details";
            lblDetailTitle.ForeColor = Color.FromArgb(133, 183, 235);
            lblDetailTitle.Font = new Font("Segoe UI", 10f, FontStyle.Bold);
            lblCloseDetail.ForeColor = Color.OrangeRed;
            lblCloseDetail.Font = new Font("Segoe UI", 12f, FontStyle.Bold);
            lblCloseDetail.Cursor = Cursors.Hand;
            picDetailImage.BackColor = Color.FromArgb(20, 20, 40);
            picDetailImage.BorderStyle = BorderStyle.None;
            picDetailImage.SizeMode = PictureBoxSizeMode.Zoom;

            Color detColor = Color.FromArgb(150, 150, 200);
            Font detFont = new Font("Segoe UI", 9f);
            foreach (var lbl in new[] { lblDetailName, lblDetailBrand,
                                        lblDetailPrice, lblDetailStock })
            { lbl.ForeColor = detColor; lbl.Font = detFont; }

            StyleSalesBtn(btnDetailAddCart, "🛒  Add to Cart", Color.FromArgb(83, 74, 183));

            orderPanel.BackColor = Color.FromArgb(8, 8, 24);
            lblOrderTitle.Text = "🛒  CURRENT ORDER";
            lblOrderTitle.ForeColor = Color.FromArgb(0, 200, 180);
            lblOrderTitle.Font = new Font("Segoe UI", 10f, FontStyle.Bold);
            lblOrderID.ForeColor = Color.FromArgb(130, 130, 170);
            lblOrderID.Font = new Font("Segoe UI", 8.5f);
            flpCartItems.BackColor = Color.FromArgb(12, 12, 28);
            flpCartItems.AutoScroll = true;

            Color lc = Color.FromArgb(106, 106, 154);
            Font lf = new Font("Segoe UI", 9f, FontStyle.Bold);
            lblCustomerName.ForeColor = lc; lblCustomerName.Font = lf;
            lblPayment.ForeColor = lc; lblPayment.Font = lf;
            labelCash.ForeColor = lc; labelCash.Font = lf;
            lblDiscount.ForeColor = lc; lblDiscount.Font = lf;

            txtCustomerName.BackColor = Color.FromArgb(20, 20, 40);
            txtCustomerName.ForeColor = Color.White;
            txtCustomerName.BorderStyle = BorderStyle.FixedSingle;
            txtCustomerName.Font = new Font("Segoe UI", 9f);

            foreach (var rb in new[] { rbCash, rbGCash, rbCard })
            {
                rb.ForeColor = Color.White;
                rb.Font = new Font("Segoe UI", 9f);
                rb.BackColor = Color.Transparent;
            }

            textCash.BackColor = Color.FromArgb(20, 20, 40);
            textCash.ForeColor = Color.White;
            textCash.BorderStyle = BorderStyle.FixedSingle;
            textCash.Font = new Font("Segoe UI", 9f);
            txtDiscount.BackColor = Color.FromArgb(20, 20, 40);
            txtDiscount.ForeColor = Color.White;
            txtDiscount.BorderStyle = BorderStyle.FixedSingle;
            txtDiscount.Font = new Font("Segoe UI", 9f);

            Font sf = new Font("Segoe UI", 9f, FontStyle.Bold);
            Color sc = Color.FromArgb(130, 130, 170);


            lblNameSubtotal.ForeColor = sc; lblNameSubtotal.Font = sf;
            lblNameTotal.ForeColor = sc; lblNameTotal.Font = sf;
            lblNameChange.ForeColor = sc; lblNameChange.Font = sf;


            lblSubtotal.ForeColor = Color.White;
            lblSubtotal.Font = sf;
            lblTotal.ForeColor = Color.FromArgb(255, 200, 0);
            lblTotal.Font = new Font("Segoe UI", 11f, FontStyle.Bold);
            lblChange.ForeColor = Color.FromArgb(0, 230, 180);
            lblChange.Font = sf;

            StyleSalesBtn(btnPay, "✔  PAY NOW", Color.FromArgb(0, 180, 140));
            StyleSalesBtn(btnRemoveItem, "✖  REMOVE ITEM", Color.FromArgb(200, 40, 60));
            StyleSalesBtn(btnClear, "🗑  CLEAR", Color.FromArgb(200, 120, 0));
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

        private void StyleSalesBtn(Button btn, string text, Color color)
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


        private void LoadCategories()
        {
            using (var conn = new SqlConnection(connStr))
            {
                conn.Open();
                var cmd = new SqlCommand(
                    "SELECT CategoryID, CategoryName FROM Categories ORDER BY CategoryName", conn);

                DataTable dt = new DataTable();
                dt.Columns.Add("CategoryID", typeof(int));
                dt.Columns.Add("CategoryName", typeof(string));
                dt.Rows.Add(0, "All Categories");

                using (var r = cmd.ExecuteReader())
                    while (r.Read())
                        dt.Rows.Add(r["CategoryID"], r["CategoryName"]);

                cmbCategory.DisplayMember = "CategoryName";
                cmbCategory.ValueMember = "CategoryID";
                cmbCategory.DataSource = dt;
                cmbCategory.SelectedIndex = 0;
            }
        }

        private void LoadProductCards(string search = null, int categoryId = 0)
        {
            flpProducts.Controls.Clear();
            flpProducts.SuspendLayout();
            int count = 0;

            using (var conn = new SqlConnection(connStr))
            {
                string sql = @"SELECT p.ProductID, p.Brand, p.Name, p.Price,
                                      p.ProductImageData, c.CategoryName, p.StockQuantity
                               FROM Products p
                               JOIN Categories c ON p.CategoryID = c.CategoryID
                               WHERE p.StockQuantity > 0
                                 AND (@search IS NULL OR p.Name LIKE '%'+@search+'%')
                                 AND (@cat = 0 OR p.CategoryID = @cat)";

                var cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@search", (object)search ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@cat", categoryId);
                conn.Open();
                var rdr = cmd.ExecuteReader();

                while (rdr.Read())
                {
                    var card = new ProductCard();
                    card.Margin = new Padding(8);

                    int pid = rdr.GetInt32(0);
                    string brand = rdr.GetString(1);
                    string name = rdr.GetString(2);
                    decimal price = rdr.GetDecimal(3);
                    byte[] img = rdr.IsDBNull(4) ? null : (byte[])rdr[4];
                    string cat = rdr.GetString(5);
                    int stock = rdr.GetInt32(6);

                    card.SetData(pid, brand, name, price, img, cat);
                    if (stock <= 5) card.SetStockBadge(stock);

                    card.AddToCartClicked += (s, id) =>
                        AddToCart(pid, name, brand, price, stock);
                    card.ViewClicked += (s, id) =>
                        ShowProductDetail(pid);

                    flpProducts.Controls.Add(card);
                    count++;
                }
            }

            lblTotalProductCard.Text = $"Total Products: {count}";
            lblTotalProductCard.ForeColor = count == 0
                ? Color.OrangeRed : Color.SpringGreen;
            flpProducts.ResumeLayout();
        }

        private void LoadRecentSales()
        {
            dgvRecentSales1.Rows.Clear();
            _shiftTotal = 0;
            _shiftTxns = 0;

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
                {
                    decimal amt = Convert.ToDecimal(row["TotalAmount"]);
                    _shiftTotal += amt;
                    _shiftTxns++;
                    dgvRecentSales1.Rows.Add(
                        row["TransactionID"],
                        row["CustomerName"],
                        $"₱ {amt:N2}",
                        row["PaymentMethod"],
                        Convert.ToDateTime(row["TransactionTime"]).ToString("h:mm tt"),
                        "👁 View",
                        "✖ Void");
                }
            }

            labelRecentsalestoday.Text =
                $"📋  RECENT SALES TODAY  |  Shift: ₱{_shiftTotal:N2}  |  Txns: {_shiftTxns}";
        }

        private void GenerateInvoiceNumber()
        {
            try
            {
                using (var conn = new SqlConnection(connStr))
                {
                    conn.Open();
                    int next = Convert.ToInt32(new SqlCommand(
                        "SELECT ISNULL(MAX(TransactionID), 0) + 1 FROM Transactions",
                        conn).ExecuteScalar());
                    lblInvoiceNumber.Text = next.ToString("D6");
                }
            }
            catch { lblInvoiceNumber.Text = "000001"; }
        }

        private void UpdateOrderID()
        {
            try
            {
                using (var conn = new SqlConnection(connStr))
                {
                    conn.Open();
                    int next = Convert.ToInt32(new SqlCommand(
                        "SELECT ISNULL(MAX(TransactionID), 1000) + 1 FROM Transactions",
                        conn).ExecuteScalar());
                    lblOrderID.Text = "Order ID: " + next;
                }
            }
            catch { lblOrderID.Text = "Order ID: 1001"; }
        }


        private void ShowProductDetail(int productId)
        {
            _viewingProductId = productId;


            OpenRightPanel();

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
                    lblDetailPrice.Text = "Price:     ₱ " +
                        Convert.ToDecimal(rdr["Price"]).ToString("N2");

                    int stock = Convert.ToInt32(rdr["StockQuantity"]);
                    lblDetailStock.Text = "Stock:     " + stock + " units";
                    lblDetailStock.ForeColor = stock <= 5
                        ? Color.OrangeRed : Color.FromArgb(46, 204, 113);

                    if (!rdr.IsDBNull(5))
                    {
                        byte[] imgBytes = (byte[])rdr[5];
                        using (var ms = new MemoryStream(imgBytes))
                            picDetailImage.Image = Image.FromStream(ms);
                        picDetailImage.SizeMode = PictureBoxSizeMode.Zoom;
                    }
                    else picDetailImage.Image = null;


                    productDetailPanel.Visible = true;
                    productDetailPanel.Height = 245;
                }
            }
        }

        private void CloseProductDetail()
        {
            productDetailPanel.Visible = false;
            productDetailPanel.Height = 0;
            picDetailImage.Image = null;
            _viewingProductId = 0;
        }

        private void AddToCartFromDetail(int productId)
        {
            using (var conn = new SqlConnection(connStr))
            {
                conn.Open();
                var cmd = new SqlCommand(
                    "SELECT Name, Brand, Price, StockQuantity FROM Products WHERE ProductID=@id",
                    conn);
                cmd.Parameters.AddWithValue("@id", productId);
                var rdr = cmd.ExecuteReader();
                if (rdr.Read())
                    AddToCart(productId,
                        rdr.GetString(0), rdr.GetString(1),
                        rdr.GetDecimal(2), rdr.GetInt32(3));
            }
        }


        private void AddToCart(int productId, string name, string brand,
                               decimal price, int stock)
        {
            var existing = cartItems.Find(c => c.ProductID == productId);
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
                    ProductID = productId,
                    Name = name,
                    Brand = brand,
                    Price = price,
                    Quantity = 1,
                    StockAvailable = stock
                });
            }


            OpenRightPanel();

            RefreshCart();
        }

        private void RefreshCart()
        {
            flpCartItems.Controls.Clear();
            flpCartItems.SuspendLayout();


            int rowWidth = Math.Max(flpCartItems.Width - 22, 380);

            foreach (var item in cartItems)
            {
                Panel row = new Panel
                {
                    Width = rowWidth,
                    Height = 72,
                    BackColor = Color.FromArgb(28, 28, 52),
                    Margin = new Padding(0, 0, 0, 4)
                };

                row.Paint += (s, e) =>
                {
                    using (var pen = new Pen(Color.FromArgb(40, 40, 70), 1))
                        e.Graphics.DrawLine(pen, 0, row.Height - 1, row.Width, row.Height - 1);
                };

                Label lblN = new Label
                {
                    Text = item.Name.Length > 22
                                ? item.Name.Substring(0, 20) + "…" : item.Name,
                    ForeColor = Color.White,
                    Font = new Font("Segoe UI", 9f, FontStyle.Bold),
                    Location = new Point(10, 5),
                    AutoSize = true
                };
                Label lblB = new Label
                {
                    Text = item.Brand,
                    ForeColor = Color.LightSteelBlue,
                    Font = new Font("Segoe UI", 8f),
                    Location = new Point(10, 23),
                    AutoSize = true
                };
                Label lblS = new Label
                {
                    Text = $"₱ {item.Subtotal:N2}",
                    ForeColor = Color.FromArgb(255, 200, 0),
                    Font = new Font("Segoe UI", 8.5f, FontStyle.Bold),
                    Location = new Point(10, 41),
                    AutoSize = true
                };

                Button btnMinus = MakeQtyBtn("−", rowWidth - 118, 24, Color.FromArgb(50, 50, 80));
                Label lblQty = new Label
                {
                    Text = item.Quantity.ToString(),
                    ForeColor = Color.White,
                    Font = new Font("Segoe UI", 9f, FontStyle.Bold),
                    Size = new Size(30, 24),
                    Location = new Point(rowWidth - 87, 27),
                    TextAlign = ContentAlignment.MiddleCenter
                };
                Button btnPlus = MakeQtyBtn("+", rowWidth - 55, 24, Color.FromArgb(0, 150, 130));
                Button btnDel = MakeQtyBtn("🗑", rowWidth - 24, 24, Color.FromArgb(160, 40, 60));

                var cap = item;
                btnPlus.Click += (s, e) =>
                { cap.Quantity++; RefreshCart(); CalculateTotal(); };
                btnMinus.Click += (s, e) =>
                {
                    if (cap.Quantity > 1) cap.Quantity--;
                    else cartItems.Remove(cap);
                    RefreshCart(); CalculateTotal();
                };
                btnDel.Click += (s, e) =>
                { cartItems.Remove(cap); RefreshCart(); CalculateTotal(); };

                row.Controls.AddRange(new Control[]
                    { lblN, lblB, lblS, btnMinus, lblQty, btnPlus, btnDel });
                flpCartItems.Controls.Add(row);
            }

            flpCartItems.ResumeLayout();
            CalculateTotal();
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
            btn.FlatAppearance.BorderSize = 0;
            return btn;
        }


        private void CalculateTotal()
        {
            decimal subtotal = 0;
            foreach (var item in cartItems) subtotal += item.Subtotal;
            lblSubtotal.Text = "₱ " + subtotal.ToString("N2");

            decimal discount = 0;
            decimal.TryParse(txtDiscount.Text, out discount);
            decimal total = Math.Max(0, subtotal - discount);
            lblTotal.Text = "₱ " + total.ToString("N2");

            if (rbCash.Checked)
            {
                if (decimal.TryParse(textCash.Text, out decimal cash))
                {
                    decimal change = cash - total;
                    lblChange.Text = "₱ " + (change >= 0 ? change : 0).ToString("N2");
                    lblChange.ForeColor = change >= 0
                        ? Color.FromArgb(0, 230, 180) : Color.OrangeRed;
                }
                else
                {
                    lblChange.Text = "₱ 0.00";
                    lblChange.ForeColor = Color.FromArgb(0, 230, 180);
                }
            }
            else
            {
                lblChange.Text = "N/A";
                lblChange.ForeColor = Color.FromArgb(130, 130, 170);
            }
        }


        private void dgvRecentSales1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            string colName = dgvRecentSales1.Columns[e.ColumnIndex].Name;
            var cell = dgvRecentSales1.Rows[e.RowIndex].Cells["colTxnID"].Value;
            if (cell == null) return;
            int txnID = Convert.ToInt32(cell);

            if (colName == "colView")
                ShowTransactionDetails(txnID);

            if (colName == "colVoid")
            {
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

        private void dgvRecentSales1_CellPainting(object sender,
            DataGridViewCellPaintingEventArgs e)
        {
            if (e.RowIndex < 0) return;
            string colName = dgvRecentSales1.Columns[e.ColumnIndex].Name;
            bool isView = colName == "colView";
            bool isVoid = colName == "colVoid";
            if (!isView && !isVoid) return;

            Color borderColor = isView
                ? Color.FromArgb(0, 150, 200) : Color.FromArgb(200, 50, 50);
            Color textColor = isView
                ? Color.FromArgb(0, 180, 220) : Color.FromArgb(220, 70, 70);
            string btnText = isView ? "View" : "Void";

            Color rowBg = e.RowIndex % 2 == 0
                ? Color.FromArgb(25, 25, 45) : Color.FromArgb(30, 30, 55);

            e.Paint(e.ClipBounds, DataGridViewPaintParts.Background);

            using (var bgBrush = new SolidBrush(rowBg))
                e.Graphics.FillRectangle(bgBrush, e.CellBounds);

            var btnRect = new Rectangle(
                e.CellBounds.X + 6, e.CellBounds.Y + 5,
                e.CellBounds.Width - 12, e.CellBounds.Height - 10);

            using (var fillBrush = new SolidBrush(Color.FromArgb(20, 20, 40)))
                e.Graphics.FillRectangle(fillBrush, btnRect);

            using (var pen = new Pen(borderColor, 1.5f))
                e.Graphics.DrawRectangle(pen, btnRect);

            using (var sf = new StringFormat
            {
                Alignment = StringAlignment.Center,
                LineAlignment = StringAlignment.Center
            })
            using (var textBrush = new SolidBrush(textColor))
                e.Graphics.DrawString(btnText,
                    new Font("Segoe UI", 8.5f, FontStyle.Bold),
                    textBrush, btnRect, sf);

            e.Handled = true;
        }

        private void ShowTransactionDetails(int txnID)
        {
            var sb = new StringBuilder();
            using (var conn = new SqlConnection(connStr))
            {
                conn.Open();
                var hCmd = new SqlCommand(
                    @"SELECT CustomerName, TotalAmount, PaymentMethod, TransactionTime
                      FROM Transactions WHERE TransactionID=@id", conn);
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

                var dCmd = new SqlCommand(
                    @"SELECT p.Name, od.Quantity, od.Subtotal
                      FROM OrderDetails od
                      JOIN Products p ON od.ProductID = p.ProductID
                      WHERE od.OrderID = @id", conn);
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
                    var r = new SqlCommand(
                        @"UPDATE Products SET StockQuantity = StockQuantity + od.Quantity
                          FROM Products p
                          JOIN OrderDetails od ON p.ProductID = od.ProductID
                          WHERE od.OrderID = @id", conn, sqlTx);
                    r.Parameters.AddWithValue("@id", txnID);
                    r.ExecuteNonQuery();

                    new SqlCommand("DELETE FROM OrderDetails WHERE OrderID=@id", conn, sqlTx)
                    { Parameters = { new SqlParameter("@id", txnID) } }.ExecuteNonQuery();

                    new SqlCommand("DELETE FROM Transactions WHERE TransactionID=@id", conn, sqlTx)
                    { Parameters = { new SqlParameter("@id", txnID) } }.ExecuteNonQuery();

                    sqlTx.Commit();
                    MessageBox.Show($"Transaction #{txnID} voided. Stock restored.",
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


        private void btnPay_Click(object sender, EventArgs e)
        {
            if (cartItems.Count == 0)
            {
                MessageBox.Show("Cart is empty!", "RevShopDB",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            decimal subtotal = 0;
            foreach (var item in cartItems) subtotal += item.Subtotal;
            decimal discount = 0;
            decimal.TryParse(txtDiscount.Text, out discount);
            decimal finalTotal = Math.Max(0, subtotal - discount);

            string pay = rbGCash.Checked ? "GCash"
                       : rbCard.Checked ? "Card"
                       : "Cash";

            decimal change = 0;
            if (pay == "Cash")
            {
                if (!decimal.TryParse(textCash.Text, out decimal cash) || cash < finalTotal)
                {
                    MessageBox.Show("Insufficient cash amount!", "Payment Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
                change = cash - finalTotal;
            }

            string customer = string.IsNullOrWhiteSpace(txtCustomerName.Text)
                ? "Walk-in Customer" : txtCustomerName.Text.Trim();

            using (var conn = new SqlConnection(connStr))
            {
                conn.Open();
                var tx = conn.BeginTransaction();
                try
                {
                    string ins = @"INSERT INTO Transactions
                                   (CustomerName,TotalAmount,TransactionTime,PaymentMethod)
                                   VALUES(@c,@t,GETDATE(),@p); SELECT SCOPE_IDENTITY();";
                    var cmd = new SqlCommand(ins, conn, tx);
                    cmd.Parameters.AddWithValue("@c", customer);
                    cmd.Parameters.AddWithValue("@t", finalTotal);
                    cmd.Parameters.AddWithValue("@p", pay);
                    int txnID = Convert.ToInt32(cmd.ExecuteScalar());

                    foreach (var item in cartItems)
                    {
                        new SqlCommand(
                            "INSERT INTO OrderDetails(OrderID,ProductID,Quantity,Subtotal) VALUES(@o,@p,@q,@s)",
                            conn, tx)
                        {
                            Parameters =
                            {
                                new SqlParameter("@o", txnID),
                                new SqlParameter("@p", item.ProductID),
                                new SqlParameter("@q", item.Quantity),
                                new SqlParameter("@s", item.Subtotal)
                            }
                        }.ExecuteNonQuery();

                        new SqlCommand(
                            "UPDATE Products SET StockQuantity=StockQuantity-@q WHERE ProductID=@p",
                            conn, tx)
                        {
                            Parameters =
                            {
                                new SqlParameter("@q", item.Quantity),
                                new SqlParameter("@p", item.ProductID)
                            }
                        }.ExecuteNonQuery();
                    }

                    tx.Commit();

                    _lastTxnID = txnID;
                    _lastTotal = finalTotal;
                    _lastChange = change;
                    _lastPayment = pay;
                    _lastCustomer = customer;
                    _lastCartItems = new List<CartItem>(cartItems);

                    OpenReceiptForm();

                    cartItems.Clear();
                    RefreshCart();
                    textCash.Clear();
                    txtDiscount.Clear();
                    txtCustomerName.Clear();
                    LoadProductCards();
                    LoadRecentSales();
                    GenerateInvoiceNumber();
                    UpdateOrderID();
                }
                catch (Exception ex)
                {
                    tx.Rollback();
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
                    UnitPrice = i.Price
                });

            var rf = new ReceiptForm(
                _lastTxnID, "admin", _lastCustomer,
                _lastPayment, _lastTotal, _lastChange, receiptItems);
            rf.ShowDialog();
        }



        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            int catId = 0;
            if (cmbCategory.SelectedValue != null)
                int.TryParse(cmbCategory.SelectedValue.ToString(), out catId);
            LoadProductCards(txtSearch.Text, catId);
        }

        private void cmbCategory_SelectedIndexChanged(object sender, EventArgs e)
        {
            int catId = 0;
            if (cmbCategory.SelectedValue != null)
                int.TryParse(cmbCategory.SelectedValue.ToString(), out catId);
            LoadProductCards(txtSearch.Text, catId);
        }

        private void textCash_TextChanged(object sender, EventArgs e) => CalculateTotal();
        private void txtDiscount_TextChanged(object sender, EventArgs e) => CalculateTotal();
        private void btnRefresh_Click(object sender, EventArgs e) => LoadRecentSales();
        private void btnBackSales_Click(object sender, EventArgs e) => this.Close();

        private void btnClear_Click(object sender, EventArgs e)
        {
            if (cartItems.Count == 0) return;
            if (MessageBox.Show("Clear current order?", "RevShopDB",
                MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                cartItems.Clear();
                RefreshCart();
                textCash.Clear();
                txtDiscount.Clear();
                txtCustomerName.Clear();
            }
        }

        private void btnRemoveItem_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Use the 🗑 button on each cart item to remove it.",
                "Tip", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}