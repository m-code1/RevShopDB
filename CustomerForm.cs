using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Drawing.Printing;
using System.Linq;
using System.Windows.Forms;

namespace RevShopDB_1
{
    public partial class CustomerForm : Form
    {
        string connStr = "Data Source=LAPTOP-0FJQBHUB\\SQLEXPRESS;" +
                         "Initial Catalog=RevShopDB;Integrated Security=True;" +
                         "TrustServerCertificate=True;";

        private string _username;
        private int _userID;

        private int _lastTransactionID = 0;
        private string _lastPaymentMethod = "";
        private decimal _lastGrandTotal = 0;
        private List<CartItem> _lastCartItems = new List<CartItem>();

        private System.Windows.Forms.Timer _searchDebounce;
        private Button _btnClearSearch;

        private Label _lblCartBadge;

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

        public CustomerForm(string username)
        {
            InitializeComponent();
            _username = username;
        }



        private void CustomerForm_Load(object sender, EventArgs e)
        {
            lblUser.Text = "👤 " + _username;
            LoadUserID();
            LoadCategoryFilter();
            LoadProductCards();
            UpdateCartCount();
            StyleCustomerForm();
            InitSearchDebounce();
            AddSearchClearButton();
            AddCartBadge();         
            AddSortDropdown();    
            AddBannerStrip();     
            AddCartItemCountLabel();

            cartPanel.Width = 0;
            cartPanel.Visible = false;
            productDetailPanel.Width = 0;
            productDetailPanel.Visible = false;
        }



