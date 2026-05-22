namespace RevShopDB_1
{
    partial class ReceiptForm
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
            lblShopName = new Label();
            lblReceiptCustomer = new Label();
            lblInvoiceNo = new Label();
            label4 = new Label();
            lblReceiptTotal = new Label();
            rtbItems = new RichTextBox();
            btnPrintReceipt = new Button();
            btnOK = new Button();
            label1 = new Label();
            SuspendLayout();
            // 
            // lblShopName
            // 
            lblShopName.AutoSize = true;
            lblShopName.ForeColor = Color.White;
            lblShopName.Location = new Point(182, 28);
            lblShopName.Name = "lblShopName";
            lblShopName.Size = new Size(97, 20);
            lblShopName.TabIndex = 0;
            lblShopName.Text = "REVSHOP DB";
            // 
            // lblReceiptCustomer
            // 
            lblReceiptCustomer.AutoSize = true;
            lblReceiptCustomer.ForeColor = Color.White;
            lblReceiptCustomer.Location = new Point(75, 118);
            lblReceiptCustomer.Name = "lblReceiptCustomer";
            lblReceiptCustomer.Size = new Size(133, 20);
            lblReceiptCustomer.TabIndex = 1;
            lblReceiptCustomer.Text = "Customer: Walk-in ";
            // 
            // lblInvoiceNo
            // 
            lblInvoiceNo.AutoSize = true;
            lblInvoiceNo.ForeColor = Color.White;
            lblInvoiceNo.Location = new Point(75, 80);
            lblInvoiceNo.Name = "lblInvoiceNo";
            lblInvoiceNo.Size = new Size(114, 20);
            lblInvoiceNo.TabIndex = 2;
            lblInvoiceNo.Text = "Invoice #XXXXX";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.ForeColor = Color.White;
            label4.Location = new Point(75, 313);
            label4.Name = "label4";
            label4.Size = new Size(110, 20);
            label4.TabIndex = 3;
            label4.Text = "Change: ₱ 0.00 ";
            // 
            // lblReceiptTotal
            // 
            lblReceiptTotal.AutoSize = true;
            lblReceiptTotal.ForeColor = Color.White;
            lblReceiptTotal.Location = new Point(75, 361);
            lblReceiptTotal.Name = "lblReceiptTotal";
            lblReceiptTotal.Size = new Size(89, 20);
            lblReceiptTotal.TabIndex = 4;
            lblReceiptTotal.Text = "Total: ₱ 0.00";
            // 
            // rtbItems
            // 
            rtbItems.BackColor = Color.FromArgb(20, 20, 40);
            rtbItems.ForeColor = Color.White;
            rtbItems.Location = new Point(75, 170);
            rtbItems.Name = "rtbItems";
            rtbItems.ReadOnly = true;
            rtbItems.Size = new Size(329, 127);
            rtbItems.TabIndex = 5;
            rtbItems.Text = "";
            // 
            // btnPrintReceipt
            // 
            btnPrintReceipt.Location = new Point(75, 467);
            btnPrintReceipt.Name = "btnPrintReceipt";
            btnPrintReceipt.Size = new Size(94, 29);
            btnPrintReceipt.TabIndex = 6;
            btnPrintReceipt.Text = "Print Receipt ";
            btnPrintReceipt.UseVisualStyleBackColor = true;
            btnPrintReceipt.Click += btnPrintReceipt_Click;
            // 
            // btnOK
            // 
            btnOK.Location = new Point(249, 467);
            btnOK.Name = "btnOK";
            btnOK.Size = new Size(94, 29);
            btnOK.TabIndex = 7;
            btnOK.Text = "OK / Close";
            btnOK.UseVisualStyleBackColor = true;
            btnOK.Click += btnOK_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.ForeColor = Color.White;
            label1.Location = new Point(118, 429);
            label1.Name = "label1";
            label1.Size = new Size(199, 20);
            label1.TabIndex = 8;
            label1.Text = "Thank you for your purchase!";
            // 
            // ReceiptForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(14, 14, 30);
            ClientSize = new Size(488, 526);
            Controls.Add(label1);
            Controls.Add(btnOK);
            Controls.Add(btnPrintReceipt);
            Controls.Add(rtbItems);
            Controls.Add(lblReceiptTotal);
            Controls.Add(label4);
            Controls.Add(lblInvoiceNo);
            Controls.Add(lblReceiptCustomer);
            Controls.Add(lblShopName);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Name = "ReceiptForm";
            Text = "ReceiptForm";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblShopName;
        private Label lblReceiptCustomer;
        private Label lblInvoiceNo;
        private Label label4;
        private Label lblReceiptTotal;
        private RichTextBox rtbItems;
        private Button btnPrintReceipt;
        private Button btnOK;
        private Label label1;
    }
}