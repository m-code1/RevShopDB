namespace RevShopDB_1
{
    partial class StaffForm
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
            components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(StaffForm));
            panelNav = new Panel();
            btnLogout = new Button();
            lblDateTime = new Label();
            lblCashier = new Label();
            lblInvoice = new Label();
            label2 = new Label();
            lblCartBadge = new Label();
            picCart = new PictureBox();
            lblTitle = new Label();
            picClose = new PictureBox();
            panel5 = new Panel();
            txtSearch = new TextBox();
            picSearch = new PictureBox();
            cmbCategory = new ComboBox();
            label4 = new Label();
            rbCard = new RadioButton();
            rbGCash = new RadioButton();
            rbCash = new RadioButton();
            btnbtnCheckout = new Button();
            btnClearCart = new Button();
            btnPrint = new Button();
            lblChange = new Label();
            lblTotal = new Label();
            lblCartTitle = new Label();
            timer1 = new System.Windows.Forms.Timer(components);
            panelSearch = new Panel();
            lblShortcut = new Label();
            btnInventory = new Button();
            cartPanel = new Panel();
            label8 = new Label();
            label7 = new Label();
            label6 = new Label();
            label5 = new Label();
            label3 = new Label();
            label1 = new Label();
            btnApplyDiscount = new Button();
            txtCashTendered = new TextBox();
            txtDiscount = new TextBox();
            txtCustomerName = new TextBox();
            flpCartItems = new FlowLayoutPanel();
            lblCloseCart = new Label();
            inventoryPanelLeft = new Panel();
            lblDetailStock = new Label();
            lblDetailPrice = new Label();
            lblDetailCat = new Label();
            lblDetailBrand = new Label();
            lblDetailName = new Label();
            picDetailImage = new PictureBox();
            lblCloseInvLeft = new Label();
            lblProductDetails = new Label();
            inventoryPanel = new Panel();
            lblInStock = new Label();
            lblLowStock = new Label();
            lblOutOfStock = new Label();
            dgvInventory = new DataGridView();
            lblCloseInventory = new Label();
            lblInventoryTitle = new Label();
            dgvSales = new DataGridView();
            Column1 = new DataGridViewTextBoxColumn();
            Column2 = new DataGridViewTextBoxColumn();
            Column3 = new DataGridViewTextBoxColumn();
            Column4 = new DataGridViewTextBoxColumn();
            Column5 = new DataGridViewTextBoxColumn();
            Column6 = new DataGridViewTextBoxColumn();
            colView = new DataGridViewButtonColumn();
            colVoid = new DataGridViewButtonColumn();
            lblRecentSales = new Label();
            flpProducts = new FlowLayoutPanel();
            lblProdCount = new Label();
            panelMain = new Panel();
            pictureBox1 = new PictureBox();
            lblShiftTotal = new Label();
            btnExportCSV = new Button();
            txtTxnSearch = new TextBox();
            panelNav.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)picCart).BeginInit();
            ((System.ComponentModel.ISupportInitialize)picClose).BeginInit();
            ((System.ComponentModel.ISupportInitialize)picSearch).BeginInit();
            panelSearch.SuspendLayout();
            cartPanel.SuspendLayout();
            inventoryPanelLeft.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)picDetailImage).BeginInit();
            inventoryPanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvInventory).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvSales).BeginInit();
            panelMain.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // panelNav
            // 
            panelNav.BackColor = Color.FromArgb(8, 8, 24);
            panelNav.Controls.Add(btnLogout);
            panelNav.Controls.Add(lblDateTime);
            panelNav.Controls.Add(lblCashier);
            panelNav.Controls.Add(lblInvoice);
            panelNav.Controls.Add(label2);
            panelNav.Controls.Add(lblCartBadge);
            panelNav.Controls.Add(picCart);
            panelNav.Controls.Add(lblTitle);
            panelNav.Controls.Add(picClose);
            panelNav.Dock = DockStyle.Top;
            panelNav.Location = new Point(0, 0);
            panelNav.Name = "panelNav";
            panelNav.Size = new Size(1382, 50);
            panelNav.TabIndex = 1;
            // 
            // btnLogout
            // 
            btnLogout.BackColor = Color.FromArgb(122, 26, 26);
            btnLogout.FlatStyle = FlatStyle.Flat;
            btnLogout.ForeColor = Color.White;
            btnLogout.Location = new Point(1298, 13);
            btnLogout.Name = "btnLogout";
            btnLogout.Size = new Size(74, 29);
            btnLogout.TabIndex = 57;
            btnLogout.Text = "Logout";
            btnLogout.UseVisualStyleBackColor = false;
            btnLogout.Click += btnLogout_Click;
            // 
            // lblDateTime
            // 
            lblDateTime.AutoSize = true;
            lblDateTime.BackColor = Color.Transparent;
            lblDateTime.ForeColor = Color.White;
            lblDateTime.Location = new Point(970, 18);
            lblDateTime.Name = "lblDateTime";
            lblDateTime.Size = new Size(141, 20);
            lblDateTime.TabIndex = 15;
            lblDateTime.Text = "04/27/2026 8:00 Pm";
            // 
            // lblCashier
            // 
            lblCashier.AutoSize = true;
            lblCashier.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblCashier.ForeColor = Color.White;
            lblCashier.Location = new Point(87, 11);
            lblCashier.Name = "lblCashier";
            lblCashier.Size = new Size(139, 28);
            lblCashier.TabIndex = 16;
            lblCashier.Text = "Cashier: Staff";
            // 
            // lblInvoice
            // 
            lblInvoice.AutoSize = true;
            lblInvoice.ForeColor = Color.White;
            lblInvoice.Location = new Point(835, 18);
            lblInvoice.Name = "lblInvoice";
            lblInvoice.Size = new Size(118, 20);
            lblInvoice.TabIndex = 14;
            lblInvoice.Text = " Invoice #XXXXX";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.ForeColor = Color.White;
            label2.Location = new Point(1235, 17);
            label2.Name = "label2";
            label2.Size = new Size(46, 23);
            label2.TabIndex = 15;
            label2.Text = "Staff";
            // 
            // lblCartBadge
            // 
            lblCartBadge.AutoSize = true;
            lblCartBadge.Cursor = Cursors.Hand;
            lblCartBadge.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblCartBadge.ForeColor = Color.White;
            lblCartBadge.Location = new Point(1160, 18);
            lblCartBadge.Name = "lblCartBadge";
            lblCartBadge.Size = new Size(59, 20);
            lblCartBadge.TabIndex = 51;
            lblCartBadge.Text = "Cart (0)";
            lblCartBadge.TextAlign = ContentAlignment.MiddleRight;
            lblCartBadge.Click += lblCartCount_Click;
            // 
            // picCart
            // 
            picCart.BackColor = Color.Transparent;
            picCart.Image = (Image)resources.GetObject("picCart.Image");
            picCart.Location = new Point(1124, 14);
            picCart.Name = "picCart";
            picCart.Size = new Size(28, 27);
            picCart.SizeMode = PictureBoxSizeMode.Zoom;
            picCart.TabIndex = 50;
            picCart.TabStop = false;
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTitle.ForeColor = Color.FromArgb(46, 196, 182);
            lblTitle.Location = new Point(492, 4);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(170, 38);
            lblTitle.TabIndex = 14;
            lblTitle.Text = "RevShopDB";
            // 
            // picClose
            // 
            picClose.Image = (Image)resources.GetObject("picClose.Image");
            picClose.Location = new Point(31, 8);
            picClose.Name = "picClose";
            picClose.Size = new Size(38, 33);
            picClose.SizeMode = PictureBoxSizeMode.Zoom;
            picClose.TabIndex = 12;
            picClose.TabStop = false;
            picClose.Click += picClose_Click;
            // 
            // panel5
            // 
            panel5.BackColor = Color.LightSeaGreen;
            panel5.Location = new Point(75, 37);
            panel5.Name = "panel5";
            panel5.Size = new Size(299, 2);
            panel5.TabIndex = 10;
            // 
            // txtSearch
            // 
            txtSearch.BackColor = Color.FromArgb(34, 33, 74);
            txtSearch.BorderStyle = BorderStyle.None;
            txtSearch.ForeColor = Color.White;
            txtSearch.Location = new Point(77, 14);
            txtSearch.Name = "txtSearch";
            txtSearch.PlaceholderText = "Search products...";
            txtSearch.Size = new Size(291, 20);
            txtSearch.TabIndex = 9;
            txtSearch.TextChanged += txtSearch_TextChanged;
            // 
            // picSearch
            // 
            picSearch.Image = (Image)resources.GetObject("picSearch.Image");
            picSearch.Location = new Point(22, 5);
            picSearch.Name = "picSearch";
            picSearch.Size = new Size(48, 36);
            picSearch.SizeMode = PictureBoxSizeMode.Zoom;
            picSearch.TabIndex = 8;
            picSearch.TabStop = false;
            // 
            // cmbCategory
            // 
            cmbCategory.BackColor = Color.FromArgb(34, 33, 74);
            cmbCategory.FlatStyle = FlatStyle.Flat;
            cmbCategory.ForeColor = Color.White;
            cmbCategory.FormattingEnabled = true;
            cmbCategory.Items.AddRange(new object[] { "All", "Engine Components", "Suspension Systems", "Brake Systems", "Exhaust & Airflow System", "Cooling System", "ECU & Electronics Tuning", "Drivetrain & Transmission", "Maintenance & Fluids", "Aesthetics & Interior", "Maintenance & OEM", "Performance & Tuning", "Wheels & Tires" });
            cmbCategory.Location = new Point(499, 10);
            cmbCategory.Name = "cmbCategory";
            cmbCategory.Size = new Size(193, 28);
            cmbCategory.TabIndex = 12;
            cmbCategory.SelectedIndexChanged += cmbCategory_SelectedIndexChanged;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.ForeColor = Color.White;
            label4.Location = new Point(421, 13);
            label4.Name = "label4";
            label4.Size = new Size(72, 20);
            label4.TabIndex = 11;
            label4.Text = "Category:";
            // 
            // rbCard
            // 
            rbCard.AutoSize = true;
            rbCard.ForeColor = Color.White;
            rbCard.Location = new Point(249, 381);
            rbCard.Name = "rbCard";
            rbCard.Size = new Size(61, 24);
            rbCard.TabIndex = 66;
            rbCard.Text = "Card";
            rbCard.UseVisualStyleBackColor = true;
            // 
            // rbGCash
            // 
            rbGCash.AutoSize = true;
            rbGCash.ForeColor = Color.White;
            rbGCash.Location = new Point(315, 381);
            rbGCash.Name = "rbGCash";
            rbGCash.Size = new Size(71, 24);
            rbGCash.TabIndex = 65;
            rbGCash.Text = "GCash";
            rbGCash.UseVisualStyleBackColor = true;
            // 
            // rbCash
            // 
            rbCash.AutoSize = true;
            rbCash.Checked = true;
            rbCash.ForeColor = Color.White;
            rbCash.Location = new Point(181, 381);
            rbCash.Name = "rbCash";
            rbCash.Size = new Size(61, 24);
            rbCash.TabIndex = 64;
            rbCash.TabStop = true;
            rbCash.Text = "Cash";
            rbCash.UseVisualStyleBackColor = true;
            // 
            // btnbtnCheckout
            // 
            btnbtnCheckout.BackColor = Color.FromArgb(46, 196, 182);
            btnbtnCheckout.FlatAppearance.BorderSize = 0;
            btnbtnCheckout.FlatStyle = FlatStyle.Flat;
            btnbtnCheckout.ForeColor = Color.White;
            btnbtnCheckout.Location = new Point(55, 560);
            btnbtnCheckout.Name = "btnbtnCheckout";
            btnbtnCheckout.Size = new Size(132, 29);
            btnbtnCheckout.TabIndex = 62;
            btnbtnCheckout.Text = "CHECKOUT";
            btnbtnCheckout.UseVisualStyleBackColor = false;
            btnbtnCheckout.Click += btnbtnCheckout_Click;
            // 
            // btnClearCart
            // 
            btnClearCart.BackColor = Color.FromArgb(122, 26, 26);
            btnClearCart.FlatAppearance.BorderSize = 0;
            btnClearCart.FlatStyle = FlatStyle.Flat;
            btnClearCart.ForeColor = Color.White;
            btnClearCart.Location = new Point(53, 595);
            btnClearCart.Name = "btnClearCart";
            btnClearCart.Size = new Size(272, 29);
            btnClearCart.TabIndex = 61;
            btnClearCart.Text = "CLEAR CART";
            btnClearCart.UseVisualStyleBackColor = false;
            btnClearCart.Click += btnClearCart_Click;
            // 
            // btnPrint
            // 
            btnPrint.BackColor = Color.FromArgb(103, 123, 142);
            btnPrint.FlatAppearance.BorderSize = 0;
            btnPrint.FlatStyle = FlatStyle.Flat;
            btnPrint.ForeColor = Color.White;
            btnPrint.Location = new Point(193, 560);
            btnPrint.Name = "btnPrint";
            btnPrint.Size = new Size(132, 29);
            btnPrint.TabIndex = 59;
            btnPrint.Text = "PRINT";
            btnPrint.UseVisualStyleBackColor = false;
            btnPrint.Click += btnPrint_Click;
            // 
            // lblChange
            // 
            lblChange.AutoSize = true;
            lblChange.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblChange.ForeColor = Color.White;
            lblChange.Location = new Point(136, 479);
            lblChange.Name = "lblChange";
            lblChange.Size = new Size(51, 23);
            lblChange.TabIndex = 51;
            lblChange.Text = "₱0,00";
            // 
            // lblTotal
            // 
            lblTotal.AutoSize = true;
            lblTotal.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblTotal.ForeColor = Color.White;
            lblTotal.Location = new Point(136, 505);
            lblTotal.Name = "lblTotal";
            lblTotal.Size = new Size(51, 23);
            lblTotal.TabIndex = 48;
            lblTotal.Text = "₱0,00";
            // 
            // lblCartTitle
            // 
            lblCartTitle.AutoSize = true;
            lblCartTitle.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblCartTitle.ForeColor = Color.FromArgb(255, 159, 67);
            lblCartTitle.Location = new Point(62, 17);
            lblCartTitle.Name = "lblCartTitle";
            lblCartTitle.Size = new Size(115, 20);
            lblCartTitle.TabIndex = 1;
            lblCartTitle.Text = "CURRENT CART";
            // 
            // timer1
            // 
            timer1.Enabled = true;
            timer1.Interval = 1000;
            timer1.Tick += timer1_Tick;
            // 
            // panelSearch
            // 
            panelSearch.Controls.Add(lblShortcut);
            panelSearch.Controls.Add(btnInventory);
            panelSearch.Controls.Add(picSearch);
            panelSearch.Controls.Add(txtSearch);
            panelSearch.Controls.Add(panel5);
            panelSearch.Controls.Add(label4);
            panelSearch.Controls.Add(cmbCategory);
            panelSearch.Dock = DockStyle.Top;
            panelSearch.Location = new Point(0, 50);
            panelSearch.Name = "panelSearch";
            panelSearch.Size = new Size(1382, 46);
            panelSearch.TabIndex = 0;
            // 
            // lblShortcut
            // 
            lblShortcut.AutoSize = true;
            lblShortcut.ForeColor = Color.FromArgb(85, 85, 85);
            lblShortcut.Location = new Point(709, 14);
            lblShortcut.Name = "lblShortcut";
            lblShortcut.Size = new Size(152, 20);
            lblShortcut.TabIndex = 52;
            lblShortcut.Text = "F12 = Quick Checkout";
            // 
            // btnInventory
            // 
            btnInventory.Location = new Point(890, 10);
            btnInventory.Name = "btnInventory";
            btnInventory.Size = new Size(142, 29);
            btnInventory.TabIndex = 16;
            btnInventory.Text = "Inventory";
            btnInventory.UseVisualStyleBackColor = true;
            btnInventory.Click += btnInventory_Click;
            // 
            // cartPanel
            // 
            cartPanel.BackColor = Color.FromArgb(18, 18, 32);
            cartPanel.Controls.Add(label8);
            cartPanel.Controls.Add(label7);
            cartPanel.Controls.Add(label6);
            cartPanel.Controls.Add(label5);
            cartPanel.Controls.Add(label3);
            cartPanel.Controls.Add(label1);
            cartPanel.Controls.Add(btnApplyDiscount);
            cartPanel.Controls.Add(txtCashTendered);
            cartPanel.Controls.Add(txtDiscount);
            cartPanel.Controls.Add(txtCustomerName);
            cartPanel.Controls.Add(flpCartItems);
            cartPanel.Controls.Add(lblCloseCart);
            cartPanel.Controls.Add(rbCard);
            cartPanel.Controls.Add(rbGCash);
            cartPanel.Controls.Add(lblCartTitle);
            cartPanel.Controls.Add(rbCash);
            cartPanel.Controls.Add(lblTotal);
            cartPanel.Controls.Add(btnbtnCheckout);
            cartPanel.Controls.Add(btnClearCart);
            cartPanel.Controls.Add(lblChange);
            cartPanel.Controls.Add(btnPrint);
            cartPanel.Dock = DockStyle.Right;
            cartPanel.Location = new Point(921, 96);
            cartPanel.Name = "cartPanel";
            cartPanel.Size = new Size(461, 657);
            cartPanel.TabIndex = 17;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.ForeColor = Color.White;
            label8.Location = new Point(51, 505);
            label8.Name = "label8";
            label8.Size = new Size(45, 20);
            label8.TabIndex = 78;
            label8.Text = "Total:";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.ForeColor = Color.White;
            label7.Location = new Point(49, 481);
            label7.Name = "label7";
            label7.Size = new Size(62, 20);
            label7.TabIndex = 77;
            label7.Text = "Change:";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.ForeColor = Color.White;
            label6.Location = new Point(49, 415);
            label6.Name = "label6";
            label6.Size = new Size(106, 20);
            label6.TabIndex = 76;
            label6.Text = "Cash Tendered";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.ForeColor = Color.White;
            label5.Location = new Point(45, 381);
            label5.Name = "label5";
            label5.Size = new Size(121, 20);
            label5.TabIndex = 75;
            label5.Text = "Payment Method";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.ForeColor = Color.White;
            label3.Location = new Point(49, 314);
            label3.Name = "label3";
            label3.Size = new Size(125, 20);
            label3.TabIndex = 74;
            label3.Text = "Discount / Promo";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.ForeColor = Color.White;
            label1.Location = new Point(49, 262);
            label1.Name = "label1";
            label1.Size = new Size(116, 20);
            label1.TabIndex = 73;
            label1.Text = "Customer Name";
            // 
            // btnApplyDiscount
            // 
            btnApplyDiscount.BackColor = Color.SlateBlue;
            btnApplyDiscount.FlatAppearance.BorderSize = 0;
            btnApplyDiscount.FlatStyle = FlatStyle.Flat;
            btnApplyDiscount.ForeColor = Color.White;
            btnApplyDiscount.Location = new Point(212, 337);
            btnApplyDiscount.Name = "btnApplyDiscount";
            btnApplyDiscount.Size = new Size(64, 27);
            btnApplyDiscount.TabIndex = 72;
            btnApplyDiscount.Text = "Apply";
            btnApplyDiscount.UseVisualStyleBackColor = false;
            btnApplyDiscount.Click += btnApplyDiscount_Click;
            // 
            // txtCashTendered
            // 
            txtCashTendered.Location = new Point(51, 438);
            txtCashTendered.Name = "txtCashTendered";
            txtCashTendered.PlaceholderText = "e.g. 2500";
            txtCashTendered.Size = new Size(157, 27);
            txtCashTendered.TabIndex = 71;
            // 
            // txtDiscount
            // 
            txtDiscount.Location = new Point(49, 337);
            txtDiscount.Name = "txtDiscount";
            txtDiscount.PlaceholderText = "Code or % off";
            txtDiscount.Size = new Size(157, 27);
            txtDiscount.TabIndex = 70;
            // 
            // txtCustomerName
            // 
            txtCustomerName.Location = new Point(53, 284);
            txtCustomerName.Name = "txtCustomerName";
            txtCustomerName.PlaceholderText = "Walk-in / Enter name...";
            txtCustomerName.Size = new Size(156, 27);
            txtCustomerName.TabIndex = 69;
            // 
            // flpCartItems
            // 
            flpCartItems.AutoScroll = true;
            flpCartItems.Location = new Point(53, 53);
            flpCartItems.Name = "flpCartItems";
            flpCartItems.Size = new Size(311, 200);
            flpCartItems.TabIndex = 68;
            // 
            // lblCloseCart
            // 
            lblCloseCart.AutoSize = true;
            lblCloseCart.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblCloseCart.ForeColor = Color.FromArgb(46, 196, 182);
            lblCloseCart.Location = new Point(4, 3);
            lblCloseCart.Name = "lblCloseCart";
            lblCloseCart.Size = new Size(44, 41);
            lblCloseCart.TabIndex = 67;
            lblCloseCart.Text = "✕";
            lblCloseCart.Click += lblCloseCart_Click;
            // 
            // inventoryPanelLeft
            // 
            inventoryPanelLeft.BackColor = Color.FromArgb(18, 18, 32);
            inventoryPanelLeft.Controls.Add(lblDetailStock);
            inventoryPanelLeft.Controls.Add(lblDetailPrice);
            inventoryPanelLeft.Controls.Add(lblDetailCat);
            inventoryPanelLeft.Controls.Add(lblDetailBrand);
            inventoryPanelLeft.Controls.Add(lblDetailName);
            inventoryPanelLeft.Controls.Add(picDetailImage);
            inventoryPanelLeft.Controls.Add(lblCloseInvLeft);
            inventoryPanelLeft.Controls.Add(lblProductDetails);
            inventoryPanelLeft.Dock = DockStyle.Left;
            inventoryPanelLeft.Location = new Point(0, 96);
            inventoryPanelLeft.Name = "inventoryPanelLeft";
            inventoryPanelLeft.Size = new Size(10, 657);
            inventoryPanelLeft.TabIndex = 18;
            // 
            // lblDetailStock
            // 
            lblDetailStock.AutoSize = true;
            lblDetailStock.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblDetailStock.ForeColor = Color.White;
            lblDetailStock.Location = new Point(54, 374);
            lblDetailStock.Name = "lblDetailStock";
            lblDetailStock.Size = new Size(68, 20);
            lblDetailStock.TabIndex = 74;
            lblDetailStock.Text = "In Stock:";
            lblDetailStock.TextAlign = ContentAlignment.MiddleRight;
            // 
            // lblDetailPrice
            // 
            lblDetailPrice.AutoSize = true;
            lblDetailPrice.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblDetailPrice.ForeColor = Color.White;
            lblDetailPrice.Location = new Point(54, 347);
            lblDetailPrice.Name = "lblDetailPrice";
            lblDetailPrice.Size = new Size(47, 20);
            lblDetailPrice.TabIndex = 73;
            lblDetailPrice.Text = "Price:";
            lblDetailPrice.TextAlign = ContentAlignment.MiddleRight;
            // 
            // lblDetailCat
            // 
            lblDetailCat.AutoSize = true;
            lblDetailCat.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblDetailCat.ForeColor = Color.White;
            lblDetailCat.Location = new Point(54, 314);
            lblDetailCat.Name = "lblDetailCat";
            lblDetailCat.Size = new Size(76, 20);
            lblDetailCat.TabIndex = 72;
            lblDetailCat.Text = "Category:";
            lblDetailCat.TextAlign = ContentAlignment.MiddleRight;
            // 
            // lblDetailBrand
            // 
            lblDetailBrand.AutoSize = true;
            lblDetailBrand.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblDetailBrand.ForeColor = Color.White;
            lblDetailBrand.Location = new Point(54, 281);
            lblDetailBrand.Name = "lblDetailBrand";
            lblDetailBrand.Size = new Size(54, 20);
            lblDetailBrand.TabIndex = 71;
            lblDetailBrand.Text = "Brand:";
            lblDetailBrand.TextAlign = ContentAlignment.MiddleRight;
            // 
            // lblDetailName
            // 
            lblDetailName.AutoSize = true;
            lblDetailName.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblDetailName.ForeColor = Color.White;
            lblDetailName.Location = new Point(54, 250);
            lblDetailName.Name = "lblDetailName";
            lblDetailName.Size = new Size(54, 20);
            lblDetailName.TabIndex = 70;
            lblDetailName.Text = "Name:";
            lblDetailName.TextAlign = ContentAlignment.MiddleRight;
            // 
            // picDetailImage
            // 
            picDetailImage.Location = new Point(52, 68);
            picDetailImage.Name = "picDetailImage";
            picDetailImage.Size = new Size(232, 169);
            picDetailImage.SizeMode = PictureBoxSizeMode.Zoom;
            picDetailImage.TabIndex = 69;
            picDetailImage.TabStop = false;
            // 
            // lblCloseInvLeft
            // 
            lblCloseInvLeft.AutoSize = true;
            lblCloseInvLeft.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblCloseInvLeft.ForeColor = Color.FromArgb(46, 196, 182);
            lblCloseInvLeft.Location = new Point(318, 3);
            lblCloseInvLeft.Name = "lblCloseInvLeft";
            lblCloseInvLeft.Size = new Size(44, 41);
            lblCloseInvLeft.TabIndex = 68;
            lblCloseInvLeft.Text = "✕";
            lblCloseInvLeft.Click += lblCloseInvLeft_Click;
            // 
            // lblProductDetails
            // 
            lblProductDetails.AutoSize = true;
            lblProductDetails.Font = new Font("Segoe UI Semibold", 10.8F, FontStyle.Bold);
            lblProductDetails.ForeColor = Color.White;
            lblProductDetails.Location = new Point(85, 37);
            lblProductDetails.Name = "lblProductDetails";
            lblProductDetails.Size = new Size(138, 25);
            lblProductDetails.TabIndex = 54;
            lblProductDetails.Text = "Product details";
            // 
            // inventoryPanel
            // 
            inventoryPanel.BackColor = Color.FromArgb(18, 18, 32);
            inventoryPanel.Controls.Add(lblInStock);
            inventoryPanel.Controls.Add(lblLowStock);
            inventoryPanel.Controls.Add(lblOutOfStock);
            inventoryPanel.Controls.Add(dgvInventory);
            inventoryPanel.Controls.Add(lblCloseInventory);
            inventoryPanel.Controls.Add(lblInventoryTitle);
            inventoryPanel.Dock = DockStyle.Bottom;
            inventoryPanel.Location = new Point(10, 743);
            inventoryPanel.Name = "inventoryPanel";
            inventoryPanel.Size = new Size(911, 10);
            inventoryPanel.TabIndex = 19;
            // 
            // lblInStock
            // 
            lblInStock.AutoSize = true;
            lblInStock.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblInStock.ForeColor = Color.White;
            lblInStock.Location = new Point(895, 168);
            lblInStock.Name = "lblInStock";
            lblInStock.Size = new Size(89, 20);
            lblInStock.TabIndex = 73;
            lblInStock.Text = "\U0001f7e2 In Stock";
            // 
            // lblLowStock
            // 
            lblLowStock.AutoSize = true;
            lblLowStock.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblLowStock.ForeColor = Color.White;
            lblLowStock.Location = new Point(895, 113);
            lblLowStock.Name = "lblLowStock";
            lblLowStock.Size = new Size(135, 20);
            lblLowStock.TabIndex = 72;
            lblLowStock.Text = "\U0001f7e0 Low Stock (<5)";
            // 
            // lblOutOfStock
            // 
            lblOutOfStock.AutoSize = true;
            lblOutOfStock.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblOutOfStock.ForeColor = Color.White;
            lblOutOfStock.Location = new Point(895, 57);
            lblOutOfStock.Name = "lblOutOfStock";
            lblOutOfStock.Size = new Size(119, 20);
            lblOutOfStock.TabIndex = 71;
            lblOutOfStock.Text = "🔴 Out of Stock";
            // 
            // dgvInventory
            // 
            dgvInventory.AllowUserToAddRows = false;
            dgvInventory.AllowUserToDeleteRows = false;
            dgvInventory.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvInventory.Location = new Point(65, 57);
            dgvInventory.Name = "dgvInventory";
            dgvInventory.ReadOnly = true;
            dgvInventory.RowHeadersWidth = 51;
            dgvInventory.Size = new Size(766, 274);
            dgvInventory.TabIndex = 70;
            // 
            // lblCloseInventory
            // 
            lblCloseInventory.AutoSize = true;
            lblCloseInventory.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblCloseInventory.ForeColor = Color.FromArgb(46, 196, 182);
            lblCloseInventory.Location = new Point(9, 7);
            lblCloseInventory.Name = "lblCloseInventory";
            lblCloseInventory.Size = new Size(44, 41);
            lblCloseInventory.TabIndex = 69;
            lblCloseInventory.Text = "✕";
            lblCloseInventory.Click += lblCloseInventory_Click;
            // 
            // lblInventoryTitle
            // 
            lblInventoryTitle.AutoSize = true;
            lblInventoryTitle.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblInventoryTitle.ForeColor = Color.White;
            lblInventoryTitle.Location = new Point(67, 21);
            lblInventoryTitle.Name = "lblInventoryTitle";
            lblInventoryTitle.Size = new Size(76, 20);
            lblInventoryTitle.TabIndex = 68;
            lblInventoryTitle.Text = "Inventory";
            // 
            // dgvSales
            // 
            dgvSales.AllowUserToAddRows = false;
            dgvSales.AllowUserToDeleteRows = false;
            dgvSales.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvSales.BackgroundColor = Color.FromArgb(20, 20, 40);
            dgvSales.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvSales.Columns.AddRange(new DataGridViewColumn[] { Column1, Column2, Column3, Column4, Column5, Column6, colView, colVoid });
            dgvSales.Location = new Point(44, 47);
            dgvSales.Name = "dgvSales";
            dgvSales.ReadOnly = true;
            dgvSales.RowHeadersWidth = 51;
            dgvSales.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvSales.Size = new Size(765, 153);
            dgvSales.TabIndex = 20;
            dgvSales.CellClick += dgvSales_CellClick;
            dgvSales.CellPainting += dgvSales_CellPainting;
            // 
            // Column1
            // 
            Column1.HeaderText = "TxnID";
            Column1.MinimumWidth = 6;
            Column1.Name = "Column1";
            Column1.ReadOnly = true;
            // 
            // Column2
            // 
            Column2.HeaderText = "Customer";
            Column2.MinimumWidth = 6;
            Column2.Name = "Column2";
            Column2.ReadOnly = true;
            // 
            // Column3
            // 
            Column3.HeaderText = "Amount";
            Column3.MinimumWidth = 6;
            Column3.Name = "Column3";
            Column3.ReadOnly = true;
            // 
            // Column4
            // 
            Column4.HeaderText = "Payment";
            Column4.MinimumWidth = 6;
            Column4.Name = "Column4";
            Column4.ReadOnly = true;
            // 
            // Column5
            // 
            Column5.HeaderText = "Time";
            Column5.MinimumWidth = 6;
            Column5.Name = "Column5";
            Column5.ReadOnly = true;
            // 
            // Column6
            // 
            Column6.HeaderText = "Actions";
            Column6.MinimumWidth = 6;
            Column6.Name = "Column6";
            Column6.ReadOnly = true;
            // 
            // colView
            // 
            colView.HeaderText = "View";
            colView.MinimumWidth = 6;
            colView.Name = "colView";
            colView.ReadOnly = true;
            // 
            // colVoid
            // 
            colVoid.HeaderText = "Void";
            colVoid.MinimumWidth = 6;
            colVoid.Name = "colVoid";
            colVoid.ReadOnly = true;
            // 
            // lblRecentSales
            // 
            lblRecentSales.AutoSize = true;
            lblRecentSales.Font = new Font("Segoe UI Semibold", 10.8F, FontStyle.Bold);
            lblRecentSales.ForeColor = Color.White;
            lblRecentSales.Location = new Point(44, 16);
            lblRecentSales.Name = "lblRecentSales";
            lblRecentSales.Size = new Size(169, 25);
            lblRecentSales.TabIndex = 53;
            lblRecentSales.Text = "Recent Sales Today";
            // 
            // flpProducts
            // 
            flpProducts.AutoScroll = true;
            flpProducts.BackColor = Color.FromArgb(14, 14, 30);
            flpProducts.Dock = DockStyle.Fill;
            flpProducts.Location = new Point(10, 352);
            flpProducts.Name = "flpProducts";
            flpProducts.Padding = new Padding(8);
            flpProducts.Size = new Size(911, 391);
            flpProducts.TabIndex = 54;
            // 
            // lblProdCount
            // 
            lblProdCount.AutoSize = true;
            lblProdCount.Font = new Font("Segoe UI Black", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblProdCount.ForeColor = Color.FromArgb(46, 204, 113);
            lblProdCount.Location = new Point(44, 209);
            lblProdCount.Name = "lblProdCount";
            lblProdCount.Size = new Size(136, 20);
            lblProdCount.TabIndex = 55;
            lblProdCount.Text = "Total Products: 8";
            // 
            // panelMain
            // 
            panelMain.Controls.Add(pictureBox1);
            panelMain.Controls.Add(lblShiftTotal);
            panelMain.Controls.Add(btnExportCSV);
            panelMain.Controls.Add(txtTxnSearch);
            panelMain.Controls.Add(lblProdCount);
            panelMain.Controls.Add(dgvSales);
            panelMain.Controls.Add(lblRecentSales);
            panelMain.Dock = DockStyle.Top;
            panelMain.Location = new Point(10, 96);
            panelMain.Name = "panelMain";
            panelMain.Size = new Size(911, 256);
            panelMain.TabIndex = 56;
            // 
            // pictureBox1
            // 
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new Point(358, 14);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(31, 25);
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.TabIndex = 53;
            pictureBox1.TabStop = false;
            // 
            // lblShiftTotal
            // 
            lblShiftTotal.AutoSize = true;
            lblShiftTotal.Font = new Font("Segoe UI Black", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblShiftTotal.ForeColor = Color.FromArgb(255, 159, 67);
            lblShiftTotal.Location = new Point(642, 203);
            lblShiftTotal.Name = "lblShiftTotal";
            lblShiftTotal.Size = new Size(116, 20);
            lblShiftTotal.TabIndex = 57;
            lblShiftTotal.Text = "Shift Total: ₱0";
            // 
            // btnExportCSV
            // 
            btnExportCSV.Location = new Point(642, 13);
            btnExportCSV.Name = "btnExportCSV";
            btnExportCSV.Size = new Size(94, 29);
            btnExportCSV.TabIndex = 53;
            btnExportCSV.Text = "Export CSV ";
            btnExportCSV.UseVisualStyleBackColor = true;
            btnExportCSV.Click += btnExportCSV_Click;
            // 
            // txtTxnSearch
            // 
            txtTxnSearch.BackColor = Color.FromArgb(34, 33, 74);
            txtTxnSearch.BorderStyle = BorderStyle.FixedSingle;
            txtTxnSearch.Location = new Point(390, 14);
            txtTxnSearch.Name = "txtTxnSearch";
            txtTxnSearch.PlaceholderText = "Search transactions...";
            txtTxnSearch.Size = new Size(234, 27);
            txtTxnSearch.TabIndex = 56;
            // 
            // StaffForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(14, 14, 30);
            ClientSize = new Size(1382, 753);
            Controls.Add(flpProducts);
            Controls.Add(panelMain);
            Controls.Add(inventoryPanel);
            Controls.Add(cartPanel);
            Controls.Add(inventoryPanelLeft);
            Controls.Add(panelSearch);
            Controls.Add(panelNav);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Name = "StaffForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "StaffForm";
            panelNav.ResumeLayout(false);
            panelNav.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)picCart).EndInit();
            ((System.ComponentModel.ISupportInitialize)picClose).EndInit();
            ((System.ComponentModel.ISupportInitialize)picSearch).EndInit();
            panelSearch.ResumeLayout(false);
            panelSearch.PerformLayout();
            cartPanel.ResumeLayout(false);
            cartPanel.PerformLayout();
            inventoryPanelLeft.ResumeLayout(false);
            inventoryPanelLeft.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)picDetailImage).EndInit();
            inventoryPanel.ResumeLayout(false);
            inventoryPanel.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvInventory).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvSales).EndInit();
            panelMain.ResumeLayout(false);
            panelMain.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel panelNav;
        private Label label2;
        private Label lblTitle;
        private Panel panel5;
        private TextBox txtSearch;
        private PictureBox picSearch;
        private Label lblCashier;
        private ComboBox cmbCategory;
        private Label label4;
        private Label lblInvoice;
        private Label lblDateTime;
        private Label lblCartTitle;
        private Label lblChange;
        private Label lblTotal;
        private Button btnbtnCheckout;
        private Button btnClearCart;
        private Button btnPrint;
        private PictureBox picClose;
        private System.Windows.Forms.Timer timer1;
        private RadioButton rbCash;
        private RadioButton rbCard;
        private RadioButton rbGCash;
        private Label label13;
        private Label label12;
        private Panel panelSearch;
        private Panel cartPanel;
        private Label lblCloseCart;
        private FlowLayoutPanel flpCartItems;
        private Panel inventoryPanelLeft;
        private Panel inventoryPanel;
        private Label lblInStock;
        private Label lblLowStock;
        private Label lblOutOfStock;
        private DataGridView dgvInventory;
        private Label lblCloseInventory;
        private Label lblInventoryTitle;
        private Button btnInventory;
        private DataGridView dgvSales;
        private Label lblRecentSales;
        private FlowLayoutPanel flpProducts;
        private Label lblCloseInvLeft;
        private Label lblProductDetails;
        private Label lblDetailStock;
        private Label lblDetailPrice;
        private Label lblDetailCat;
        private Label lblDetailBrand;
        private Label lblDetailName;
        private PictureBox picDetailImage;
        private Label lblCartBadge;
        private PictureBox picCart;
        private Label lblProdCount;
        private Label lblShortcut;
        private Button btnLogout;
        private Panel panelMain;
        private Button btnExportCSV;
        private TextBox txtTxnSearch;
        private Label lblShiftTotal;
        private DataGridViewTextBoxColumn Column1;
        private DataGridViewTextBoxColumn Column2;
        private DataGridViewTextBoxColumn Column3;
        private DataGridViewTextBoxColumn Column4;
        private DataGridViewTextBoxColumn Column5;
        private DataGridViewTextBoxColumn Column6;
        private DataGridViewButtonColumn colView;
        private DataGridViewButtonColumn colVoid;
        private TextBox txtDiscount;
        private TextBox txtCustomerName;
        private TextBox txtCashTendered;
        private Button btnApplyDiscount;
        private Label label5;
        private Label label3;
        private Label label1;
        private Label label8;
        private Label label7;
        private Label label6;
        private PictureBox pictureBox1;
    }
}