        private void StyleCustomerForm()
        {
            panelNav.BackColor = Color.FromArgb(12, 12, 28);
            panelNav.Paint += (s, e) =>
            {
                using (var pen = new Pen(Color.FromArgb(40, 40, 80), 1))
                    e.Graphics.DrawLine(pen, 0, panelNav.Height - 1,
                                        panelNav.Width, panelNav.Height - 1);
            };

            lblTitle.ForeColor = Color.FromArgb(0, 200, 180);
            lblTitle.Font = new Font("Segoe UI", 18f, FontStyle.Bold);
            lblSubtitle.ForeColor = Color.FromArgb(200, 120, 0);
            lblSubtitle.Font = new Font("Segoe UI", 8.5f, FontStyle.Bold);

            lblUser.ForeColor = Color.FromArgb(0, 200, 180);
            lblUser.Font = new Font("Segoe UI", 9f, FontStyle.Bold);
            lblUser.Cursor = Cursors.Default;

            lblCartCount.ForeColor = Color.White;
            lblCartCount.Font = new Font("Segoe UI", 9f, FontStyle.Bold);
            lblCartCount.Cursor = Cursors.Hand;
            lblCartCount.MouseEnter += (s, e) => lblCartCount.ForeColor = Color.FromArgb(255, 200, 0);
            lblCartCount.MouseLeave += (s, e) => lblCartCount.ForeColor = Color.White;

            btnLogout.BackColor = Color.FromArgb(160, 40, 60);
            btnLogout.ForeColor = Color.White;
            btnLogout.FlatStyle = FlatStyle.Flat;
            btnLogout.FlatAppearance.BorderSize = 0;
            btnLogout.Font = new Font("Segoe UI", 8.5f, FontStyle.Bold);
            btnLogout.Text = "⬅ Logout";
            btnLogout.Cursor = Cursors.Hand;

            panelBody.BackColor = Color.FromArgb(22, 22, 45);

            lblShopCategory.ForeColor = Color.FromArgb(0, 200, 180);
            lblShopCategory.Font = new Font("Segoe UI", 14f, FontStyle.Bold);
            lblShopCategory.Text = "🏷  Shop by Category";

            cmbCategory.BackColor = Color.FromArgb(25, 25, 50);
            cmbCategory.ForeColor = Color.White;
            cmbCategory.FlatStyle = FlatStyle.Flat;
            cmbCategory.Font = new Font("Segoe UI", 9.5f);

            flpProducts.BackColor = Color.FromArgb(22, 22, 45);
            flpProducts.Padding = new Padding(8);

            productDetailPanel.BackColor = Color.FromArgb(14, 14, 30);
            productDetailPanel.Paint += (s, e) =>
            {
                using (var brush = new SolidBrush(Color.FromArgb(255, 159, 67)))
                    e.Graphics.FillRectangle(brush,
                        productDetailPanel.Width - 4, 0, 4, productDetailPanel.Height);
                using (var pen = new Pen(Color.FromArgb(40, 40, 80), 1))
                    e.Graphics.DrawLine(pen, 0, 55, productDetailPanel.Width, 55);
            };

            lblDetailTitle.Text = "📦  PRODUCT DETAILS";
            lblDetailTitle.ForeColor = Color.FromArgb(255, 159, 67);
            lblDetailTitle.Font = new Font("Segoe UI", 10f, FontStyle.Bold);
            lblDetailTitle.BackColor = Color.Transparent;

            lblCloseDetail.ForeColor = Color.FromArgb(200, 80, 80);
            lblCloseDetail.Cursor = Cursors.Hand;

            picDetailImage.BackColor = Color.FromArgb(20, 20, 40);
            picDetailImage.BorderStyle = BorderStyle.FixedSingle;

            Color detailLabelColor = Color.FromArgb(130, 130, 170);
            Font detailFont = new Font("Segoe UI", 9f);
            foreach (var lbl in new[] { lblDetailName, lblDetailBrand,
                                        lblDetailCategory, lblDetailPrice, lblDetailStock })
            {
                lbl.ForeColor = detailLabelColor;
                lbl.Font = detailFont;
                lbl.BackColor = Color.Transparent;
            }

            cartPanel.BackColor = Color.FromArgb(14, 14, 30);
            cartPanel.Paint += (s, e) =>
            {
                using (var brush = new SolidBrush(Color.FromArgb(255, 159, 67)))
                    e.Graphics.FillRectangle(brush, 0, 0, 4, cartPanel.Height);
                using (var pen = new Pen(Color.FromArgb(40, 40, 80), 1))
                    e.Graphics.DrawLine(pen, 0, 50, cartPanel.Width, 50);
            };

            lblCartTitle.Text = "YOUR CART";
            lblCartTitle.ForeColor = Color.FromArgb(255, 159, 67);
            lblCartTitle.Font = new Font("Segoe UI", 11f, FontStyle.Bold);
            lblCartTitle.BackColor = Color.Transparent;

            lblClose.ForeColor = Color.FromArgb(200, 80, 80);
            lblClose.Cursor = Cursors.Hand;

            flpCartItems.BackColor = Color.FromArgb(18, 18, 35);

            lblTotal.ForeColor = Color.FromArgb(255, 200, 0);
            lblTotal.Font = new Font("Segoe UI", 11f, FontStyle.Bold);
            lblTotal.BackColor = Color.Transparent;

            lblPayment.ForeColor = Color.FromArgb(130, 130, 170);
            lblPayment.Font = new Font("Segoe UI", 9f, FontStyle.Bold);
            lblPayment.BackColor = Color.Transparent;


            int rbY = lblPayment.Bottom + 6;
            int rbStartX = lblPayment.Left;
            rbCash.Location = new Point(rbStartX, rbY);
            rbGCash.Location = new Point(rbStartX + 70, rbY);
            rbCard.Location = new Point(rbStartX + 150, rbY);

            foreach (var rb in new[] { rbCash, rbGCash, rbCard })
            {
                rb.ForeColor = Color.White;
                rb.Font = new Font("Segoe UI", 9f);
                rb.BackColor = Color.Transparent;
            }


            int btnX = btnPlaceOrder.Left;
            int btnW = btnClearCart.Right - btnPlaceOrder.Left;
            int btnTopY = rbCash.Bottom + 16;

            btnPlaceOrder.Location = new Point(btnX, btnTopY);
            btnPlaceOrder.Width = btnW;
            btnPrintReceipt.Location = new Point(btnX, btnTopY + 36);
            btnPrintReceipt.Width = btnW;
            btnClearCart.Location = new Point(btnX, btnTopY + 72);
            btnClearCart.Width = btnW;

            StyleCustButton(btnPlaceOrder, "✔  PLACE ORDER", Color.FromArgb(0, 180, 140));
            StyleCustButton(btnPrintReceipt, "🖨  PRINT RECEIPT", Color.FromArgb(30, 100, 200));
            StyleCustButton(btnClearCart, "✖  CLEAR CART", Color.FromArgb(180, 50, 50));

            btnPrintReceipt.Enabled = false;
        }

        private void StyleCustButton(Button btn, string text, Color color)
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

