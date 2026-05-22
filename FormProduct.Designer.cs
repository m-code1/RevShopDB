namespace RevShopDB_1
{
    partial class FormProduct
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormProduct));
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle3 = new DataGridViewCellStyle();
            panel1 = new Panel();
            btnBack = new PictureBox();
            label2 = new Label();
            label1 = new Label();
            panel2 = new Panel();
            panel5 = new Panel();
            btnEdit = new Button();
            txtSearch = new TextBox();
            picSearch = new PictureBox();
            btnDelete = new Button();
            btnAdd = new Button();
            panel3 = new Panel();
            panelFormLeft = new Panel();
            panel4 = new Panel();
            button1 = new Button();
            button2 = new Button();
            label9 = new Label();
            label10 = new Label();
            label11 = new Label();
            pictureBox1 = new PictureBox();
            panel7 = new Panel();
            button9 = new Button();
            button10 = new Button();
            label19 = new Label();
            label20 = new Label();
            label21 = new Label();
            pictureBox4 = new PictureBox();
            picBoxLeft = new PictureBox();
            panelFormRight = new Panel();
            btnUploadImage = new Button();
            picProductImage = new PictureBox();
            txtPartNumber = new TextBox();
            label8 = new Label();
            picBoxRight = new PictureBox();
            numStock = new NumericUpDown();
            numPrice = new NumericUpDown();
            btnClear = new Button();
            btnSave = new Button();
            txtBrand = new TextBox();
            cmbCategory = new ComboBox();
            txtName = new TextBox();
            label7 = new Label();
            label6 = new Label();
            label5 = new Label();
            label4 = new Label();
            label3 = new Label();
            dgvProducts = new DataGridView();
            lblTotalProducts = new Label();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)btnBack).BeginInit();
            panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)picSearch).BeginInit();
            panel3.SuspendLayout();
            panelFormLeft.SuspendLayout();
            panel4.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            panel7.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox4).BeginInit();
            ((System.ComponentModel.ISupportInitialize)picBoxLeft).BeginInit();
            panelFormRight.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)picProductImage).BeginInit();
            ((System.ComponentModel.ISupportInitialize)picBoxRight).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numStock).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numPrice).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvProducts).BeginInit();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.BackColor = Color.FromArgb(31, 34, 61);
            panel1.Controls.Add(btnBack);
            panel1.Controls.Add(label2);
            panel1.Controls.Add(label1);
            panel1.Dock = DockStyle.Top;
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(1209, 10);
            panel1.TabIndex = 0;
            // 
            // btnBack
            // 
            btnBack.Image = (Image)resources.GetObject("btnBack.Image");
            btnBack.Location = new Point(34, 12);
            btnBack.Name = "btnBack";
            btnBack.Size = new Size(51, 37);
            btnBack.SizeMode = PictureBoxSizeMode.Zoom;
            btnBack.TabIndex = 2;
            btnBack.TabStop = false;
            btnBack.Click += btnBack_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.ForeColor = Color.White;
            label2.Location = new Point(91, 15);
            label2.Name = "label2";
            label2.Size = new Size(139, 31);
            label2.TabIndex = 1;
            label2.Text = "RevShopDB";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.White;
            label1.Location = new Point(547, 11);
            label1.Name = "label1";
            label1.Size = new Size(191, 31);
            label1.TabIndex = 0;
            label1.Text = "Manage Product";
            // 
            // panel2
            // 
            panel2.BackColor = Color.FromArgb(34, 33, 74);
            panel2.Controls.Add(panel5);
            panel2.Controls.Add(btnEdit);
            panel2.Controls.Add(txtSearch);
            panel2.Controls.Add(picSearch);
            panel2.Controls.Add(btnDelete);
            panel2.Controls.Add(btnAdd);
            panel2.Dock = DockStyle.Top;
            panel2.Location = new Point(0, 10);
            panel2.Name = "panel2";
            panel2.Size = new Size(1209, 64);
            panel2.TabIndex = 1;
            // 
            // panel5
            // 
            panel5.BackColor = Color.LightSeaGreen;
            panel5.Location = new Point(709, 44);
            panel5.Name = "panel5";
            panel5.Size = new Size(269, 2);
            panel5.TabIndex = 7;
            // 
            // btnEdit
            // 
            btnEdit.BackColor = Color.FromArgb(255, 181, 71);
            btnEdit.FlatStyle = FlatStyle.Flat;
            btnEdit.Location = new Point(288, 13);
            btnEdit.Name = "btnEdit";
            btnEdit.Size = new Size(94, 29);
            btnEdit.TabIndex = 6;
            btnEdit.Text = "Edit";
            btnEdit.UseVisualStyleBackColor = false;
            btnEdit.Click += btnEdit_Click;
            // 
            // txtSearch
            // 
            txtSearch.BackColor = Color.FromArgb(34, 33, 74);
            txtSearch.BorderStyle = BorderStyle.None;
            txtSearch.ForeColor = Color.White;
            txtSearch.Location = new Point(711, 21);
            txtSearch.Name = "txtSearch";
            txtSearch.Size = new Size(336, 20);
            txtSearch.TabIndex = 5;
            txtSearch.TextChanged += txtSearch_TextChanged;
            // 
            // picSearch
            // 
            picSearch.Image = (Image)resources.GetObject("picSearch.Image");
            picSearch.Location = new Point(656, 12);
            picSearch.Name = "picSearch";
            picSearch.Size = new Size(48, 36);
            picSearch.SizeMode = PictureBoxSizeMode.Zoom;
            picSearch.TabIndex = 4;
            picSearch.TabStop = false;
            picSearch.Click += picSearch_Click;
            picSearch.MouseEnter += picSearch_MouseEnter;
            picSearch.MouseLeave += picSearch_MouseLeave;
            // 
            // btnDelete
            // 
            btnDelete.BackColor = Color.FromArgb(231, 76, 60);
            btnDelete.FlatStyle = FlatStyle.Flat;
            btnDelete.Location = new Point(452, 13);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(94, 29);
            btnDelete.TabIndex = 3;
            btnDelete.Text = "Delete";
            btnDelete.UseVisualStyleBackColor = false;
            btnDelete.Click += btnDelete_Click;
            // 
            // btnAdd
            // 
            btnAdd.BackColor = Color.FromArgb(46, 196, 182);
            btnAdd.FlatStyle = FlatStyle.Flat;
            btnAdd.Location = new Point(124, 13);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(94, 29);
            btnAdd.TabIndex = 0;
            btnAdd.Text = "Add";
            btnAdd.UseVisualStyleBackColor = false;
            btnAdd.Click += btnAdd_Click;
            // 
            // panel3
            // 
            panel3.BackColor = Color.FromArgb(34, 33, 74);
            panel3.Controls.Add(lblTotalProducts);
            panel3.Controls.Add(panelFormLeft);
            panel3.Controls.Add(panelFormRight);
            panel3.Controls.Add(dgvProducts);
            panel3.Dock = DockStyle.Fill;
            panel3.ForeColor = Color.White;
            panel3.Location = new Point(0, 74);
            panel3.Name = "panel3";
            panel3.Size = new Size(1209, 495);
            panel3.TabIndex = 2;
            // 
            // panelFormLeft
            // 
            panelFormLeft.Controls.Add(panel4);
            panelFormLeft.Controls.Add(panel7);
            panelFormLeft.Controls.Add(picBoxLeft);
            panelFormLeft.Dock = DockStyle.Left;
            panelFormLeft.Location = new Point(0, 0);
            panelFormLeft.Name = "panelFormLeft";
            panelFormLeft.Size = new Size(10, 495);
            panelFormLeft.TabIndex = 2;
            // 
            // panel4
            // 
            panel4.BackColor = Color.White;
            panel4.Controls.Add(button1);
            panel4.Controls.Add(button2);
            panel4.Controls.Add(label9);
            panel4.Controls.Add(label10);
            panel4.Controls.Add(label11);
            panel4.Controls.Add(pictureBox1);
            panel4.Location = new Point(240, 63);
            panel4.Name = "panel4";
            panel4.Size = new Size(200, 300);
            panel4.TabIndex = 39;
            // 
            // button1
            // 
            button1.BackColor = Color.FromArgb(31, 34, 61);
            button1.ForeColor = Color.White;
            button1.Location = new Point(13, 242);
            button1.Name = "button1";
            button1.Size = new Size(126, 32);
            button1.TabIndex = 14;
            button1.Text = "View";
            button1.UseVisualStyleBackColor = false;
            // 
            // button2
            // 
            button2.BackColor = Color.FromArgb(46, 196, 182);
            button2.ForeColor = Color.White;
            button2.Location = new Point(13, 204);
            button2.Name = "button2";
            button2.Size = new Size(126, 32);
            button2.TabIndex = 12;
            button2.Text = "Add Cart";
            button2.UseVisualStyleBackColor = false;
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.ForeColor = Color.Red;
            label9.Location = new Point(13, 179);
            label9.Name = "label9";
            label9.Size = new Size(76, 20);
            label9.TabIndex = 13;
            label9.Text = "₱ 8,795.00";
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Location = new Point(13, 150);
            label10.Name = "label10";
            label10.Size = new Size(104, 20);
            label10.TabIndex = 12;
            label10.Text = "Product Name";
            // 
            // label11
            // 
            label11.AutoSize = true;
            label11.Location = new Point(13, 129);
            label11.Name = "label11";
            label11.Size = new Size(88, 20);
            label11.TabIndex = 12;
            label11.Text = "Brand Label";
            // 
            // pictureBox1
            // 
            pictureBox1.Location = new Point(13, 11);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(174, 104);
            pictureBox1.TabIndex = 12;
            pictureBox1.TabStop = false;
            // 
            // panel7
            // 
            panel7.BackColor = Color.White;
            panel7.Controls.Add(button9);
            panel7.Controls.Add(button10);
            panel7.Controls.Add(label19);
            panel7.Controls.Add(label20);
            panel7.Controls.Add(label21);
            panel7.Controls.Add(pictureBox4);
            panel7.Location = new Point(34, 63);
            panel7.Name = "panel7";
            panel7.Size = new Size(200, 300);
            panel7.TabIndex = 39;
            // 
            // button9
            // 
            button9.BackColor = Color.FromArgb(31, 34, 61);
            button9.ForeColor = Color.White;
            button9.Location = new Point(13, 242);
            button9.Name = "button9";
            button9.Size = new Size(126, 32);
            button9.TabIndex = 14;
            button9.Text = "View";
            button9.UseVisualStyleBackColor = false;
            // 
            // button10
            // 
            button10.BackColor = Color.FromArgb(46, 196, 182);
            button10.ForeColor = Color.White;
            button10.Location = new Point(13, 204);
            button10.Name = "button10";
            button10.Size = new Size(126, 32);
            button10.TabIndex = 12;
            button10.Text = "Add Cart";
            button10.UseVisualStyleBackColor = false;
            // 
            // label19
            // 
            label19.AutoSize = true;
            label19.ForeColor = Color.Red;
            label19.Location = new Point(13, 179);
            label19.Name = "label19";
            label19.Size = new Size(76, 20);
            label19.TabIndex = 13;
            label19.Text = "₱ 8,795.00";
            // 
            // label20
            // 
            label20.AutoSize = true;
            label20.Location = new Point(13, 150);
            label20.Name = "label20";
            label20.Size = new Size(104, 20);
            label20.TabIndex = 12;
            label20.Text = "Product Name";
            // 
            // label21
            // 
            label21.AutoSize = true;
            label21.Location = new Point(13, 129);
            label21.Name = "label21";
            label21.Size = new Size(88, 20);
            label21.TabIndex = 12;
            label21.Text = "Brand Label";
            // 
            // pictureBox4
            // 
            pictureBox4.Location = new Point(13, 11);
            pictureBox4.Name = "pictureBox4";
            pictureBox4.Size = new Size(174, 104);
            pictureBox4.TabIndex = 12;
            pictureBox4.TabStop = false;
            // 
            // picBoxLeft
            // 
            picBoxLeft.Image = (Image)resources.GetObject("picBoxLeft.Image");
            picBoxLeft.Location = new Point(272, 8);
            picBoxLeft.Name = "picBoxLeft";
            picBoxLeft.Size = new Size(23, 25);
            picBoxLeft.SizeMode = PictureBoxSizeMode.Zoom;
            picBoxLeft.TabIndex = 3;
            picBoxLeft.TabStop = false;
            picBoxLeft.Click += picBoxLeft_Click;
            picBoxLeft.MouseEnter += picBoxLeft_MouseEnter;
            picBoxLeft.MouseLeave += picBoxLeft_MouseLeave;
            // 
            // panelFormRight
            // 
            panelFormRight.Controls.Add(btnUploadImage);
            panelFormRight.Controls.Add(picProductImage);
            panelFormRight.Controls.Add(txtPartNumber);
            panelFormRight.Controls.Add(label8);
            panelFormRight.Controls.Add(picBoxRight);
            panelFormRight.Controls.Add(numStock);
            panelFormRight.Controls.Add(numPrice);
            panelFormRight.Controls.Add(btnClear);
            panelFormRight.Controls.Add(btnSave);
            panelFormRight.Controls.Add(txtBrand);
            panelFormRight.Controls.Add(cmbCategory);
            panelFormRight.Controls.Add(txtName);
            panelFormRight.Controls.Add(label7);
            panelFormRight.Controls.Add(label6);
            panelFormRight.Controls.Add(label5);
            panelFormRight.Controls.Add(label4);
            panelFormRight.Controls.Add(label3);
            panelFormRight.Dock = DockStyle.Right;
            panelFormRight.Location = new Point(1199, 0);
            panelFormRight.Name = "panelFormRight";
            panelFormRight.Size = new Size(10, 495);
            panelFormRight.TabIndex = 1;
            // 
            // btnUploadImage
            // 
            btnUploadImage.BackColor = Color.FromArgb(255, 181, 71);
            btnUploadImage.FlatAppearance.BorderSize = 0;
            btnUploadImage.FlatStyle = FlatStyle.Flat;
            btnUploadImage.ForeColor = Color.FromArgb(18, 18, 32);
            btnUploadImage.Location = new Point(265, 330);
            btnUploadImage.Name = "btnUploadImage";
            btnUploadImage.Size = new Size(134, 29);
            btnUploadImage.TabIndex = 8;
            btnUploadImage.Text = "Upload Image";
            btnUploadImage.UseVisualStyleBackColor = false;
            btnUploadImage.Click += btnUploadImage_Click;
            // 
            // picProductImage
            // 
            picProductImage.BackColor = Color.Silver;
            picProductImage.Location = new Point(243, 365);
            picProductImage.Name = "picProductImage";
            picProductImage.Size = new Size(176, 118);
            picProductImage.TabIndex = 21;
            picProductImage.TabStop = false;
            // 
            // txtPartNumber
            // 
            txtPartNumber.BackColor = Color.FromArgb(34, 33, 74);
            txtPartNumber.BorderStyle = BorderStyle.None;
            txtPartNumber.ForeColor = Color.White;
            txtPartNumber.Location = new Point(179, 64);
            txtPartNumber.Name = "txtPartNumber";
            txtPartNumber.Size = new Size(193, 20);
            txtPartNumber.TabIndex = 17;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.ForeColor = Color.White;
            label8.Location = new Point(41, 66);
            label8.Name = "label8";
            label8.Size = new Size(95, 20);
            label8.TabIndex = 16;
            label8.Text = "Part Number:";
            // 
            // picBoxRight
            // 
            picBoxRight.Image = (Image)resources.GetObject("picBoxRight.Image");
            picBoxRight.Location = new Point(16, 8);
            picBoxRight.Name = "picBoxRight";
            picBoxRight.Size = new Size(23, 25);
            picBoxRight.SizeMode = PictureBoxSizeMode.Zoom;
            picBoxRight.TabIndex = 15;
            picBoxRight.TabStop = false;
            picBoxRight.Click += picBoxRight_Click;
            picBoxRight.MouseEnter += picBoxRight_MouseEnter;
            picBoxRight.MouseLeave += picBoxRight_MouseLeave;
            // 
            // numStock
            // 
            numStock.BackColor = Color.FromArgb(34, 33, 74);
            numStock.BorderStyle = BorderStyle.None;
            numStock.ForeColor = Color.White;
            numStock.Location = new Point(179, 271);
            numStock.Name = "numStock";
            numStock.Size = new Size(150, 23);
            numStock.TabIndex = 14;
            // 
            // numPrice
            // 
            numPrice.BackColor = Color.FromArgb(34, 33, 74);
            numPrice.BorderStyle = BorderStyle.None;
            numPrice.DecimalPlaces = 2;
            numPrice.ForeColor = Color.White;
            numPrice.Location = new Point(179, 230);
            numPrice.Maximum = new decimal(new int[] { 1000000, 0, 0, 0 });
            numPrice.Name = "numPrice";
            numPrice.Size = new Size(150, 23);
            numPrice.TabIndex = 13;
            numPrice.ThousandsSeparator = true;
            // 
            // btnClear
            // 
            btnClear.BackColor = Color.FromArgb(231, 29, 54);
            btnClear.FlatAppearance.BorderSize = 0;
            btnClear.FlatStyle = FlatStyle.Flat;
            btnClear.Location = new Point(54, 398);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(94, 29);
            btnClear.TabIndex = 11;
            btnClear.Text = "Clear";
            btnClear.UseVisualStyleBackColor = false;
            btnClear.Click += btnClear_Click;
            // 
            // btnSave
            // 
            btnSave.BackColor = Color.LightSeaGreen;
            btnSave.FlatAppearance.BorderColor = Color.FromArgb(64, 64, 64);
            btnSave.FlatAppearance.BorderSize = 0;
            btnSave.FlatStyle = FlatStyle.Flat;
            btnSave.Location = new Point(54, 336);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(94, 29);
            btnSave.TabIndex = 10;
            btnSave.Text = "Save";
            btnSave.UseVisualStyleBackColor = false;
            btnSave.Click += btnSave_Click;
            // 
            // txtBrand
            // 
            txtBrand.BackColor = Color.FromArgb(34, 33, 74);
            txtBrand.BorderStyle = BorderStyle.None;
            txtBrand.ForeColor = Color.White;
            txtBrand.Location = new Point(179, 187);
            txtBrand.Name = "txtBrand";
            txtBrand.Size = new Size(193, 20);
            txtBrand.TabIndex = 7;
            // 
            // cmbCategory
            // 
            cmbCategory.BackColor = Color.FromArgb(34, 33, 74);
            cmbCategory.FlatStyle = FlatStyle.Flat;
            cmbCategory.ForeColor = Color.White;
            cmbCategory.FormattingEnabled = true;
            cmbCategory.Location = new Point(179, 145);
            cmbCategory.Name = "cmbCategory";
            cmbCategory.Size = new Size(193, 28);
            cmbCategory.TabIndex = 6;
            // 
            // txtName
            // 
            txtName.BackColor = Color.FromArgb(34, 33, 74);
            txtName.BorderStyle = BorderStyle.None;
            txtName.ForeColor = Color.White;
            txtName.Location = new Point(179, 106);
            txtName.Name = "txtName";
            txtName.Size = new Size(193, 20);
            txtName.TabIndex = 5;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.ForeColor = Color.White;
            label7.Location = new Point(43, 273);
            label7.Name = "label7";
            label7.Size = new Size(48, 20);
            label7.TabIndex = 4;
            label7.Text = "Stock:";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.ForeColor = Color.White;
            label6.Location = new Point(43, 230);
            label6.Name = "label6";
            label6.Size = new Size(44, 20);
            label6.TabIndex = 3;
            label6.Text = "Price:";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.ForeColor = Color.White;
            label5.Location = new Point(43, 187);
            label5.Name = "label5";
            label5.Size = new Size(51, 20);
            label5.TabIndex = 2;
            label5.Text = "Brand:";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.ForeColor = Color.White;
            label4.Location = new Point(41, 145);
            label4.Name = "label4";
            label4.Size = new Size(91, 20);
            label4.TabIndex = 1;
            label4.Text = "Category ID:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.ForeColor = Color.White;
            label3.Location = new Point(41, 109);
            label3.Name = "label3";
            label3.Size = new Size(52, 20);
            label3.TabIndex = 0;
            label3.Text = "Name:";
            // 
            // dgvProducts
            // 
            dgvProducts.AllowUserToAddRows = false;
            dgvProducts.AllowUserToDeleteRows = false;
            dgvProducts.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvProducts.BorderStyle = BorderStyle.None;
            dgvProducts.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = Color.Gainsboro;
            dataGridViewCellStyle1.Font = new Font("Segoe UI", 9F);
            dataGridViewCellStyle1.ForeColor = SystemColors.WindowText;
            dataGridViewCellStyle1.SelectionBackColor = SystemColors.Control;
            dataGridViewCellStyle1.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = DataGridViewTriState.True;
            dgvProducts.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            dgvProducts.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvProducts.EnableHeadersVisualStyles = false;
            dgvProducts.GridColor = Color.WhiteSmoke;
            dgvProducts.Location = new Point(74, 39);
            dgvProducts.Name = "dgvProducts";
            dgvProducts.ReadOnly = true;
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = Color.Gainsboro;
            dataGridViewCellStyle2.Font = new Font("Segoe UI", 9F);
            dataGridViewCellStyle2.ForeColor = SystemColors.WindowText;
            dataGridViewCellStyle2.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.True;
            dgvProducts.RowHeadersDefaultCellStyle = dataGridViewCellStyle2;
            dgvProducts.RowHeadersVisible = false;
            dgvProducts.RowHeadersWidth = 51;
            dataGridViewCellStyle3.BackColor = Color.WhiteSmoke;
            dataGridViewCellStyle3.ForeColor = Color.Black;
            dataGridViewCellStyle3.SelectionBackColor = Color.LightSeaGreen;
            dgvProducts.RowsDefaultCellStyle = dataGridViewCellStyle3;
            dgvProducts.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvProducts.Size = new Size(1024, 425);
            dgvProducts.TabIndex = 0;
            dgvProducts.CellClick += dgvProducts_CellClick;
            // 
            // lblTotalProducts
            // 
            lblTotalProducts.AutoSize = true;
            lblTotalProducts.Font = new Font("Segoe UI Black", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTotalProducts.ForeColor = Color.SpringGreen;
            lblTotalProducts.Location = new Point(74, 13);
            lblTotalProducts.Name = "lblTotalProducts";
            lblTotalProducts.Size = new Size(136, 20);
            lblTotalProducts.TabIndex = 56;
            lblTotalProducts.Text = "Total Products: 0";
            // 
            // FormProduct
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(31, 34, 61);
            ClientSize = new Size(1209, 569);
            Controls.Add(panel3);
            Controls.Add(panel2);
            Controls.Add(panel1);
            FormBorderStyle = FormBorderStyle.None;
            Name = "FormProduct";
            Text = "FormProduct";
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)btnBack).EndInit();
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)picSearch).EndInit();
            panel3.ResumeLayout(false);
            panel3.PerformLayout();
            panelFormLeft.ResumeLayout(false);
            panel4.ResumeLayout(false);
            panel4.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            panel7.ResumeLayout(false);
            panel7.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox4).EndInit();
            ((System.ComponentModel.ISupportInitialize)picBoxLeft).EndInit();
            panelFormRight.ResumeLayout(false);
            panelFormRight.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)picProductImage).EndInit();
            ((System.ComponentModel.ISupportInitialize)picBoxRight).EndInit();
            ((System.ComponentModel.ISupportInitialize)numStock).EndInit();
            ((System.ComponentModel.ISupportInitialize)numPrice).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvProducts).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private Label label1;
        private PictureBox btnBack;
        private Label label2;
        private Panel panel2;
        private PictureBox picSearch;
        private Button btnDelete;
        private Button btnAdd;
        private TextBox txtSearch;
        private Panel panel3;
        private DataGridView dgvProducts;
        private Panel panelFormRight;
        private TextBox txtBrand;
        private ComboBox cmbCategory;
        private TextBox txtName;
        private Label label7;
        private Label label6;
        private Label label5;
        private Label label4;
        private Label label3;
        private Panel panelFormLeft;
        private Button btnClear;
        private Button btnSave;
        private NumericUpDown numStock;
        private NumericUpDown numPrice;
        private PictureBox picBoxRight;
        private PictureBox picBoxLeft;
        private Button btnEdit;
        private TextBox txtPartNumber;
        private Label label8;
        private Panel panel4;
        private Button button1;
        private Button button2;
        private Label label9;
        private Label label10;
        private Label label11;
        private PictureBox pictureBox1;
        private Panel panel7;
        private Button button9;
        private Button button10;
        private Label label19;
        private Label label20;
        private Label label21;
        private PictureBox pictureBox4;
        private Panel panel5;
        private Panel panel8;
        private Panel panel6;
        private Panel panel9;
        private Panel panel11;
        private Panel panel10;
        private Button btnUploadImage;
        private PictureBox picProductImage;
        private Label lblTotalProducts;
    }
}