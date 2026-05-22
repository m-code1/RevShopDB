namespace RevShopDB_1
{
    partial class MainForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MainForm));
            linkLabel1 = new LinkLabel();
            btnReports = new Button();
            btnSales = new Button();
            btnCategories = new Button();
            btnProducts = new Button();
            btnDashboard = new Button();
            panel1Top = new Panel();
            label2 = new Label();
            lblRevshopDB = new Label();
            lblHome = new Label();
            picList = new PictureBox();
            panel2Left = new Panel();
            panelCenter = new Panel();
            panel1Top.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)picList).BeginInit();
            panel2Left.SuspendLayout();
            SuspendLayout();
            // 
            // linkLabel1
            // 
            linkLabel1.AutoSize = true;
            linkLabel1.LinkColor = Color.Cyan;
            linkLabel1.Location = new Point(30, 588);
            linkLabel1.Name = "linkLabel1";
            linkLabel1.Size = new Size(136, 20);
            linkLabel1.TabIndex = 5;
            linkLabel1.TabStop = true;
            linkLabel1.Text = "← Go back to login";
            linkLabel1.LinkClicked += linkLabel1_LinkClicked;
            // 
            // btnReports
            // 
            btnReports.BackColor = Color.Transparent;
            btnReports.FlatAppearance.BorderColor = Color.White;
            btnReports.FlatAppearance.BorderSize = 0;
            btnReports.FlatStyle = FlatStyle.Flat;
            btnReports.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            btnReports.ForeColor = Color.White;
            btnReports.Location = new Point(3, 271);
            btnReports.Name = "btnReports";
            btnReports.Size = new Size(199, 64);
            btnReports.TabIndex = 4;
            btnReports.Text = "Reports";
            btnReports.UseVisualStyleBackColor = false;
            btnReports.Click += btnReports_Click;
            btnReports.MouseEnter += btnReports_MouseEnter;
            btnReports.MouseLeave += btnReports_MouseLeave;
            // 
            // btnSales
            // 
            btnSales.BackColor = Color.Transparent;
            btnSales.FlatAppearance.BorderColor = Color.White;
            btnSales.FlatAppearance.BorderSize = 0;
            btnSales.FlatStyle = FlatStyle.Flat;
            btnSales.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            btnSales.ForeColor = Color.White;
            btnSales.Location = new Point(3, 207);
            btnSales.Name = "btnSales";
            btnSales.Size = new Size(199, 64);
            btnSales.TabIndex = 3;
            btnSales.Text = "Sales";
            btnSales.UseVisualStyleBackColor = false;
            btnSales.Click += btnSales_Click;
            btnSales.MouseEnter += btnSales_MouseEnter;
            btnSales.MouseLeave += btnSales_MouseLeave;
            // 
            // btnCategories
            // 
            btnCategories.BackColor = Color.Transparent;
            btnCategories.FlatAppearance.BorderColor = Color.White;
            btnCategories.FlatAppearance.BorderSize = 0;
            btnCategories.FlatStyle = FlatStyle.Flat;
            btnCategories.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            btnCategories.ForeColor = Color.White;
            btnCategories.Location = new Point(3, 143);
            btnCategories.Name = "btnCategories";
            btnCategories.Size = new Size(199, 64);
            btnCategories.TabIndex = 2;
            btnCategories.Text = "Categories";
            btnCategories.UseVisualStyleBackColor = false;
            btnCategories.Click += btnCategories_Click;
            btnCategories.MouseEnter += btnCategories_MouseEnter;
            btnCategories.MouseLeave += btnCategories_MouseLeave;
            // 
            // btnProducts
            // 
            btnProducts.FlatAppearance.BorderColor = Color.White;
            btnProducts.FlatAppearance.BorderSize = 0;
            btnProducts.FlatStyle = FlatStyle.Flat;
            btnProducts.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            btnProducts.ForeColor = Color.White;
            btnProducts.Location = new Point(3, 79);
            btnProducts.Name = "btnProducts";
            btnProducts.Size = new Size(199, 64);
            btnProducts.TabIndex = 1;
            btnProducts.Text = "Products";
            btnProducts.UseVisualStyleBackColor = false;
            btnProducts.Click += btnProducts_Click;
            btnProducts.MouseEnter += btnProducts_MouseEnter;
            btnProducts.MouseLeave += btnProducts_MouseLeave;
            // 
            // btnDashboard
            // 
            btnDashboard.BackColor = Color.Transparent;
            btnDashboard.FlatAppearance.BorderColor = Color.White;
            btnDashboard.FlatAppearance.BorderSize = 0;
            btnDashboard.FlatStyle = FlatStyle.Flat;
            btnDashboard.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            btnDashboard.ForeColor = Color.White;
            btnDashboard.Location = new Point(3, 15);
            btnDashboard.Name = "btnDashboard";
            btnDashboard.Size = new Size(199, 64);
            btnDashboard.TabIndex = 0;
            btnDashboard.Text = "Dashboard";
            btnDashboard.UseVisualStyleBackColor = false;
            btnDashboard.Click += btnDashboard_Click;
            btnDashboard.MouseEnter += btnDashboard_MouseEnter;
            btnDashboard.MouseLeave += btnDashboard_MouseLeave;
            // 
            // panel1Top
            // 
            panel1Top.BackColor = Color.FromArgb(18, 18, 32);
            panel1Top.Controls.Add(label2);
            panel1Top.Controls.Add(lblRevshopDB);
            panel1Top.Controls.Add(lblHome);
            panel1Top.Controls.Add(picList);
            panel1Top.Dock = DockStyle.Top;
            panel1Top.Location = new Point(0, 0);
            panel1Top.Name = "panel1Top";
            panel1Top.Size = new Size(1384, 72);
            panel1Top.TabIndex = 6;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.ForeColor = Color.White;
            label2.Location = new Point(1249, 22);
            label2.Name = "label2";
            label2.Size = new Size(86, 31);
            label2.TabIndex = 11;
            label2.Text = "Admin";
            // 
            // lblRevshopDB
            // 
            lblRevshopDB.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            lblRevshopDB.AutoSize = true;
            lblRevshopDB.Font = new Font("Segoe UI", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblRevshopDB.ForeColor = Color.White;
            lblRevshopDB.Location = new Point(636, 17);
            lblRevshopDB.Name = "lblRevshopDB";
            lblRevshopDB.Size = new Size(170, 38);
            lblRevshopDB.TabIndex = 10;
            lblRevshopDB.Text = "RevShopDB";
            lblRevshopDB.Click += lblRevshopDB_Click;
            // 
            // lblHome
            // 
            lblHome.AutoSize = true;
            lblHome.Font = new Font("Segoe UI", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblHome.ForeColor = Color.White;
            lblHome.Location = new Point(158, 18);
            lblHome.Name = "lblHome";
            lblHome.Size = new Size(96, 38);
            lblHome.TabIndex = 9;
            lblHome.Text = "Home";
            // 
            // picList
            // 
            picList.Image = (Image)resources.GetObject("picList.Image");
            picList.Location = new Point(12, 12);
            picList.Name = "picList";
            picList.Size = new Size(81, 50);
            picList.SizeMode = PictureBoxSizeMode.Zoom;
            picList.TabIndex = 8;
            picList.TabStop = false;
            picList.Click += picList_Click;
            // 
            // panel2Left
            // 
            panel2Left.BackColor = Color.FromArgb(18, 18, 32);
            panel2Left.Controls.Add(btnDashboard);
            panel2Left.Controls.Add(btnProducts);
            panel2Left.Controls.Add(linkLabel1);
            panel2Left.Controls.Add(btnCategories);
            panel2Left.Controls.Add(btnReports);
            panel2Left.Controls.Add(btnSales);
            panel2Left.Dock = DockStyle.Left;
            panel2Left.Location = new Point(0, 72);
            panel2Left.Name = "panel2Left";
            panel2Left.Size = new Size(205, 661);
            panel2Left.TabIndex = 7;
            // 
            // panelCenter
            // 
            panelCenter.Dock = DockStyle.Fill;
            panelCenter.Location = new Point(205, 72);
            panelCenter.Name = "panelCenter";
            panelCenter.Size = new Size(1179, 661);
            panelCenter.TabIndex = 8;
            // 
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(34, 33, 74);
            ClientSize = new Size(1384, 733);
            Controls.Add(panelCenter);
            Controls.Add(panel2Left);
            Controls.Add(panel1Top);
            Name = "MainForm";
            Text = "MainForm";
            panel1Top.ResumeLayout(false);
            panel1Top.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)picList).EndInit();
            panel2Left.ResumeLayout(false);
            panel2Left.PerformLayout();
            ResumeLayout(false);
        }

        #endregion
        private Button btnDashboard;
        private LinkLabel linkLabel1;
        private Button btnReports;
        private Button btnSales;
        private Button btnCategories;
        private Button btnProducts;
        private Panel panel1Top;
        private Panel panel2Left;
        private PictureBox picList;
        private Panel panelCenter;
        private Label lblHome;
        private Label label2;
        private Label lblRevshopDB;
    }
}