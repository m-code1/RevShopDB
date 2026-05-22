namespace RevShopDB_1
{
    partial class CategoriesForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(CategoriesForm));
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle3 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle4 = new DataGridViewCellStyle();
            panel1 = new Panel();
            label1 = new Label();
            btnBackCat = new PictureBox();
            label2 = new Label();
            panel2 = new Panel();
            panel5 = new Panel();
            txtSearch = new TextBox();
            picSearch = new PictureBox();
            splitContainer1 = new SplitContainer();
            label7 = new Label();
            dgvCategories = new DataGridView();
            lblTotalCategories = new Label();
            panel3 = new Panel();
            btnDelete = new Button();
            btnEdit = new Button();
            btnClear = new Button();
            btnSave = new Button();
            txtCategoryName = new TextBox();
            label5 = new Label();
            label4 = new Label();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)btnBackCat).BeginInit();
            panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)picSearch).BeginInit();
            ((System.ComponentModel.ISupportInitialize)splitContainer1).BeginInit();
            splitContainer1.Panel1.SuspendLayout();
            splitContainer1.Panel2.SuspendLayout();
            splitContainer1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvCategories).BeginInit();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.Controls.Add(label1);
            panel1.Controls.Add(btnBackCat);
            panel1.Controls.Add(label2);
            panel1.Dock = DockStyle.Top;
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(1162, 10);
            panel1.TabIndex = 0;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.White;
            label1.Location = new Point(509, 13);
            label1.Name = "label1";
            label1.Size = new Size(231, 31);
            label1.TabIndex = 5;
            label1.Text = "Manage Categories  ";
            // 
            // btnBackCat
            // 
            btnBackCat.Image = (Image)resources.GetObject("btnBackCat.Image");
            btnBackCat.Location = new Point(32, 10);
            btnBackCat.Name = "btnBackCat";
            btnBackCat.Size = new Size(51, 37);
            btnBackCat.SizeMode = PictureBoxSizeMode.Zoom;
            btnBackCat.TabIndex = 4;
            btnBackCat.TabStop = false;
            btnBackCat.Click += btnBackCat_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.ForeColor = Color.White;
            label2.Location = new Point(89, 13);
            label2.Name = "label2";
            label2.Size = new Size(139, 31);
            label2.TabIndex = 3;
            label2.Text = "RevShopDB";
            // 
            // panel2
            // 
            panel2.BackColor = Color.FromArgb(34, 33, 74);
            panel2.Controls.Add(panel5);
            panel2.Controls.Add(txtSearch);
            panel2.Controls.Add(picSearch);
            panel2.Dock = DockStyle.Top;
            panel2.Location = new Point(0, 10);
            panel2.Name = "panel2";
            panel2.Size = new Size(1162, 55);
            panel2.TabIndex = 1;
            // 
            // panel5
            // 
            panel5.BackColor = Color.LightSeaGreen;
            panel5.Location = new Point(200, 39);
            panel5.Name = "panel5";
            panel5.Size = new Size(289, 2);
            panel5.TabIndex = 17;
            // 
            // txtSearch
            // 
            txtSearch.BackColor = Color.FromArgb(34, 33, 74);
            txtSearch.BorderStyle = BorderStyle.None;
            txtSearch.ForeColor = Color.White;
            txtSearch.Location = new Point(202, 16);
            txtSearch.Name = "txtSearch";
            txtSearch.Size = new Size(353, 20);
            txtSearch.TabIndex = 7;
            txtSearch.TextChanged += txtSearch_TextChanged;
            // 
            // picSearch
            // 
            picSearch.Image = (Image)resources.GetObject("picSearch.Image");
            picSearch.Location = new Point(148, 8);
            picSearch.Name = "picSearch";
            picSearch.Size = new Size(48, 36);
            picSearch.SizeMode = PictureBoxSizeMode.Zoom;
            picSearch.TabIndex = 6;
            picSearch.TabStop = false;
            // 
            // splitContainer1
            // 
            splitContainer1.Dock = DockStyle.Fill;
            splitContainer1.ForeColor = Color.White;
            splitContainer1.Location = new Point(0, 65);
            splitContainer1.Name = "splitContainer1";
            // 
            // splitContainer1.Panel1
            // 
            splitContainer1.Panel1.BackColor = Color.FromArgb(34, 33, 74);
            splitContainer1.Panel1.Controls.Add(label7);
            splitContainer1.Panel1.Controls.Add(dgvCategories);
            splitContainer1.Panel1.Controls.Add(lblTotalCategories);
            splitContainer1.Panel1.ForeColor = Color.Black;
            // 
            // splitContainer1.Panel2
            // 
            splitContainer1.Panel2.BackColor = Color.FromArgb(34, 33, 74);
            splitContainer1.Panel2.Controls.Add(panel3);
            splitContainer1.Panel2.Controls.Add(btnDelete);
            splitContainer1.Panel2.Controls.Add(btnEdit);
            splitContainer1.Panel2.Controls.Add(btnClear);
            splitContainer1.Panel2.Controls.Add(btnSave);
            splitContainer1.Panel2.Controls.Add(txtCategoryName);
            splitContainer1.Panel2.Controls.Add(label5);
            splitContainer1.Panel2.Controls.Add(label4);
            splitContainer1.Panel2.ForeColor = Color.Black;
            splitContainer1.Size = new Size(1162, 518);
            splitContainer1.SplitterDistance = 707;
            splitContainer1.TabIndex = 2;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label7.ForeColor = Color.White;
            label7.Location = new Point(32, 20);
            label7.Name = "label7";
            label7.Size = new Size(131, 23);
            label7.TabIndex = 13;
            label7.Text = "CATEGORY LIST";
            // 
            // dgvCategories
            // 
            dgvCategories.AllowUserToAddRows = false;
            dgvCategories.AllowUserToDeleteRows = false;
            dgvCategories.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvCategories.BackgroundColor = Color.FromArgb(34, 33, 74);
            dgvCategories.BorderStyle = BorderStyle.None;
            dgvCategories.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = Color.Gainsboro;
            dataGridViewCellStyle1.Font = new Font("Segoe UI", 9F);
            dataGridViewCellStyle1.ForeColor = Color.Black;
            dataGridViewCellStyle1.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = DataGridViewTriState.True;
            dgvCategories.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            dgvCategories.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = SystemColors.Window;
            dataGridViewCellStyle2.Font = new Font("Segoe UI", 9F);
            dataGridViewCellStyle2.ForeColor = Color.Black;
            dataGridViewCellStyle2.SelectionBackColor = Color.LightSeaGreen;
            dataGridViewCellStyle2.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.False;
            dgvCategories.DefaultCellStyle = dataGridViewCellStyle2;
            dgvCategories.EnableHeadersVisualStyles = false;
            dgvCategories.Location = new Point(32, 84);
            dgvCategories.Name = "dgvCategories";
            dgvCategories.ReadOnly = true;
            dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = SystemColors.Control;
            dataGridViewCellStyle3.Font = new Font("Segoe UI", 9F);
            dataGridViewCellStyle3.ForeColor = Color.White;
            dataGridViewCellStyle3.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle3.WrapMode = DataGridViewTriState.True;
            dgvCategories.RowHeadersDefaultCellStyle = dataGridViewCellStyle3;
            dgvCategories.RowHeadersVisible = false;
            dgvCategories.RowHeadersWidth = 51;
            dataGridViewCellStyle4.BackColor = Color.WhiteSmoke;
            dgvCategories.RowsDefaultCellStyle = dataGridViewCellStyle4;
            dgvCategories.Size = new Size(464, 337);
            dgvCategories.TabIndex = 13;
            dgvCategories.CellClick += dgvCategories_CellClick;
            // 
            // lblTotalCategories
            // 
            lblTotalCategories.AutoSize = true;
            lblTotalCategories.ForeColor = Color.SpringGreen;
            lblTotalCategories.Location = new Point(31, 57);
            lblTotalCategories.Name = "lblTotalCategories";
            lblTotalCategories.Size = new Size(132, 20);
            lblTotalCategories.TabIndex = 16;
            lblTotalCategories.Text = "Total Categories: 8";
            // 
            // panel3
            // 
            panel3.BackColor = Color.LightSeaGreen;
            panel3.Location = new Point(36, 130);
            panel3.Name = "panel3";
            panel3.Size = new Size(289, 2);
            panel3.TabIndex = 18;
            // 
            // btnDelete
            // 
            btnDelete.BackColor = Color.FromArgb(231, 29, 54);
            btnDelete.FlatStyle = FlatStyle.Flat;
            btnDelete.Location = new Point(222, 281);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(94, 44);
            btnDelete.TabIndex = 16;
            btnDelete.Text = "Delete";
            btnDelete.UseVisualStyleBackColor = false;
            btnDelete.Click += btnDelete_Click;
            // 
            // btnEdit
            // 
            btnEdit.BackColor = Color.FromArgb(255, 181, 71);
            btnEdit.FlatStyle = FlatStyle.Flat;
            btnEdit.ForeColor = Color.Black;
            btnEdit.Location = new Point(43, 281);
            btnEdit.Name = "btnEdit";
            btnEdit.Size = new Size(94, 44);
            btnEdit.TabIndex = 16;
            btnEdit.Text = "Edit";
            btnEdit.UseVisualStyleBackColor = false;
            btnEdit.Click += btnEdit_Click;
            // 
            // btnClear
            // 
            btnClear.BackColor = Color.FromArgb(103, 123, 142);
            btnClear.FlatStyle = FlatStyle.Flat;
            btnClear.Location = new Point(222, 211);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(94, 44);
            btnClear.TabIndex = 15;
            btnClear.Text = "Clear";
            btnClear.UseVisualStyleBackColor = false;
            btnClear.Click += btnClear_Click;
            // 
            // btnSave
            // 
            btnSave.BackColor = Color.FromArgb(46, 196, 182);
            btnSave.FlatStyle = FlatStyle.Flat;
            btnSave.Location = new Point(43, 211);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(94, 44);
            btnSave.TabIndex = 14;
            btnSave.Text = "Save";
            btnSave.UseVisualStyleBackColor = false;
            btnSave.Click += btnSave_Click;
            // 
            // txtCategoryName
            // 
            txtCategoryName.BackColor = Color.FromArgb(34, 33, 74);
            txtCategoryName.BorderStyle = BorderStyle.None;
            txtCategoryName.ForeColor = Color.White;
            txtCategoryName.Location = new Point(38, 101);
            txtCategoryName.Name = "txtCategoryName";
            txtCategoryName.Size = new Size(287, 20);
            txtCategoryName.TabIndex = 12;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.ForeColor = Color.White;
            label5.Location = new Point(38, 68);
            label5.Name = "label5";
            label5.Size = new Size(116, 20);
            label5.TabIndex = 10;
            label5.Text = "Category Name:";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label4.ForeColor = Color.White;
            label4.Location = new Point(38, 20);
            label4.Name = "label4";
            label4.Size = new Size(162, 23);
            label4.TabIndex = 10;
            label4.Text = "CATEGORY DETAILS";
            // 
            // CategoriesForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(31, 34, 61);
            ClientSize = new Size(1162, 583);
            Controls.Add(splitContainer1);
            Controls.Add(panel2);
            Controls.Add(panel1);
            FormBorderStyle = FormBorderStyle.None;
            Name = "CategoriesForm";
            Text = "CategoriesForm";
            Load += CategoriesForm_Load;
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)btnBackCat).EndInit();
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)picSearch).EndInit();
            splitContainer1.Panel1.ResumeLayout(false);
            splitContainer1.Panel1.PerformLayout();
            splitContainer1.Panel2.ResumeLayout(false);
            splitContainer1.Panel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)splitContainer1).EndInit();
            splitContainer1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvCategories).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private PictureBox btnBackCat;
        private Label label2;
        private Label label1;
        private Panel panel2;
        private TextBox txtSearch;
        private PictureBox picSearch;
        private SplitContainer splitContainer1;
        private Label label4;
        private Label label7;
        private DataGridView dgvCategories;
        private TextBox txtCategoryName;
        private Label label5;
        private Button btnClear;
        private Button btnSave;
        private Button btnEdit;
        private Button btnDelete;
        private Label lblTotalCategories;
        private Panel panel5;
        private Panel panel3;
    }
}