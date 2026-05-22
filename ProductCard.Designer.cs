namespace RevShopDB_1
{
    partial class ProductCard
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

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            pnlProductCard = new Panel();
            lblCategory = new Label();
            btnView = new Button();
            btnAddCart = new Button();
            lblPrice = new Label();
            lblName = new Label();
            lblBrand = new Label();
            picProduct = new PictureBox();
            pnlProductCard.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)picProduct).BeginInit();
            SuspendLayout();
            // 
            // pnlProductCard
            // 
            pnlProductCard.BackColor = Color.White;
            pnlProductCard.Controls.Add(lblCategory);
            pnlProductCard.Controls.Add(btnView);
            pnlProductCard.Controls.Add(btnAddCart);
            pnlProductCard.Controls.Add(lblPrice);
            pnlProductCard.Controls.Add(lblName);
            pnlProductCard.Controls.Add(lblBrand);
            pnlProductCard.Controls.Add(picProduct);
            pnlProductCard.Location = new Point(3, 3);
            pnlProductCard.Name = "pnlProductCard";
            pnlProductCard.Size = new Size(200, 300);
            pnlProductCard.TabIndex = 42;
            // 
            // lblCategory
            // 
            lblCategory.AutoSize = true;
            lblCategory.Location = new Point(13, 125);
            lblCategory.Name = "lblCategory";
            lblCategory.Size = new Size(109, 20);
            lblCategory.TabIndex = 16;
            lblCategory.Text = "Category Label";
            // 
            // btnView
            // 
            btnView.BackColor = Color.FromArgb(31, 34, 61);
            btnView.ForeColor = Color.White;
            btnView.Location = new Point(13, 259);
            btnView.Name = "btnView";
            btnView.Size = new Size(126, 32);
            btnView.TabIndex = 14;
            btnView.Text = "View";
            btnView.UseVisualStyleBackColor = false;
            btnView.Click += btnView_Click;
            // 
            // btnAddCart
            // 
            btnAddCart.BackColor = Color.FromArgb(46, 196, 182);
            btnAddCart.ForeColor = Color.FromArgb(18, 18, 32);
            btnAddCart.Location = new Point(13, 221);
            btnAddCart.Name = "btnAddCart";
            btnAddCart.Size = new Size(126, 32);
            btnAddCart.TabIndex = 12;
            btnAddCart.Text = "Add Cart";
            btnAddCart.UseVisualStyleBackColor = false;
            btnAddCart.Click += btnAddCart_Click;
            // 
            // lblPrice
            // 
            lblPrice.AutoSize = true;
            lblPrice.ForeColor = Color.Red;
            lblPrice.Location = new Point(13, 196);
            lblPrice.Name = "lblPrice";
            lblPrice.Size = new Size(76, 20);
            lblPrice.TabIndex = 13;
            lblPrice.Text = "₱ 8,795.00";
            // 
            // lblName
            // 
            lblName.AutoSize = true;
            lblName.Location = new Point(13, 167);
            lblName.Name = "lblName";
            lblName.Size = new Size(104, 20);
            lblName.TabIndex = 12;
            lblName.Text = "Product Name";
            // 
            // lblBrand
            // 
            lblBrand.AutoSize = true;
            lblBrand.Location = new Point(13, 146);
            lblBrand.Name = "lblBrand";
            lblBrand.Size = new Size(88, 20);
            lblBrand.TabIndex = 12;
            lblBrand.Text = "Brand Label";
            // 
            // picProduct
            // 
            picProduct.Location = new Point(13, 11);
            picProduct.Name = "picProduct";
            picProduct.Size = new Size(174, 104);
            picProduct.SizeMode = PictureBoxSizeMode.Zoom;
            picProduct.TabIndex = 12;
            picProduct.TabStop = false;
            // 
            // ProductCard
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(pnlProductCard);
            Name = "ProductCard";
            Size = new Size(207, 307);
            pnlProductCard.ResumeLayout(false);
            pnlProductCard.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)picProduct).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlProductCard;
        private Button btnView;
        private Button btnAddCart;
        private Label lblPrice;
        private Label lblName;
        private Label lblBrand;
        private PictureBox picProduct;
        private Label lblCategory;
    }
}
