namespace RevShopDB_1
{
    partial class CustomerForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(CustomerForm));
            panelNav = new Panel();
            btnLogout = new Button();
            lblCartCount = new Label();
            picCart = new PictureBox();
            lblUser = new Label();
            picSearch = new PictureBox();
            panel3 = new Panel();
            txtSearch = new TextBox();
            lblSubtitle = new Label();
            lblTitle = new Label();
            panelBody = new Panel();
            lblShopCategory = new Label();
            cmbCategory = new ComboBox();
            productDetailPanel = new Panel();
            lblDetailStock = new Label();
            lblDetailPrice = new Label();
            lblDetailCategory = new Label();
            lblDetailBrand = new Label();
            lblDetailTitle = new Label();
            lblCloseDetail = new Label();
            lblDetailName = new Label();
            picDetailImage = new PictureBox();
            cartPanel = new Panel();
            btnPrintReceipt = new Button();
            lblTotal = new Label();
            flpCartItems = new FlowLayoutPanel();
            rbCard = new RadioButton();
            rbGCash = new RadioButton();
            rbCash = new RadioButton();
            lblPayment = new Label();
            lblClose = new Label();
            pictureBox1 = new PictureBox();
            lblCartTitle = new Label();
            btnPlaceOrder = new Button();
            btnClearCart = new Button();
            flpProducts = new FlowLayoutPanel();
            panelNav.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)picCart).BeginInit();
            ((System.ComponentModel.ISupportInitialize)picSearch).BeginInit();
            panelBody.SuspendLayout();
            productDetailPanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)picDetailImage).BeginInit();
            cartPanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // panelNav
            // 
            panelNav.BackColor = Color.FromArgb(18, 18, 32);
            panelNav.Controls.Add(btnLogout);
            panelNav.Controls.Add(lblCartCount);
            panelNav.Controls.Add(picCart);
            panelNav.Controls.Add(lblUser);
            panelNav.Controls.Add(picSearch);
            panelNav.Controls.Add(panel3);
            panelNav.Controls.Add(txtSearch);
            panelNav.Controls.Add(lblSubtitle);
            panelNav.Controls.Add(lblTitle);
            panelNav.Dock = DockStyle.Top;
            panelNav.Location = new Point(0, 0);
            panelNav.Name = "panelNav";
            panelNav.Size = new Size(1336, 76);
            panelNav.TabIndex = 0;
            // 
            // btnLogout
            // 
            btnLogout.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnLogout.Font = new Font("Segoe UI", 7.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnLogout.Location = new Point(1238, 25);
            btnLogout.Name = "btnLogout";
            btnLogout.Size = new Size(68, 26);
            btnLogout.TabIndex = 50;
            btnLogout.Text = "Logout";
            btnLogout.UseVisualStyleBackColor = true;
            btnLogout.Click += btnLogout_Click;
            // 
            // lblCartCount
            // 
            lblCartCount.AutoSize = true;
            lblCartCount.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblCartCount.ForeColor = Color.White;
            lblCartCount.Location = new Point(1023, 28);
            lblCartCount.Name = "lblCartCount";
            lblCartCount.Size = new Size(37, 20);
            lblCartCount.TabIndex = 49;
            lblCartCount.Text = "Cart";
            lblCartCount.TextAlign = ContentAlignment.MiddleRight;
            lblCartCount.Click += lblCartCount_Click;
            // 
            // picCart
            // 
            picCart.Image = (Image)resources.GetObject("picCart.Image");
            picCart.Location = new Point(991, 24);
            picCart.Name = "picCart";
            picCart.Size = new Size(28, 27);
            picCart.SizeMode = PictureBoxSizeMode.Zoom;
            picCart.TabIndex = 48;
            picCart.TabStop = false;
            picCart.Click += picCart_Click;
            // 
            // lblUser
            // 
            lblUser.AutoSize = true;
            lblUser.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblUser.ForeColor = Color.White;
            lblUser.Location = new Point(1126, 28);
            lblUser.Name = "lblUser";
            lblUser.Size = new Size(56, 28);
            lblUser.TabIndex = 47;
            lblUser.Text = "John";
            lblUser.TextAlign = ContentAlignment.MiddleRight;
            // 
            // picSearch
            // 
            picSearch.Image = (Image)resources.GetObject("picSearch.Image");
            picSearch.Location = new Point(465, 25);
            picSearch.Name = "picSearch";
            picSearch.Size = new Size(41, 29);
            picSearch.SizeMode = PictureBoxSizeMode.Zoom;
            picSearch.TabIndex = 45;
            picSearch.TabStop = false;
            // 
            // panel3
            // 
            panel3.BackColor = Color.LightSeaGreen;
            panel3.Location = new Point(509, 51);
            panel3.Name = "panel3";
            panel3.Size = new Size(415, 2);
            panel3.TabIndex = 44;
            // 
            // txtSearch
            // 
            txtSearch.BackColor = Color.FromArgb(31, 34, 61);
            txtSearch.BorderStyle = BorderStyle.None;
            txtSearch.ForeColor = Color.White;
            txtSearch.Location = new Point(509, 26);
            txtSearch.Name = "txtSearch";
            txtSearch.Size = new Size(413, 20);
            txtSearch.TabIndex = 43;
            txtSearch.TextChanged += txtSearch_TextChanged;
            // 
            // lblSubtitle
            // 
            lblSubtitle.AutoSize = true;
            lblSubtitle.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblSubtitle.ForeColor = Color.FromArgb(255, 159, 67);
            lblSubtitle.Location = new Point(15, 46);
            lblSubtitle.Name = "lblSubtitle";
            lblSubtitle.Size = new Size(410, 20);
            lblSubtitle.TabIndex = 15;
            lblSubtitle.Text = "High-Performance Automotive Parts and Inventory System";
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 19.8000011F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTitle.ForeColor = Color.FromArgb(46, 196, 182);
            lblTitle.Location = new Point(15, 0);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(205, 46);
            lblTitle.TabIndex = 14;
            lblTitle.Text = "RevShopDB";
            // 
            // panelBody
            // 
            panelBody.BackColor = Color.FromArgb(34, 33, 74);
            panelBody.Controls.Add(lblShopCategory);
            panelBody.Controls.Add(cmbCategory);
            panelBody.Dock = DockStyle.Top;
            panelBody.Location = new Point(10, 76);
            panelBody.Name = "panelBody";
            panelBody.Size = new Size(1316, 129);
            panelBody.TabIndex = 1;
            // 
            // lblShopCategory
            // 
            lblShopCategory.AutoSize = true;
            lblShopCategory.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblShopCategory.ForeColor = Color.FromArgb(46, 196, 182);
            lblShopCategory.Location = new Point(30, 43);
            lblShopCategory.Name = "lblShopCategory";
            lblShopCategory.Size = new Size(270, 41);
            lblShopCategory.TabIndex = 43;
            lblShopCategory.Text = "Shop by Category";
            // 
            // cmbCategory
            // 
            cmbCategory.FormattingEnabled = true;
            cmbCategory.Items.AddRange(new object[] { "Engine Components", "Suspension Systems", "Brake Systems", "Exhaust & Airflow System", "Cooling System", "ECU & Electronics Tuning", "Drivetrain & Transmission", "Maintenance & Fluids", "Aesthetics & Interior", "Maintenance & OEM", "Performance & Tuning", "Wheels & Tires", "asdfasdf" });
            cmbCategory.Location = new Point(40, 91);
            cmbCategory.Name = "cmbCategory";
            cmbCategory.Size = new Size(251, 28);
            cmbCategory.TabIndex = 44;
            cmbCategory.SelectedIndexChanged += cmbCategory_SelectedIndexChanged;
            // 
            // productDetailPanel
            // 
            productDetailPanel.BackColor = Color.FromArgb(18, 18, 32);
            productDetailPanel.Controls.Add(lblDetailStock);
            productDetailPanel.Controls.Add(lblDetailPrice);
            productDetailPanel.Controls.Add(lblDetailCategory);
            productDetailPanel.Controls.Add(lblDetailBrand);
            productDetailPanel.Controls.Add(lblDetailTitle);
            productDetailPanel.Controls.Add(lblCloseDetail);
            productDetailPanel.Controls.Add(lblDetailName);
            productDetailPanel.Controls.Add(picDetailImage);
            productDetailPanel.Dock = DockStyle.Left;
            productDetailPanel.Location = new Point(0, 76);
            productDetailPanel.Name = "productDetailPanel";
            productDetailPanel.Size = new Size(10, 654);
            productDetailPanel.TabIndex = 47;
            // 
            // lblDetailStock
            // 
            lblDetailStock.AutoSize = true;
            lblDetailStock.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblDetailStock.ForeColor = Color.White;
            lblDetailStock.Location = new Point(24, 442);
            lblDetailStock.Name = "lblDetailStock";
            lblDetailStock.Size = new Size(68, 20);
            lblDetailStock.TabIndex = 62;
            lblDetailStock.Text = "In Stock:";
            lblDetailStock.TextAlign = ContentAlignment.MiddleRight;
            // 
            // lblDetailPrice
            // 
            lblDetailPrice.AutoSize = true;
            lblDetailPrice.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblDetailPrice.ForeColor = Color.White;
            lblDetailPrice.Location = new Point(24, 415);
            lblDetailPrice.Name = "lblDetailPrice";
            lblDetailPrice.Size = new Size(47, 20);
            lblDetailPrice.TabIndex = 61;
            lblDetailPrice.Text = "Price:";
            lblDetailPrice.TextAlign = ContentAlignment.MiddleRight;
            // 
            // lblDetailCategory
            // 
            lblDetailCategory.AutoSize = true;
            lblDetailCategory.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblDetailCategory.ForeColor = Color.White;
            lblDetailCategory.Location = new Point(24, 382);
            lblDetailCategory.Name = "lblDetailCategory";
            lblDetailCategory.Size = new Size(76, 20);
            lblDetailCategory.TabIndex = 60;
            lblDetailCategory.Text = "Category:";
            lblDetailCategory.TextAlign = ContentAlignment.MiddleRight;
            // 
            // lblDetailBrand
            // 
            lblDetailBrand.AutoSize = true;
            lblDetailBrand.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblDetailBrand.ForeColor = Color.White;
            lblDetailBrand.Location = new Point(24, 349);
            lblDetailBrand.Name = "lblDetailBrand";
            lblDetailBrand.Size = new Size(54, 20);
            lblDetailBrand.TabIndex = 59;
            lblDetailBrand.Text = "Brand:";
            lblDetailBrand.TextAlign = ContentAlignment.MiddleRight;
            // 
            // lblDetailTitle
            // 
            lblDetailTitle.AutoSize = true;
            lblDetailTitle.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblDetailTitle.ForeColor = Color.FromArgb(255, 159, 67);
            lblDetailTitle.Location = new Point(67, 79);
            lblDetailTitle.Name = "lblDetailTitle";
            lblDetailTitle.Size = new Size(142, 25);
            lblDetailTitle.TabIndex = 48;
            lblDetailTitle.Text = "Product Details";
            // 
            // lblCloseDetail
            // 
            lblCloseDetail.AutoSize = true;
            lblCloseDetail.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblCloseDetail.ForeColor = Color.FromArgb(46, 196, 182);
            lblCloseDetail.Location = new Point(290, 66);
            lblCloseDetail.Name = "lblCloseDetail";
            lblCloseDetail.Size = new Size(44, 41);
            lblCloseDetail.TabIndex = 58;
            lblCloseDetail.Text = "✕";
            lblCloseDetail.Click += lblCloseDetail_Click;
            // 
            // lblDetailName
            // 
            lblDetailName.AutoSize = true;
            lblDetailName.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblDetailName.ForeColor = Color.White;
            lblDetailName.Location = new Point(24, 318);
            lblDetailName.Name = "lblDetailName";
            lblDetailName.Size = new Size(54, 20);
            lblDetailName.TabIndex = 52;
            lblDetailName.Text = "Name:";
            lblDetailName.TextAlign = ContentAlignment.MiddleRight;
            // 
            // picDetailImage
            // 
            picDetailImage.Location = new Point(22, 136);
            picDetailImage.Name = "picDetailImage";
            picDetailImage.Size = new Size(232, 169);
            picDetailImage.SizeMode = PictureBoxSizeMode.Zoom;
            picDetailImage.TabIndex = 48;
            picDetailImage.TabStop = false;
            // 
            // cartPanel
            // 
            cartPanel.BackColor = Color.FromArgb(18, 18, 32);
            cartPanel.Controls.Add(btnPrintReceipt);
            cartPanel.Controls.Add(lblTotal);
            cartPanel.Controls.Add(flpCartItems);
            cartPanel.Controls.Add(rbCard);
            cartPanel.Controls.Add(rbGCash);
            cartPanel.Controls.Add(rbCash);
            cartPanel.Controls.Add(lblPayment);
            cartPanel.Controls.Add(lblClose);
            cartPanel.Controls.Add(pictureBox1);
            cartPanel.Controls.Add(lblCartTitle);
            cartPanel.Controls.Add(btnPlaceOrder);
            cartPanel.Controls.Add(btnClearCart);
            cartPanel.Dock = DockStyle.Right;
            cartPanel.Location = new Point(1326, 76);
            cartPanel.Name = "cartPanel";
            cartPanel.Size = new Size(10, 654);
            cartPanel.TabIndex = 46;
            // 
            // btnPrintReceipt
            // 
            btnPrintReceipt.Location = new Point(226, 517);
            btnPrintReceipt.Name = "btnPrintReceipt";
            btnPrintReceipt.Size = new Size(121, 29);
            btnPrintReceipt.TabIndex = 58;
            btnPrintReceipt.Text = "Print Receipt";
            btnPrintReceipt.UseVisualStyleBackColor = true;
            btnPrintReceipt.Click += btnPrintReceipt_Click;
            // 
            // lblTotal
            // 
            lblTotal.AutoSize = true;
            lblTotal.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTotal.ForeColor = Color.White;
            lblTotal.Location = new Point(17, 366);
            lblTotal.Name = "lblTotal";
            lblTotal.Size = new Size(26, 20);
            lblTotal.TabIndex = 57;
            lblTotal.Text = "₱0";
            lblTotal.TextAlign = ContentAlignment.MiddleRight;
            // 
            // flpCartItems
            // 
            flpCartItems.AutoScroll = true;
            flpCartItems.Location = new Point(17, 113);
            flpCartItems.Name = "flpCartItems";
            flpCartItems.Size = new Size(380, 250);
            flpCartItems.TabIndex = 51;
            // 
            // rbCard
            // 
            rbCard.AutoSize = true;
            rbCard.ForeColor = Color.White;
            rbCard.Location = new Point(17, 462);
            rbCard.Name = "rbCard";
            rbCard.Size = new Size(61, 24);
            rbCard.TabIndex = 54;
            rbCard.TabStop = true;
            rbCard.Text = "Card";
            rbCard.UseVisualStyleBackColor = true;
            // 
            // rbGCash
            // 
            rbGCash.AutoSize = true;
            rbGCash.ForeColor = Color.White;
            rbGCash.Location = new Point(93, 427);
            rbGCash.Name = "rbGCash";
            rbGCash.Size = new Size(71, 24);
            rbGCash.TabIndex = 53;
            rbGCash.TabStop = true;
            rbGCash.Text = "GCash";
            rbGCash.UseVisualStyleBackColor = true;
            // 
            // rbCash
            // 
            rbCash.AutoSize = true;
            rbCash.ForeColor = Color.White;
            rbCash.Location = new Point(17, 427);
            rbCash.Name = "rbCash";
            rbCash.Size = new Size(61, 24);
            rbCash.TabIndex = 52;
            rbCash.TabStop = true;
            rbCash.Text = "Cash";
            rbCash.UseVisualStyleBackColor = true;
            // 
            // lblPayment
            // 
            lblPayment.AutoSize = true;
            lblPayment.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblPayment.ForeColor = Color.White;
            lblPayment.Location = new Point(17, 404);
            lblPayment.Name = "lblPayment";
            lblPayment.Size = new Size(131, 20);
            lblPayment.TabIndex = 50;
            lblPayment.Text = "Payment Method:";
            lblPayment.TextAlign = ContentAlignment.MiddleRight;
            // 
            // lblClose
            // 
            lblClose.AutoSize = true;
            lblClose.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblClose.ForeColor = Color.FromArgb(46, 196, 182);
            lblClose.Location = new Point(17, 66);
            lblClose.Name = "lblClose";
            lblClose.Size = new Size(44, 41);
            lblClose.TabIndex = 47;
            lblClose.Text = "✕";
            lblClose.Click += lblClose_Click;
            // 
            // pictureBox1
            // 
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new Point(93, 68);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(42, 34);
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.TabIndex = 50;
            pictureBox1.TabStop = false;
            // 
            // lblCartTitle
            // 
            lblCartTitle.AutoSize = true;
            lblCartTitle.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblCartTitle.ForeColor = Color.FromArgb(255, 159, 67);
            lblCartTitle.Location = new Point(132, 75);
            lblCartTitle.Name = "lblCartTitle";
            lblCartTitle.Size = new Size(91, 25);
            lblCartTitle.TabIndex = 16;
            lblCartTitle.Text = "Your Cart";
            // 
            // btnPlaceOrder
            // 
            btnPlaceOrder.Location = new Point(17, 517);
            btnPlaceOrder.Name = "btnPlaceOrder";
            btnPlaceOrder.Size = new Size(142, 29);
            btnPlaceOrder.TabIndex = 55;
            btnPlaceOrder.Text = "PLACE ORDER";
            btnPlaceOrder.UseVisualStyleBackColor = true;
            btnPlaceOrder.Click += btnPlaceOrder_Click;
            // 
            // btnClearCart
            // 
            btnClearCart.Location = new Point(17, 552);
            btnClearCart.Name = "btnClearCart";
            btnClearCart.Size = new Size(142, 29);
            btnClearCart.TabIndex = 56;
            btnClearCart.Text = "CLEAR CART";
            btnClearCart.UseVisualStyleBackColor = true;
            btnClearCart.Click += btnClearCart_Click;
            // 
            // flpProducts
            // 
            flpProducts.AutoScroll = true;
            flpProducts.BackColor = Color.FromArgb(18, 18, 32);
            flpProducts.Dock = DockStyle.Fill;
            flpProducts.Location = new Point(10, 205);
            flpProducts.Name = "flpProducts";
            flpProducts.Size = new Size(1316, 525);
            flpProducts.TabIndex = 45;
            // 
            // CustomerForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1336, 730);
            Controls.Add(flpProducts);
            Controls.Add(panelBody);
            Controls.Add(cartPanel);
            Controls.Add(productDetailPanel);
            Controls.Add(panelNav);
            Name = "CustomerForm";
            Text = "CustomerForm";
            Load += CustomerForm_Load;
            panelNav.ResumeLayout(false);
            panelNav.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)picCart).EndInit();
            ((System.ComponentModel.ISupportInitialize)picSearch).EndInit();
            panelBody.ResumeLayout(false);
            panelBody.PerformLayout();
            productDetailPanel.ResumeLayout(false);
            productDetailPanel.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)picDetailImage).EndInit();
            cartPanel.ResumeLayout(false);
            cartPanel.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel panelNav;
        private Label lblSubtitle;
        private Label lblTitle;
        private PictureBox picSearch;
        private Panel panel3;
        private TextBox txtSearch;
        private Label lblUser;
        private Label lblCartCount;
        private PictureBox picCart;
        private Panel panelBody;
        private Label lblShopCategory;
        private ComboBox cmbCategory;
        private FlowLayoutPanel flpProducts;
        private Panel cartPanel;
        private PictureBox pictureBox1;
        private Label lblCartTitle;
        private FlowLayoutPanel flpCartItems;
        private Label lblClose;
        private Label lblPayment;
        private RadioButton rbCash;
        private RadioButton rbGCash;
        private RadioButton rbCard;
        private Button btnPlaceOrder;
        private Button btnClearCart;
        private Label lblTotal;
        private Button btnLogout;
        private Panel productDetailPanel;
        private Label lblCloseDetail;
        private Label lblDetailName;
        private PictureBox picDetailImage;
        private Label lblDetailStock;
        private Label lblDetailPrice;
        private Label lblDetailCategory;
        private Label lblDetailBrand;
        private Label lblDetailTitle;
        private Button btnPrintReceipt;
    }
}