        private void AddCartBadge()
        {
            _lblCartBadge = new Label
            {
                Size = new Size(18, 18),
                TextAlign = ContentAlignment.MiddleCenter,
                Font = new Font("Segoe UI", 7f, FontStyle.Bold),
                ForeColor = Color.White,
                BackColor = Color.FromArgb(220, 50, 50),
                Visible = false,
                Text = "0"
            };
            _lblCartBadge.Location = new Point(
                picCart.Right - 8,
                picCart.Top - 5);

            _lblCartBadge.Paint += (s, e) =>
            {
                e.Graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
                using (var b = new SolidBrush(Color.FromArgb(220, 50, 50)))
                    e.Graphics.FillEllipse(b, 0, 0, _lblCartBadge.Width - 1, _lblCartBadge.Height - 1);
                using (var sf = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center })
                using (var brush = new SolidBrush(Color.White))
                    e.Graphics.DrawString(_lblCartBadge.Text, _lblCartBadge.Font, brush,
                        new RectangleF(0, 0, _lblCartBadge.Width, _lblCartBadge.Height), sf);
            };

            panelNav.Controls.Add(_lblCartBadge);
            _lblCartBadge.BringToFront();
        }

        private ComboBox _cmbSort;
        private void AddSortDropdown()
        {
            var lblSort = new Label
            {
                Text = "Sort by:",
                ForeColor = Color.FromArgb(130, 130, 170),
                Font = new Font("Segoe UI", 9f),
                AutoSize = true,
                Location = new Point(cmbCategory.Right + 30, cmbCategory.Top + 3)
            };

            _cmbSort = new ComboBox
            {
                BackColor = Color.FromArgb(25, 25, 50),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9.5f),
                DropDownStyle = ComboBoxStyle.DropDownList,
                Width = 160,
                Location = new Point(lblSort.Right + 6, cmbCategory.Top)
            };

            _cmbSort.Items.AddRange(new object[]
            {
                "Default",
                "Price: Low → High",
                "Price: High → Low",
                "Name A → Z",
                "Name Z → A"
            });
            _cmbSort.SelectedIndex = 0;
            _cmbSort.SelectedIndexChanged += (s, e) => ApplyFilters();

