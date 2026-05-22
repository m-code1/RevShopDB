namespace RevShopDB_1
{
    partial class SalesForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(SalesForm));
            panelTop = new Panel();
            dtpTo = new DateTimePicker();
            btnRefresh = new Button();
            panel5 = new Panel();
            lblInvoiceNumber = new Label();
            labelCategory = new Label();
            cmbCategory = new ComboBox();
            txtSearch = new TextBox();
            picSearch = new PictureBox();
            flpProducts = new FlowLayoutPanel();
            dgvRecentSales1 = new DataGridView();
            colTxnID = new DataGridViewTextBoxColumn();
            colCustomer = new DataGridViewTextBoxColumn();
            colAmount = new DataGridViewTextBoxColumn();
            colPayment = new DataGridViewTextBoxColumn();
            colTime = new DataGridViewTextBoxColumn();
            colView = new DataGridViewButtonColumn();
            colVoid = new DataGridViewButtonColumn();
            labelRecentsalestoday = new Label();
            labelProductList = new Label();
            flpCartItems = new FlowLayoutPanel();
            lblOrderID = new Label();
            btnPay = new Button();
            btnClear = new Button();
            btnRemoveItem = new Button();
            lblChange = new Label();
            textCash = new TextBox();
            txtDiscount = new TextBox();
            lblTotal = new Label();
            lblSubtotal = new Label();
            panelRight = new Panel();
            orderPanel = new Panel();
            lblNameChange = new Label();
            lblNameTotal = new Label();
            lblNameSubtotal = new Label();
            lblCloseOrder = new Label();
            lblDiscount = new Label();
            labelCash = new Label();
            rbCard = new RadioButton();
            rbGCash = new RadioButton();
            rbCash = new RadioButton();
            txtCustomerName = new TextBox();
            lblCustomerName = new Label();
            lblOrderTitle = new Label();
            lblPayment = new Label();
            productDetailPanel = new Panel();
            btnDetailAddCart = new Button();
            lblCloseDetail = new Label();
            lblDetailStock = new Label();
            lblDetailPrice = new Label();
            lblDetailBrand = new Label();
            lblDetailName = new Label();
            picDetailImage = new PictureBox();
            lblDetailTitle = new Label();
            panelMain = new Panel();
            lblTotalProductCard = new Label();
            panelTop.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)picSearch).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvRecentSales1).BeginInit();
            panelRight.SuspendLayout();
            orderPanel.SuspendLayout();
            productDetailPanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)picDetailImage).BeginInit();
            panelMain.SuspendLayout();
            SuspendLayout();
            // 
            // panelTop
            // 
            panelTop.BackColor = Color.FromArgb(34, 33, 74);
            panelTop.Controls.Add(dtpTo);
            panelTop.Controls.Add(btnRefresh);
            panelTop.Controls.Add(panel5);
            panelTop.Controls.Add(lblInvoiceNumber);
            panelTop.Controls.Add(labelCategory);
            panelTop.Controls.Add(cmbCategory);
            panelTop.Controls.Add(txtSearch);
            panelTop.Controls.Add(picSearch);
            panelTop.Dock = DockStyle.Top;
            panelTop.Location = new Point(0, 0);
            panelTop.Name = "panelTop";
            panelTop.Size = new Size(1429, 71);
            panelTop.TabIndex = 1;
            // 
            // dtpTo
            // 
            dtpTo.Format = DateTimePickerFormat.Short;
            dtpTo.Location = new Point(723, 21);
            dtpTo.Name = "dtpTo";
            dtpTo.Size = new Size(135, 27);
            dtpTo.TabIndex = 16;
            // 
            // btnRefresh
            // 
            btnRefresh.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnRefresh.BackColor = Color.FromArgb(46, 196, 182);
            btnRefresh.FlatAppearance.BorderSize = 0;
            btnRefresh.FlatStyle = FlatStyle.Flat;
            btnRefresh.ForeColor = Color.FromArgb(18, 18, 32);
            btnRefresh.Location = new Point(1274, 19);
            btnRefresh.Name = "btnRefresh";
            btnRefresh.Size = new Size(122, 29);
            btnRefresh.TabIndex = 43;
            btnRefresh.Text = "Refresh";
            btnRefresh.UseVisualStyleBackColor = false;
            btnRefresh.Click += btnRefresh_Click;
            // 
            // panel5
            // 
            panel5.BackColor = Color.LightSeaGreen;
            panel5.Location = new Point(108, 49);
            panel5.Name = "panel5";
            panel5.Size = new Size(269, 2);
            panel5.TabIndex = 15;
            // 
            // lblInvoiceNumber
            // 
            lblInvoiceNumber.AutoSize = true;
            lblInvoiceNumber.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblInvoiceNumber.ForeColor = Color.White;
            lblInvoiceNumber.Location = new Point(907, 28);
            lblInvoiceNumber.Name = "lblInvoiceNumber";
            lblInvoiceNumber.Size = new Size(55, 20);
            lblInvoiceNumber.TabIndex = 13;
            lblInvoiceNumber.Text = "000123";
            // 
            // labelCategory
            // 
            labelCategory.AutoSize = true;
            labelCategory.ForeColor = Color.White;
            labelCategory.Location = new Point(461, 26);
            labelCategory.Name = "labelCategory";
            labelCategory.Size = new Size(72, 20);
            labelCategory.TabIndex = 11;
            labelCategory.Text = "Category:";
            // 
            // cmbCategory
            // 
            cmbCategory.BackColor = Color.FromArgb(34, 33, 74);
            cmbCategory.FlatStyle = FlatStyle.Flat;
            cmbCategory.ForeColor = Color.White;
            cmbCategory.FormattingEnabled = true;
            cmbCategory.Items.AddRange(new object[] { "Engine Components", "Suspension Systems", "Brake Systems", "Exhaust & Airflow System", "Cooling System", "ECU & Electronics Tuning", "Drivetrain & Transmission", "Maintenance & Fluids", "Aesthetics & Interior", "Maintenance & OEM", "Performance & Tuning", "Wheels & Tires", "asdfasdf" });
            cmbCategory.Location = new Point(539, 23);
            cmbCategory.Name = "cmbCategory";
            cmbCategory.Size = new Size(151, 28);
            cmbCategory.TabIndex = 10;
            cmbCategory.SelectedIndexChanged += cmbCategory_SelectedIndexChanged;
            // 
            // txtSearch
            // 
            txtSearch.BackColor = Color.FromArgb(34, 33, 74);
            txtSearch.BorderStyle = BorderStyle.None;
            txtSearch.ForeColor = Color.White;
            txtSearch.Location = new Point(112, 26);
            txtSearch.Name = "txtSearch";
            txtSearch.Size = new Size(275, 20);
            txtSearch.TabIndex = 9;
            txtSearch.TextChanged += txtSearch_TextChanged;
            // 
            // picSearch
            // 
            picSearch.Image = (Image)resources.GetObject("picSearch.Image");
            picSearch.Location = new Point(58, 20);
            picSearch.Name = "picSearch";
            picSearch.Size = new Size(48, 36);
            picSearch.SizeMode = PictureBoxSizeMode.Zoom;
            picSearch.TabIndex = 8;
            picSearch.TabStop = false;
            // 
            // flpProducts
            // 
            flpProducts.AutoScroll = true;
            flpProducts.Dock = DockStyle.Fill;
            flpProducts.Location = new Point(0, 337);
            flpProducts.Name = "flpProducts";
            flpProducts.Size = new Size(923, 433);
            flpProducts.TabIndex = 44;
            // 
            // dgvRecentSales1
            // 
            dgvRecentSales1.AllowUserToAddRows = false;
            dgvRecentSales1.AllowUserToDeleteRows = false;
            dgvRecentSales1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvRecentSales1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvRecentSales1.Columns.AddRange(new DataGridViewColumn[] { colTxnID, colCustomer, colAmount, colPayment, colTime, colView, colVoid });
            dgvRecentSales1.Location = new Point(44, 55);
            dgvRecentSales1.Name = "dgvRecentSales1";
            dgvRecentSales1.ReadOnly = true;
            dgvRecentSales1.RowHeadersWidth = 51;
            dgvRecentSales1.Size = new Size(560, 138);
            dgvRecentSales1.TabIndex = 42;
            // 
            // colTxnID
            // 
            colTxnID.HeaderText = "TxnID";
            colTxnID.MinimumWidth = 6;
            colTxnID.Name = "colTxnID";
            colTxnID.ReadOnly = true;
            colTxnID.Visible = false;
            // 
            // colCustomer
            // 
            colCustomer.HeaderText = "Customer";
            colCustomer.MinimumWidth = 6;
            colCustomer.Name = "colCustomer";
            colCustomer.ReadOnly = true;
            colCustomer.Visible = false;
            // 
            // colAmount
            // 
            colAmount.HeaderText = "Amount";
            colAmount.MinimumWidth = 6;
            colAmount.Name = "colAmount";
            colAmount.ReadOnly = true;
            colAmount.Visible = false;
            // 
            // colPayment
            // 
            colPayment.HeaderText = "Payment";
            colPayment.MinimumWidth = 6;
            colPayment.Name = "colPayment";
            colPayment.ReadOnly = true;
            colPayment.Visible = false;
            // 
            // colTime
            // 
            colTime.HeaderText = "Time";
            colTime.MinimumWidth = 6;
            colTime.Name = "colTime";
            colTime.ReadOnly = true;
            colTime.Visible = false;
            // 
            // colView
            // 
            colView.HeaderText = "View";
            colView.MinimumWidth = 6;
            colView.Name = "colView";
            colView.ReadOnly = true;
            colView.Visible = false;
            // 
            // colVoid
            // 
            colVoid.HeaderText = "Void";
            colVoid.MinimumWidth = 6;
            colVoid.Name = "colVoid";
            colVoid.ReadOnly = true;
            colVoid.Visible = false;
            // 
            // labelRecentsalestoday
            // 
            labelRecentsalestoday.AutoSize = true;
            labelRecentsalestoday.ForeColor = Color.White;
            labelRecentsalestoday.Location = new Point(44, 32);
            labelRecentsalestoday.Name = "labelRecentsalestoday";
            labelRecentsalestoday.Size = new Size(157, 20);
            labelRecentsalestoday.TabIndex = 41;
            labelRecentsalestoday.Text = "RECENT SALES TODAY";
            // 
            // labelProductList
            // 
            labelProductList.AutoSize = true;
            labelProductList.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            labelProductList.ForeColor = Color.White;
            labelProductList.Location = new Point(44, 221);
            labelProductList.Name = "labelProductList";
            labelProductList.Size = new Size(108, 20);
            labelProductList.TabIndex = 40;
            labelProductList.Text = "PRODUCT LIST";
            // 
            // flpCartItems
            // 
            flpCartItems.Location = new Point(25, 275);
            flpCartItems.Name = "flpCartItems";
            flpCartItems.Size = new Size(422, 111);
            flpCartItems.TabIndex = 45;
            // 
            // lblOrderID
            // 
            lblOrderID.AutoSize = true;
            lblOrderID.ForeColor = Color.White;
            lblOrderID.Location = new Point(384, 252);
            lblOrderID.Name = "lblOrderID";
            lblOrderID.Size = new Size(89, 20);
            lblOrderID.TabIndex = 27;
            lblOrderID.Text = "Order ID: 76";
            // 
            // btnPay
            // 
            btnPay.BackColor = Color.FromArgb(46, 196, 182);
            btnPay.FlatAppearance.BorderSize = 0;
            btnPay.FlatStyle = FlatStyle.Flat;
            btnPay.ForeColor = Color.White;
            btnPay.Location = new Point(78, 604);
            btnPay.Name = "btnPay";
            btnPay.Size = new Size(274, 29);
            btnPay.TabIndex = 39;
            btnPay.Text = "PAY NOW";
            btnPay.UseVisualStyleBackColor = false;
            btnPay.Click += btnPay_Click;
            // 
            // btnClear
            // 
            btnClear.BackColor = Color.FromArgb(255, 159, 67);
            btnClear.FlatAppearance.BorderSize = 0;
            btnClear.FlatStyle = FlatStyle.Flat;
            btnClear.ForeColor = Color.White;
            btnClear.Location = new Point(218, 639);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(134, 29);
            btnClear.TabIndex = 38;
            btnClear.Text = "CLEAR";
            btnClear.UseVisualStyleBackColor = false;
            btnClear.Click += btnClear_Click;
            // 
            // btnRemoveItem
            // 
            btnRemoveItem.BackColor = Color.FromArgb(231, 29, 54);
            btnRemoveItem.FlatAppearance.BorderSize = 0;
            btnRemoveItem.FlatStyle = FlatStyle.Flat;
            btnRemoveItem.ForeColor = Color.White;
            btnRemoveItem.Location = new Point(78, 639);
            btnRemoveItem.Name = "btnRemoveItem";
            btnRemoveItem.Size = new Size(134, 29);
            btnRemoveItem.TabIndex = 37;
            btnRemoveItem.Text = "REMOVE ITEM";
            btnRemoveItem.UseVisualStyleBackColor = false;
            btnRemoveItem.Click += btnRemoveItem_Click;
            // 
            // lblChange
            // 
            lblChange.AutoSize = true;
            lblChange.ForeColor = Color.FromArgb(46, 204, 113);
            lblChange.Location = new Point(199, 551);
            lblChange.Name = "lblChange";
            lblChange.Size = new Size(45, 20);
            lblChange.TabIndex = 34;
            lblChange.Text = "₱0,00";
            // 
            // textCash
            // 
            textCash.BackColor = Color.FromArgb(20, 20, 40);
            textCash.BorderStyle = BorderStyle.None;
            textCash.ForeColor = Color.White;
            textCash.Location = new Point(300, 415);
            textCash.Name = "textCash";
            textCash.PlaceholderText = "Cash e.g. 5000";
            textCash.Size = new Size(133, 20);
            textCash.TabIndex = 33;
            textCash.TextChanged += textCash_TextChanged;
            // 
            // txtDiscount
            // 
            txtDiscount.BackColor = Color.FromArgb(20, 20, 40);
            txtDiscount.BorderStyle = BorderStyle.None;
            txtDiscount.ForeColor = Color.White;
            txtDiscount.Location = new Point(300, 469);
            txtDiscount.Name = "txtDiscount";
            txtDiscount.PlaceholderText = "Discount ₱";
            txtDiscount.Size = new Size(133, 20);
            txtDiscount.TabIndex = 28;
            txtDiscount.TextChanged += txtDiscount_TextChanged;
            // 
            // lblTotal
            // 
            lblTotal.AutoSize = true;
            lblTotal.ForeColor = Color.FromArgb(255, 159, 67);
            lblTotal.Location = new Point(199, 531);
            lblTotal.Name = "lblTotal";
            lblTotal.Size = new Size(45, 20);
            lblTotal.TabIndex = 31;
            lblTotal.Text = "₱0,00";
            // 
            // lblSubtotal
            // 
            lblSubtotal.AutoSize = true;
            lblSubtotal.ForeColor = Color.White;
            lblSubtotal.Location = new Point(199, 511);
            lblSubtotal.Name = "lblSubtotal";
            lblSubtotal.Size = new Size(45, 20);
            lblSubtotal.TabIndex = 29;
            lblSubtotal.Text = "₱0,00";
            // 
            // panelRight
            // 
            panelRight.Controls.Add(orderPanel);
            panelRight.Dock = DockStyle.Right;
            panelRight.Location = new Point(923, 71);
            panelRight.Name = "panelRight";
            panelRight.Size = new Size(506, 699);
            panelRight.TabIndex = 26;
            // 
            // orderPanel
            // 
            orderPanel.AutoScroll = true;
            orderPanel.Controls.Add(lblNameChange);
            orderPanel.Controls.Add(lblNameTotal);
            orderPanel.Controls.Add(lblNameSubtotal);
            orderPanel.Controls.Add(lblCloseOrder);
            orderPanel.Controls.Add(lblDiscount);
            orderPanel.Controls.Add(labelCash);
            orderPanel.Controls.Add(rbCard);
            orderPanel.Controls.Add(rbGCash);
            orderPanel.Controls.Add(rbCash);
            orderPanel.Controls.Add(txtCustomerName);
            orderPanel.Controls.Add(lblCustomerName);
            orderPanel.Controls.Add(lblOrderTitle);
            orderPanel.Controls.Add(flpCartItems);
            orderPanel.Controls.Add(lblPayment);
            orderPanel.Controls.Add(productDetailPanel);
            orderPanel.Controls.Add(btnRemoveItem);
            orderPanel.Controls.Add(btnPay);
            orderPanel.Controls.Add(lblOrderID);
            orderPanel.Controls.Add(txtDiscount);
            orderPanel.Controls.Add(textCash);
            orderPanel.Controls.Add(lblSubtotal);
            orderPanel.Controls.Add(lblTotal);
            orderPanel.Controls.Add(btnClear);
            orderPanel.Controls.Add(lblChange);
            orderPanel.Dock = DockStyle.Fill;
            orderPanel.Location = new Point(0, 0);
            orderPanel.Name = "orderPanel";
            orderPanel.Size = new Size(506, 699);
            orderPanel.TabIndex = 1;
            // 
            // lblNameChange
            // 
            lblNameChange.AutoSize = true;
            lblNameChange.ForeColor = Color.FromArgb(106, 106, 154);
            lblNameChange.Location = new Point(34, 551);
            lblNameChange.Name = "lblNameChange";
            lblNameChange.Size = new Size(62, 20);
            lblNameChange.TabIndex = 62;
            lblNameChange.Text = "Change:";
            // 
            // lblNameTotal
            // 
            lblNameTotal.AutoSize = true;
            lblNameTotal.ForeColor = Color.FromArgb(106, 106, 154);
            lblNameTotal.Location = new Point(34, 531);
            lblNameTotal.Name = "lblNameTotal";
            lblNameTotal.Size = new Size(45, 20);
            lblNameTotal.TabIndex = 61;
            lblNameTotal.Text = "Total:";
            // 
            // lblNameSubtotal
            // 
            lblNameSubtotal.AutoSize = true;
            lblNameSubtotal.ForeColor = Color.FromArgb(106, 106, 154);
            lblNameSubtotal.Location = new Point(34, 511);
            lblNameSubtotal.Name = "lblNameSubtotal";
            lblNameSubtotal.Size = new Size(68, 20);
            lblNameSubtotal.TabIndex = 60;
            lblNameSubtotal.Text = "Subtotal:";
            // 
            // lblCloseOrder
            // 
            lblCloseOrder.AutoSize = true;
            lblCloseOrder.Cursor = Cursors.Hand;
            lblCloseOrder.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblCloseOrder.ForeColor = Color.Red;
            lblCloseOrder.Location = new Point(3, 252);
            lblCloseOrder.Name = "lblCloseOrder";
            lblCloseOrder.Size = new Size(22, 20);
            lblCloseOrder.TabIndex = 53;
            lblCloseOrder.Text = "✕";
            // 
            // lblDiscount
            // 
            lblDiscount.AutoSize = true;
            lblDiscount.ForeColor = Color.FromArgb(106, 106, 154);
            lblDiscount.Location = new Point(300, 444);
            lblDiscount.Name = "lblDiscount";
            lblDiscount.Size = new Size(67, 20);
            lblDiscount.TabIndex = 59;
            lblDiscount.Text = "Discount";
            // 
            // labelCash
            // 
            labelCash.AutoSize = true;
            labelCash.ForeColor = Color.FromArgb(106, 106, 154);
            labelCash.Location = new Point(302, 391);
            labelCash.Name = "labelCash";
            labelCash.Size = new Size(40, 20);
            labelCash.TabIndex = 58;
            labelCash.Text = "Cash";
            // 
            // rbCard
            // 
            rbCard.AutoSize = true;
            rbCard.ForeColor = Color.White;
            rbCard.Location = new Point(181, 465);
            rbCard.Name = "rbCard";
            rbCard.Size = new Size(61, 24);
            rbCard.TabIndex = 57;
            rbCard.Text = "Card";
            rbCard.UseVisualStyleBackColor = true;
            // 
            // rbGCash
            // 
            rbGCash.AutoSize = true;
            rbGCash.ForeColor = Color.White;
            rbGCash.Location = new Point(104, 465);
            rbGCash.Name = "rbGCash";
            rbGCash.Size = new Size(71, 24);
            rbGCash.TabIndex = 56;
            rbGCash.Text = "GCash";
            rbGCash.UseVisualStyleBackColor = true;
            // 
            // rbCash
            // 
            rbCash.AutoSize = true;
            rbCash.Checked = true;
            rbCash.ForeColor = Color.White;
            rbCash.Location = new Point(29, 465);
            rbCash.Name = "rbCash";
            rbCash.Size = new Size(61, 24);
            rbCash.TabIndex = 55;
            rbCash.TabStop = true;
            rbCash.Text = "Cash";
            rbCash.UseVisualStyleBackColor = true;
            // 
            // txtCustomerName
            // 
            txtCustomerName.BackColor = Color.FromArgb(20, 20, 40);
            txtCustomerName.Location = new Point(27, 412);
            txtCustomerName.Name = "txtCustomerName";
            txtCustomerName.PlaceholderText = "Walk-in / Enter name...";
            txtCustomerName.Size = new Size(194, 27);
            txtCustomerName.TabIndex = 54;
            // 
            // lblCustomerName
            // 
            lblCustomerName.AutoSize = true;
            lblCustomerName.ForeColor = Color.FromArgb(106, 106, 154);
            lblCustomerName.Location = new Point(25, 389);
            lblCustomerName.Name = "lblCustomerName";
            lblCustomerName.Size = new Size(116, 20);
            lblCustomerName.TabIndex = 53;
            lblCustomerName.Text = "Customer Name";
            // 
            // lblOrderTitle
            // 
            lblOrderTitle.AutoSize = true;
            lblOrderTitle.ForeColor = Color.FromArgb(46, 196, 182);
            lblOrderTitle.Location = new Point(34, 252);
            lblOrderTitle.Name = "lblOrderTitle";
            lblOrderTitle.Size = new Size(99, 20);
            lblOrderTitle.TabIndex = 46;
            lblOrderTitle.Text = "Current Order";
            // 
            // lblPayment
            // 
            lblPayment.AutoSize = true;
            lblPayment.ForeColor = Color.FromArgb(106, 106, 154);
            lblPayment.Location = new Point(25, 442);
            lblPayment.Name = "lblPayment";
            lblPayment.Size = new Size(121, 20);
            lblPayment.TabIndex = 54;
            lblPayment.Text = "Payment Method";
            // 
            // productDetailPanel
            // 
            productDetailPanel.Controls.Add(btnDetailAddCart);
            productDetailPanel.Controls.Add(lblCloseDetail);
            productDetailPanel.Controls.Add(lblDetailStock);
            productDetailPanel.Controls.Add(lblDetailPrice);
            productDetailPanel.Controls.Add(lblDetailBrand);
            productDetailPanel.Controls.Add(lblDetailName);
            productDetailPanel.Controls.Add(picDetailImage);
            productDetailPanel.Controls.Add(lblDetailTitle);
            productDetailPanel.Dock = DockStyle.Top;
            productDetailPanel.Location = new Point(0, 0);
            productDetailPanel.Name = "productDetailPanel";
            productDetailPanel.Size = new Size(506, 245);
            productDetailPanel.TabIndex = 0;
            productDetailPanel.Visible = false;
            // 
            // btnDetailAddCart
            // 
            btnDetailAddCart.BackColor = Color.FromArgb(83, 74, 183);
            btnDetailAddCart.FlatStyle = FlatStyle.Flat;
            btnDetailAddCart.Location = new Point(61, 199);
            btnDetailAddCart.Name = "btnDetailAddCart";
            btnDetailAddCart.Size = new Size(313, 29);
            btnDetailAddCart.TabIndex = 52;
            btnDetailAddCart.Text = "Add to Cart";
            btnDetailAddCart.UseVisualStyleBackColor = false;
            // 
            // lblCloseDetail
            // 
            lblCloseDetail.AutoSize = true;
            lblCloseDetail.Cursor = Cursors.Hand;
            lblCloseDetail.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblCloseDetail.ForeColor = Color.Red;
            lblCloseDetail.Location = new Point(12, 14);
            lblCloseDetail.Name = "lblCloseDetail";
            lblCloseDetail.Size = new Size(22, 20);
            lblCloseDetail.TabIndex = 51;
            lblCloseDetail.Text = "✕";
            // 
            // lblDetailStock
            // 
            lblDetailStock.AutoSize = true;
            lblDetailStock.ForeColor = Color.White;
            lblDetailStock.Location = new Point(192, 150);
            lblDetailStock.Name = "lblDetailStock";
            lblDetailStock.Size = new Size(48, 20);
            lblDetailStock.TabIndex = 50;
            lblDetailStock.Text = "Stock:";
            // 
            // lblDetailPrice
            // 
            lblDetailPrice.AutoSize = true;
            lblDetailPrice.ForeColor = Color.White;
            lblDetailPrice.Location = new Point(192, 118);
            lblDetailPrice.Name = "lblDetailPrice";
            lblDetailPrice.Size = new Size(44, 20);
            lblDetailPrice.TabIndex = 49;
            lblDetailPrice.Text = "Price:";
            // 
            // lblDetailBrand
            // 
            lblDetailBrand.AutoSize = true;
            lblDetailBrand.ForeColor = Color.White;
            lblDetailBrand.Location = new Point(192, 85);
            lblDetailBrand.Name = "lblDetailBrand";
            lblDetailBrand.Size = new Size(51, 20);
            lblDetailBrand.TabIndex = 48;
            lblDetailBrand.Text = "Brand:";
            // 
            // lblDetailName
            // 
            lblDetailName.AutoSize = true;
            lblDetailName.ForeColor = Color.White;
            lblDetailName.Location = new Point(192, 55);
            lblDetailName.Name = "lblDetailName";
            lblDetailName.Size = new Size(52, 20);
            lblDetailName.TabIndex = 46;
            lblDetailName.Text = "Name:";
            // 
            // picDetailImage
            // 
            picDetailImage.Location = new Point(25, 55);
            picDetailImage.Name = "picDetailImage";
            picDetailImage.Size = new Size(150, 126);
            picDetailImage.TabIndex = 47;
            picDetailImage.TabStop = false;
            // 
            // lblDetailTitle
            // 
            lblDetailTitle.AutoSize = true;
            lblDetailTitle.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblDetailTitle.ForeColor = Color.FromArgb(133, 183, 235);
            lblDetailTitle.Location = new Point(61, 14);
            lblDetailTitle.Name = "lblDetailTitle";
            lblDetailTitle.Size = new Size(116, 20);
            lblDetailTitle.TabIndex = 46;
            lblDetailTitle.Text = "Product Details";
            // 
            // panelMain
            // 
            panelMain.Controls.Add(lblTotalProductCard);
            panelMain.Controls.Add(labelRecentsalestoday);
            panelMain.Controls.Add(dgvRecentSales1);
            panelMain.Controls.Add(labelProductList);
            panelMain.Dock = DockStyle.Top;
            panelMain.Location = new Point(0, 71);
            panelMain.Name = "panelMain";
            panelMain.Size = new Size(923, 266);
            panelMain.TabIndex = 27;
            // 
            // lblTotalProductCard
            // 
            lblTotalProductCard.AutoSize = true;
            lblTotalProductCard.ForeColor = Color.White;
            lblTotalProductCard.Location = new Point(44, 241);
            lblTotalProductCard.Name = "lblTotalProductCard";
            lblTotalProductCard.Size = new Size(112, 20);
            lblTotalProductCard.TabIndex = 46;
            lblTotalProductCard.Text = "Total Product: 0";
            // 
            // SalesForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(31, 34, 61);
            ClientSize = new Size(1429, 770);
            Controls.Add(flpProducts);
            Controls.Add(panelMain);
            Controls.Add(panelRight);
            Controls.Add(panelTop);
            FormBorderStyle = FormBorderStyle.None;
            Name = "SalesForm";
            Text = "SalesForm";
            Load += SalesForm_Load;
            panelTop.ResumeLayout(false);
            panelTop.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)picSearch).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvRecentSales1).EndInit();
            panelRight.ResumeLayout(false);
            orderPanel.ResumeLayout(false);
            orderPanel.PerformLayout();
            productDetailPanel.ResumeLayout(false);
            productDetailPanel.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)picDetailImage).EndInit();
            panelMain.ResumeLayout(false);
            panelMain.PerformLayout();
            ResumeLayout(false);
        }

        #endregion
        private Panel panelTop;
        private TextBox txtSearch;
        private PictureBox picSearch;
        private Label labelCategory;
        private ComboBox cmbCategory;
        private Label lblInvoiceNumber;
        private Label labelProductList;
        private Label lblOrderID;
        private Button btnPay;
        private Button btnClear;
        private Button btnRemoveItem;
        private Label lblChange;
        private TextBox textCash;
        private TextBox txtDiscount;
        private Label lblTotal;
        private Label lblSubtotal;
        private Panel panel5;
        private DataGridView dgvRecentSales1;
        private Label labelRecentsalestoday;
        private Button btnRefresh;
        private DateTimePicker dtpTo;
        private FlowLayoutPanel flpProducts;
        private FlowLayoutPanel flpCartItems;
        private Panel panelRight;
        private Panel panelMain;
        private Panel productDetailPanel;
        private Panel orderPanel;
        private Label lblTotalProductCard;
        private Label lblCloseDetail;
        private Label lblDetailStock;
        private Label lblDetailPrice;
        private Label lblDetailBrand;
        private Label lblDetailName;
        private PictureBox picDetailImage;
        private Label lblDetailTitle;
        private Button btnDetailAddCart;
        private TextBox txtCustomerName;
        private Label lblCustomerName;
        private Label lblOrderTitle;
        private Label lblPayment;
        private RadioButton rbCard;
        private RadioButton rbGCash;
        private RadioButton rbCash;
        private Label lblDiscount;
        private Label labelCash;
        private DataGridViewTextBoxColumn colTxnID;
        private DataGridViewTextBoxColumn colCustomer;
        private DataGridViewTextBoxColumn colAmount;
        private DataGridViewTextBoxColumn colPayment;
        private DataGridViewTextBoxColumn colTime;
        private DataGridViewButtonColumn colView;
        private DataGridViewButtonColumn colVoid;
        private Label lblCloseOrder;
        private Label lblNameChange;
        private Label lblNameTotal;
        private Label lblNameSubtotal;
    }
}