            panelBody.Controls.Add(lblSort);
            panelBody.Controls.Add(_cmbSort);
        }

        private void AddBannerStrip()
        {
            var banner = new Panel
            {
                BackColor = Color.FromArgb(10, 40, 35),
                Height = 26,
                Dock = DockStyle.None
            };


            banner.Bounds = new Rectangle(0, panelNav.Bottom, this.ClientSize.Width, 26);
            banner.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;

            var lbl = new Label
            {
                Text = "🔥  LIMITED STOCK — Check low-stock items before they're gone!",
                ForeColor = Color.FromArgb(159, 225, 203),
                Font = new Font("Segoe UI", 8.5f, FontStyle.Bold),
                AutoSize = false,
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleCenter,
                BackColor = Color.Transparent
            };

            banner.Paint += (s, e) =>
            {
                using (var pen = new Pen(Color.FromArgb(15, 100, 70), 1))
                {
                    e.Graphics.DrawLine(pen, 0, 0, banner.Width, 0);
                    e.Graphics.DrawLine(pen, 0, banner.Height - 1, banner.Width, banner.Height - 1);
                }
            };

            banner.Controls.Add(lbl);
            this.Controls.Add(banner);
            banner.BringToFront();


            panelBody.Top = banner.Bottom;
        }


        private Label _lblCartItemCount;
        private void AddCartItemCountLabel()
        {
            _lblCartItemCount = new Label
            {
                Text = "0 items in your cart",
                ForeColor = Color.FromArgb(90, 90, 120),
                Font = new Font("Segoe UI", 8f),
                AutoSize = false,
                Width = cartPanel.Width - 20,
                Height = 18,
                Location = new Point(17, lblCartTitle.Bottom + 2),
                BackColor = Color.Transparent
            };
            cartPanel.Controls.Add(_lblCartItemCount);


            var btnOrders = new Button
            {
                Text = "📋  My Order History",
                Size = new Size(btnClearCart.Width, 29),
                Location = new Point(btnClearCart.Left, btnClearCart.Bottom + 8),
                BackColor = Color.FromArgb(30, 30, 55),
                ForeColor = Color.FromArgb(130, 130, 180),
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 8.5f, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnOrders.FlatAppearance.BorderColor = Color.FromArgb(50, 50, 90);
            btnOrders.FlatAppearance.BorderSize = 1;
            btnOrders.Click += btnOrderHistory_Click;
            cartPanel.Controls.Add(btnOrders);
        }

        private void AddSearchClearButton()
        {
            _btnClearSearch = new Button
            {
                Text = "✕",
                Size = new Size(20, 20),
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.Transparent,
                ForeColor = Color.FromArgb(150, 150, 180),
                Font = new Font("Segoe UI", 8f, FontStyle.Bold),
                Cursor = Cursors.Hand,
                Visible = false,
                TabStop = false
            };
            _btnClearSearch.FlatAppearance.BorderSize = 0;
            _btnClearSearch.Location = new Point(
                txtSearch.Right - 22,
                txtSearch.Top + (txtSearch.Height - 20) / 2);

            panelNav.Controls.Add(_btnClearSearch);
            _btnClearSearch.BringToFront();

            _btnClearSearch.Click += (s, e) =>
            {
                txtSearch.Clear();
                txtSearch.Focus();
                _btnClearSearch.Visible = false;
            };

            txtSearch.TextChanged += (s, e) =>
                _btnClearSearch.Visible = txtSearch.Text.Length > 0;

            txtSearch.PlaceholderText = "🔍  Search parts, brands, categories...";
        }


        private void LoadUserID()
        {
            using (SqlConnection conn = new SqlConnection(connStr))
            {
                conn.Open();
                string sql = "SELECT UserID FROM Users WHERE Username = @username";
                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@username", _username);
                object result = cmd.ExecuteScalar();
                if (result != null)
                    _userID = Convert.ToInt32(result);
            }
        }

        private int GetStockQuantity(int productId)
        {
            using (var conn = new SqlConnection(connStr))
            {
                conn.Open();
                var cmd = new SqlCommand(
                    "SELECT StockQuantity FROM Products WHERE ProductID = @id", conn);
                cmd.Parameters.AddWithValue("@id", productId);
                object result = cmd.ExecuteScalar();
                return result != null ? Convert.ToInt32(result) : 0;
            }
        }

        private void LoadCategoryFilter()
        {
            using (var conn = new SqlConnection(connStr))
            {
                string sql = "SELECT CategoryID, CategoryName FROM Categories ORDER BY CategoryName";
                var da = new SqlDataAdapter(sql, conn);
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

        private void LoadProductCards(string search = null, int? categoryId = null, string sort = "Default")
        {
            flpProducts.Controls.Clear();
            flpProducts.SuspendLayout();

            using (var conn = new SqlConnection(connStr))
            {

                string orderBy = sort switch
                {
                    "Price: Low → High" => "p.Price ASC",
                    "Price: High → Low" => "p.Price DESC",
                    "Name A → Z" => "p.Name ASC",
                    "Name Z → A" => "p.Name DESC",
                    _ => "p.ProductID ASC"
                };

                string sql = $@"SELECT p.ProductID, p.Brand, p.Name, p.Price,
                                       p.ProductImageData, c.CategoryName, p.StockQuantity
                                FROM Products p
                                JOIN Categories c ON p.CategoryID = c.CategoryID
                                WHERE (@search IS NULL OR p.Name LIKE '%'+@search+'%')
                                  AND (@catId  IS NULL OR p.CategoryID = @catId)
                                  AND p.StockQuantity > 0
                                ORDER BY {orderBy}";

                var cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@search", (object)search ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@catId", (object)categoryId ?? DBNull.Value);

                conn.Open();
                var rdr = cmd.ExecuteReader();
                bool hasResults = false;

                while (rdr.Read())
                {
                    hasResults = true;
                    var card = new ProductCard();
                    card.Margin = new Padding(10);

                    byte[] imgBytes = rdr.IsDBNull(4) ? null : (byte[])rdr[4];
                    int stock = rdr.IsDBNull(6) ? 99 : rdr.GetInt32(6);
                    string categoryName = rdr.GetString(5).Trim();

                    card.SetData(
                        rdr.GetInt32(0),
                        rdr.GetString(1),
                        rdr.GetString(2),
                        rdr.GetDecimal(3),
                        imgBytes,
                        categoryName
                    );

                    if (stock <= 5)
                        card.SetStockBadge(stock);

                    int productId = rdr.GetInt32(0);
                    string name = rdr.GetString(2);
                    string brand = rdr.GetString(1);
                    decimal price = rdr.GetDecimal(3);

                    var inCart = cartItems.Find(c => c.ProductID == productId);
                    if (inCart != null)
                        card.SetInCartState(inCart.Quantity);

                    card.AddToCartClicked += (s, pid) => AddToCart(productId, name, brand, price);
                    card.ViewClicked += (s, pid) => ShowProductDetails(productId);

                    flpProducts.Controls.Add(card);
                }

                rdr.Close();

                if (!hasResults)
                {
                    var lblEmpty = new Label
                    {
                        Text = "😕  No products found.\nTry a different search or category.",
                        ForeColor = Color.FromArgb(100, 100, 140),
                        Font = new Font("Segoe UI", 13f),
                        TextAlign = ContentAlignment.MiddleCenter,
                        AutoSize = false,
                        Size = new Size(flpProducts.Width - 40, 120),
                        Margin = new Padding(20, 40, 20, 0)
                    };
                    flpProducts.Controls.Add(lblEmpty);
                }
            }

            flpProducts.ResumeLayout();
        }


        private void AddToCart(int productId, string name, string brand, decimal price)
        {
            int stock = GetStockQuantity(productId);
            var existing = cartItems.Find(c => c.ProductID == productId);
            int currentQty = existing?.Quantity ?? 0;

            if (currentQty >= stock)
            {
                MessageBox.Show(
                    $"Only {stock} unit(s) of \"{name}\" available in stock.",
                    "Stock Limit Reached",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (existing != null)
                existing.Quantity++;
            else
                cartItems.Add(new CartItem
                {
                    ProductID = productId,
                    Name = name,
                    Brand = brand,
                    UnitPrice = price,
                    Quantity = 1
                });

            UpdateCartCount();
            RefreshCartPanel();
            ApplyFilters();

            if (cartPanel.Width == 0)
            {
                productDetailPanel.Width = 0;
                productDetailPanel.Visible = false;
                picDetailImage.Image = null;

                cartPanel.Width = 445;
                cartPanel.Visible = true;
            }
        }

        private void UpdateCartCount()
        {
            int total = cartItems.Sum(i => i.Quantity);
            lblCartCount.Text = $"Cart ({total})";

            if (_lblCartBadge != null)
            {
                _lblCartBadge.Text = total.ToString();
                _lblCartBadge.Visible = total > 0;
                _lblCartBadge.Invalidate();
            }

            if (_lblCartItemCount != null)
            {
                int distinct = cartItems.Count;
                _lblCartItemCount.Text = distinct == 0
                    ? "Your cart is empty"
                    : $"{total} item{(total == 1 ? "" : "s")} in your cart";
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

                Label lblItemName = new Label
                {
                    Text = item.Name,
                    ForeColor = Color.White,
                    Font = new Font("Segoe UI", 9f, FontStyle.Bold),
                    Location = new Point(8, 5),
                    AutoSize = true
                };

                Label lblItemBrand = new Label
                {
                    Text = item.Brand,
                    ForeColor = Color.LightSteelBlue,
                    Font = new Font("Segoe UI", 8f),
                    Location = new Point(8, 23),
                    AutoSize = true
                };

                Label lblItemSubtotal = new Label
                {
                    Text = $"₱ {item.Subtotal:N2}",
                    ForeColor = Color.SpringGreen,
                    Font = new Font("Segoe UI", 8.5f, FontStyle.Bold),
                    Location = new Point(8, 42),
                    AutoSize = true
                };

                Button btnMinus = new Button
                {
                    Text = "-",
                    Size = new Size(28, 24),
                    Location = new Point(row.Width - 120, 25),
                    BackColor = Color.FromArgb(60, 60, 80),
                    ForeColor = Color.White,
                    FlatStyle = FlatStyle.Flat,
                    Font = new Font("Segoe UI", 10f, FontStyle.Bold)
                };
                btnMinus.FlatAppearance.BorderColor = Color.Gray;

                Label lblQty = new Label
                {
                    Text = item.Quantity.ToString(),
                    ForeColor = Color.White,
                    Font = new Font("Segoe UI", 9f, FontStyle.Bold),
                    Size = new Size(28, 24),
                    Location = new Point(row.Width - 88, 28),
                    TextAlign = ContentAlignment.MiddleCenter
                };

                Button btnPlus = new Button
                {
                    Text = "+",
                    Size = new Size(28, 24),
                    Location = new Point(row.Width - 58, 25),
                    BackColor = Color.FromArgb(0, 150, 136),
                    ForeColor = Color.White,
                    FlatStyle = FlatStyle.Flat,
                    Font = new Font("Segoe UI", 10f, FontStyle.Bold)
                };
                btnPlus.FlatAppearance.BorderColor = Color.FromArgb(0, 150, 136);

                Button btnRemove = new Button
                {
                    Text = "🗑",
                    Size = new Size(28, 24),
                    Location = new Point(row.Width - 28, 25),
                    BackColor = Color.FromArgb(180, 50, 50),
                    ForeColor = Color.White,
                    FlatStyle = FlatStyle.Flat
                };
                btnRemove.FlatAppearance.BorderColor = Color.FromArgb(180, 50, 50);

                var capturedItem = item;

                btnPlus.Click += (s, e) =>
                {
                    int stock = GetStockQuantity(capturedItem.ProductID);
                    if (capturedItem.Quantity >= stock)
                    {
                        MessageBox.Show(
                            $"Only {stock} unit(s) of \"{capturedItem.Name}\" available.",
                            "Stock Limit Reached",
                            MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }
                    capturedItem.Quantity++;
                    UpdateCartCount();
                    RefreshCartPanel();
                    ApplyFilters();
                };

                btnMinus.Click += (s, e) =>
                {
                    if (capturedItem.Quantity > 1)
                        capturedItem.Quantity--;
                    else
                        cartItems.Remove(capturedItem);
                    UpdateCartCount();
                    RefreshCartPanel();
                    ApplyFilters();
                };

                btnRemove.Click += (s, e) =>
                {
                    cartItems.Remove(capturedItem);
                    UpdateCartCount();
                    RefreshCartPanel();
                    ApplyFilters();
                };

                row.Controls.AddRange(new Control[]
                {
                    lblItemName, lblItemBrand, lblItemSubtotal,
                    btnMinus, lblQty, btnPlus, btnRemove
                });

                flpCartItems.Controls.Add(row);
            }

            flpCartItems.ResumeLayout();
            UpdateCartTotal();
        }

        private void UpdateCartTotal()
        {
            decimal total = cartItems.Sum(i => i.Subtotal);
            lblTotal.Text = $"Total:    ₱ {total:N2}";
        }


        private void lblCartCount_Click(object sender, EventArgs e) => ToggleCart();
        private void picCart_Click(object sender, EventArgs e) => ToggleCart();

        private void ToggleCart()
        {
            if (cartPanel.Width == 0)
            {
                productDetailPanel.Width = 0;
                productDetailPanel.Visible = false;
                picDetailImage.Image = null;

                cartPanel.Width = 445;
                cartPanel.Visible = true;
                RefreshCartPanel();
            }
            else
            {
                cartPanel.Width = 0;
                cartPanel.Visible = false;
            }
        }

        private void lblClose_Click(object sender, EventArgs e)
        {
            cartPanel.Width = 0;
            cartPanel.Visible = false;
        }


        private void ShowProductDetails(int productId)
        {
            cartPanel.Width = 0;
            cartPanel.Visible = false;

            using (SqlConnection conn = new SqlConnection(connStr))
            {
                conn.Open();
                string sql = @"SELECT p.Name, p.Brand, p.Price, p.StockQuantity,
                                      c.CategoryName, p.ProductImageData
                               FROM Products p
                               JOIN Categories c ON p.CategoryID = c.CategoryID
                               WHERE p.ProductID = @id";

                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@id", productId);
                var rdr = cmd.ExecuteReader();

                if (rdr.Read())
                {
                    lblDetailName.Text = "Name:      " + rdr["Name"].ToString();
                    lblDetailBrand.Text = "Brand:     " + rdr["Brand"].ToString();
                    lblDetailCategory.Text = "Category:  " + rdr["CategoryName"].ToString().Trim();
                    lblDetailPrice.Text = "Price:     ₱ " + Convert.ToDecimal(rdr["Price"]).ToString("N2");
                    lblDetailStock.Text = "In Stock:  " + rdr["StockQuantity"].ToString() + " units";

                    if (!rdr.IsDBNull(5))
                    {
                        byte[] imgBytes = (byte[])rdr[5];
                        using (var ms = new System.IO.MemoryStream(imgBytes))
                            picDetailImage.Image = Image.FromStream(ms);
                        picDetailImage.SizeMode = PictureBoxSizeMode.Zoom;
                    }
                    else
                    {
                        picDetailImage.Image = null;
                    }

                    productDetailPanel.Width = 345;
                    productDetailPanel.Visible = true;
                }
            }
        }

        private void lblCloseDetail_Click(object sender, EventArgs e)
        {
            productDetailPanel.Width = 0;
            productDetailPanel.Visible = false;
            picDetailImage.Image = null;
        }


        private void btnPlaceOrder_Click(object sender, EventArgs e)
        {
            if (cartItems.Count == 0)
            {
                MessageBox.Show("Your cart is empty!", "Empty Cart",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string paymentMethod = "";
            if (rbCash.Checked) paymentMethod = "Cash";
            else if (rbGCash.Checked) paymentMethod = "GCash";
            else if (rbCard.Checked) paymentMethod = "Card";
            else
            {
                MessageBox.Show("Please select a payment method!", "Payment Required",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            decimal grandTotal = cartItems.Sum(i => i.Subtotal);

            string confirmMsg = $"Confirm order of {cartItems.Count} item(s)?\n\n";
            foreach (var item in cartItems)
                confirmMsg += $"  • {item.Name} x{item.Quantity}   ₱{item.Subtotal:N2}\n";
            confirmMsg += $"\nTotal:    ₱ {grandTotal:N2}";
            confirmMsg += $"\nPayment:  {paymentMethod}";

            if (MessageBox.Show(confirmMsg, "Confirm Order",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;

            using (SqlConnection conn = new SqlConnection(connStr))
            {
                conn.Open();
                SqlTransaction sqlTx = conn.BeginTransaction();

                try
                {
                    string insertTx = @"INSERT INTO Transactions 
                                (CustomerName, TotalAmount, PaymentMethod, UserID)
                                VALUES (@name, @total, @payment, @uid);
                                SELECT SCOPE_IDENTITY();";

                    SqlCommand cmdTx = new SqlCommand(insertTx, conn, sqlTx);
                    cmdTx.Parameters.AddWithValue("@name", _username);
                    cmdTx.Parameters.AddWithValue("@total", grandTotal);
                    cmdTx.Parameters.AddWithValue("@payment", paymentMethod);
                    cmdTx.Parameters.AddWithValue("@uid", _userID);

                    int transactionID = Convert.ToInt32(cmdTx.ExecuteScalar());

                    foreach (var item in cartItems)
                    {
                        string insertDetail = @"INSERT INTO OrderDetails
                                        (OrderID, ProductID, Quantity, Subtotal)
                                        VALUES (@oid, @pid, @qty, @sub)";

                        SqlCommand cmdDetail = new SqlCommand(insertDetail, conn, sqlTx);
                        cmdDetail.Parameters.AddWithValue("@oid", transactionID);
                        cmdDetail.Parameters.AddWithValue("@pid", item.ProductID);
                        cmdDetail.Parameters.AddWithValue("@qty", item.Quantity);
                        cmdDetail.Parameters.AddWithValue("@sub", item.Subtotal);
                        cmdDetail.ExecuteNonQuery();

                        string updateStock = @"UPDATE Products 
                                       SET StockQuantity = StockQuantity - @qty
                                       WHERE ProductID = @pid";
                        SqlCommand cmdStock = new SqlCommand(updateStock, conn, sqlTx);
                        cmdStock.Parameters.AddWithValue("@qty", item.Quantity);
                        cmdStock.Parameters.AddWithValue("@pid", item.ProductID);
                        cmdStock.ExecuteNonQuery();
                    }

                    sqlTx.Commit();

                    _lastTransactionID = transactionID;
                    _lastPaymentMethod = paymentMethod;
                    _lastGrandTotal = grandTotal;
                    _lastCartItems = cartItems.Select(item => new CartItem
                    {
                        ProductID = item.ProductID,
                        Name = item.Name,
                        Brand = item.Brand,
                        UnitPrice = item.UnitPrice,
                        Quantity = item.Quantity
                    }).ToList();

                    btnPrintReceipt.Enabled = true;
                    ShowReceipt(transactionID, paymentMethod, grandTotal);

                    cartItems.Clear();
                    UpdateCartCount();
                    RefreshCartPanel();
                    cartPanel.Width = 0;
                    cartPanel.Visible = false;
                    ApplyFilters();
                }
                catch (Exception ex)
                {
                    sqlTx.Rollback();
                    MessageBox.Show($"Order failed: {ex.Message}", "Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void ShowReceipt(int transactionID, string paymentMethod, decimal grandTotal)
        {
            string receipt = "✅ Order Confirmed!\n";
            receipt += "─────────────────────────\n";
            receipt += $"Order #: TXN-{transactionID:D4}\n";
            receipt += $"Customer: {_username}\n";
            receipt += $"Date: {DateTime.Now:MMMM dd, yyyy hh:mm tt}\n";
            receipt += "─────────────────────────\n";

            foreach (var item in _lastCartItems)
                receipt += $"{item.Name} x{item.Quantity}   ₱ {item.Subtotal:N2}\n";

            receipt += "─────────────────────────\n";
            receipt += $"TOTAL:     ₱ {grandTotal:N2}\n";
            receipt += $"Payment:   {paymentMethod}\n";
            receipt += "─────────────────────────\n";
            receipt += "Thank you for your purchase!";

            MessageBox.Show(receipt, "Order Receipt",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }


        private void btnPrintReceipt_Click(object sender, EventArgs e)
        {
            if (_lastTransactionID == 0)
            {
                MessageBox.Show("No recent order to print.\nPlease place an order first.",
                    "No Receipt Available", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string border = "================================\n";
            string divider = "--------------------------------\n";
            string receipt = border;
            receipt += "         REVSHOPDB\n";
            receipt += "  High-Performance Auto Parts\n";
            receipt += border;
            receipt += $"  Order #: TXN-{_lastTransactionID:D4}\n";
            receipt += $"  Customer: {_username}\n";
            receipt += $"  Date: {DateTime.Now:MMM dd, yyyy hh:mm tt}\n";
            receipt += divider;

            foreach (var item in _lastCartItems)
            {
                receipt += $"  {item.Name}\n";
                receipt += $"    x{item.Quantity}  @  ₱{item.UnitPrice:N2}  =  ₱{item.Subtotal:N2}\n";
            }

            receipt += divider;
            receipt += $"  TOTAL:    ₱ {_lastGrandTotal:N2}\n";
            receipt += $"  Payment:  {_lastPaymentMethod}\n";
            receipt += border;
            receipt += "   Thank you for your purchase!\n";
            receipt += border;

            var pd = new PrintDocument();
            pd.DocumentName = $"Receipt-TXN-{_lastTransactionID:D4}";

            pd.PrintPage += (s, pe) =>
            {
                Font printFont = new Font("Courier New", 10f);
                float yPos = 40f;
                float xPos = 40f;
                float lineH = printFont.GetHeight(pe.Graphics);

                foreach (string line in receipt.Split('\n'))
                {
                    pe.Graphics.DrawString(line, printFont, Brushes.Black, xPos, yPos);
                    yPos += lineH;
                }

                printFont.Dispose();
                pe.HasMorePages = false;
            };

            using (var preview = new PrintPreviewDialog())
            {
                preview.Document = pd;
                preview.Width = 700;
                preview.Height = 850;
                preview.Text = $"Print Preview — TXN-{_lastTransactionID:D4}";
                preview.ShowDialog();
            }
        }

        private void btnOrderHistory_Click(object sender, EventArgs e)
        {
            using (SqlConnection conn = new SqlConnection(connStr))
            {
                conn.Open();

                string sql = @"SELECT t.TransactionID, t.TotalAmount, t.PaymentMethod
                               FROM Transactions t
                               WHERE t.UserID = @uid
                               ORDER BY t.TransactionID DESC";

                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@uid", _userID);
                var rdr = cmd.ExecuteReader();

                string history = $"📋  Order History — {_username}\n";
                history += "══════════════════════════════\n";

                bool any = false;
                while (rdr.Read())
                {
                    any = true;
                    int txId = rdr.GetInt32(0);
                    decimal total = rdr.GetDecimal(1);
                    string payment = rdr.GetString(2);

                    history += $"  TXN-{txId:D4}\n";
                    history += $"  Amount:   ₱ {total:N2}\n";
                    history += $"  Payment:  {payment}\n";
                    history += "  ──────────────────────────\n";
                }

                if (!any)
                    history += "  No orders placed yet.\n";

                history += "══════════════════════════════";

                MessageBox.Show(history, "My Order History",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }


        private void btnClearCart_Click(object sender, EventArgs e)
        {
            if (cartItems.Count == 0) return;

            if (MessageBox.Show("Clear all items from cart?", "Confirm",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                cartItems.Clear();
                UpdateCartCount();
                RefreshCartPanel();
                ApplyFilters();
            }
        }


        private void InitSearchDebounce()
        {
            _searchDebounce = new System.Windows.Forms.Timer();
            _searchDebounce.Interval = 350;
            _searchDebounce.Tick += (s, e) =>
            {
                _searchDebounce.Stop();
                ApplyFilters();
            };
        }

        private void ApplyFilters()
        {
            string search = txtSearch.Text.Trim().Length > 0 ? txtSearch.Text.Trim() : null;

            int? catId = null;
            if (cmbCategory.SelectedValue != null &&
                cmbCategory.SelectedValue != DBNull.Value &&
                int.TryParse(cmbCategory.SelectedValue.ToString(), out int id))
            {
                catId = id;
            }

            string sort = _cmbSort?.SelectedItem?.ToString() ?? "Default";

            LoadProductCards(search: search, categoryId: catId, sort: sort);
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            _searchDebounce.Stop();
            _searchDebounce.Start();
        }

        private void cmbCategory_SelectedIndexChanged(object sender, EventArgs e)
        {
            ApplyFilters();
        }


        private void btnLogout_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Log out?", "Confirm",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                new LoginForm().Show();
                this.Close();
            }
        }
    }
}