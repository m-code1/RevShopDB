namespace RevShopDB_1
{
    partial class DashboardForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(DashboardForm));
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea1 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Legend legend1 = new System.Windows.Forms.DataVisualization.Charting.Legend();
            System.Windows.Forms.DataVisualization.Charting.Series series1 = new System.Windows.Forms.DataVisualization.Charting.Series();
            panel1 = new Panel();
            label1 = new Label();
            btnBackdash = new PictureBox();
            label2 = new Label();
            chart1 = new System.Windows.Forms.DataVisualization.Charting.Chart();
            lblDailyRevenue = new Label();
            lblOrderCount = new Label();
            lblStockAlert = new Label();
            label3 = new Label();
            label4 = new Label();
            label = new Label();
            pnlTotalRevenue = new Panel();
            pnlOrderCount = new Panel();
            pnlStockAlert = new Panel();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)btnBackdash).BeginInit();
            ((System.ComponentModel.ISupportInitialize)chart1).BeginInit();
            pnlTotalRevenue.SuspendLayout();
            pnlOrderCount.SuspendLayout();
            pnlStockAlert.SuspendLayout();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.BackColor = Color.FromArgb(31, 34, 61);
            panel1.Controls.Add(label1);
            panel1.Controls.Add(btnBackdash);
            panel1.Controls.Add(label2);
            panel1.Dock = DockStyle.Top;
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(1360, 10);
            panel1.TabIndex = 0;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.White;
            label1.Location = new Point(459, 11);
            label1.Name = "label1";
            label1.Size = new Size(130, 31);
            label1.TabIndex = 9;
            label1.Text = "Dashboard";
            // 
            // btnBackdash
            // 
            btnBackdash.Image = (Image)resources.GetObject("btnBackdash.Image");
            btnBackdash.Location = new Point(25, 6);
            btnBackdash.Name = "btnBackdash";
            btnBackdash.Size = new Size(51, 37);
            btnBackdash.SizeMode = PictureBoxSizeMode.Zoom;
            btnBackdash.TabIndex = 8;
            btnBackdash.TabStop = false;
            btnBackdash.Click += btnBackdash_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.ForeColor = Color.White;
            label2.Location = new Point(82, 9);
            label2.Name = "label2";
            label2.Size = new Size(139, 31);
            label2.TabIndex = 7;
            label2.Text = "RevShopDB";
            // 
            // chart1
            // 
            chart1.Anchor = AnchorStyles.None;
            chart1.BorderlineDashStyle = System.Windows.Forms.DataVisualization.Charting.ChartDashStyle.Solid;
            chartArea1.BackColor = Color.Transparent;
            chartArea1.Name = "ChartArea1";
            chart1.ChartAreas.Add(chartArea1);
            legend1.BackColor = Color.Transparent;
            legend1.Enabled = false;
            legend1.ForeColor = Color.White;
            legend1.Name = "Legend1";
            chart1.Legends.Add(legend1);
            chart1.Location = new Point(227, 34);
            chart1.Name = "chart1";
            chart1.Palette = System.Windows.Forms.DataVisualization.Charting.ChartColorPalette.None;
            series1.BorderWidth = 3;
            series1.ChartArea = "ChartArea1";
            series1.ChartType = System.Windows.Forms.DataVisualization.Charting.SeriesChartType.Spline;
            series1.IsValueShownAsLabel = true;
            series1.LabelForeColor = Color.SpringGreen;
            series1.Legend = "Legend1";
            series1.MarkerSize = 10;
            series1.MarkerStyle = System.Windows.Forms.DataVisualization.Charting.MarkerStyle.Circle;
            series1.Name = "Series1";
            chart1.Series.Add(series1);
            chart1.Size = new Size(720, 525);
            chart1.TabIndex = 1;
            chart1.Text = "chart1";
            // 
            // lblDailyRevenue
            // 
            lblDailyRevenue.AutoSize = true;
            lblDailyRevenue.ForeColor = Color.Orange;
            lblDailyRevenue.Location = new Point(128, 13);
            lblDailyRevenue.Name = "lblDailyRevenue";
            lblDailyRevenue.Size = new Size(26, 20);
            lblDailyRevenue.TabIndex = 2;
            lblDailyRevenue.Text = "₱0";
            // 
            // lblOrderCount
            // 
            lblOrderCount.AutoSize = true;
            lblOrderCount.ForeColor = Color.LimeGreen;
            lblOrderCount.Location = new Point(116, 13);
            lblOrderCount.Name = "lblOrderCount";
            lblOrderCount.Size = new Size(65, 20);
            lblOrderCount.TabIndex = 3;
            lblOrderCount.Text = "0 Orders";
            // 
            // lblStockAlert
            // 
            lblStockAlert.AutoSize = true;
            lblStockAlert.ForeColor = Color.Red;
            lblStockAlert.Location = new Point(107, 12);
            lblStockAlert.Name = "lblStockAlert";
            lblStockAlert.Size = new Size(88, 20);
            lblStockAlert.TabIndex = 4;
            lblStockAlert.Text = "0 Low Stock";
            lblStockAlert.Click += lblStockAlert_Click;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.ForeColor = Color.Orange;
            label3.Location = new Point(17, 13);
            label3.Name = "label3";
            label3.Size = new Size(105, 20);
            label3.TabIndex = 5;
            label3.Text = "Total Revenue:";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.ForeColor = Color.LimeGreen;
            label4.Location = new Point(17, 13);
            label4.Name = "label4";
            label4.Size = new Size(93, 20);
            label4.TabIndex = 6;
            label4.Text = "Order Count:";
            // 
            // label
            // 
            label.AutoSize = true;
            label.ForeColor = Color.Red;
            label.Location = new Point(17, 12);
            label.Name = "label";
            label.Size = new Size(84, 20);
            label.TabIndex = 7;
            label.Text = "Stock Alert:";
            // 
            // pnlTotalRevenue
            // 
            pnlTotalRevenue.Anchor = AnchorStyles.None;
            pnlTotalRevenue.BackColor = Color.FromArgb(18, 18, 32);
            pnlTotalRevenue.Controls.Add(lblDailyRevenue);
            pnlTotalRevenue.Controls.Add(label3);
            pnlTotalRevenue.Location = new Point(991, 34);
            pnlTotalRevenue.Name = "pnlTotalRevenue";
            pnlTotalRevenue.Size = new Size(330, 125);
            pnlTotalRevenue.TabIndex = 8;
            // 
            // pnlOrderCount
            // 
            pnlOrderCount.Anchor = AnchorStyles.None;
            pnlOrderCount.BackColor = Color.FromArgb(18, 18, 32);
            pnlOrderCount.Controls.Add(lblOrderCount);
            pnlOrderCount.Controls.Add(label4);
            pnlOrderCount.Location = new Point(991, 190);
            pnlOrderCount.Name = "pnlOrderCount";
            pnlOrderCount.Size = new Size(330, 125);
            pnlOrderCount.TabIndex = 9;
            // 
            // pnlStockAlert
            // 
            pnlStockAlert.Anchor = AnchorStyles.None;
            pnlStockAlert.BackColor = Color.FromArgb(18, 18, 32);
            pnlStockAlert.Controls.Add(lblStockAlert);
            pnlStockAlert.Controls.Add(label);
            pnlStockAlert.Location = new Point(991, 344);
            pnlStockAlert.Name = "pnlStockAlert";
            pnlStockAlert.Size = new Size(330, 125);
            pnlStockAlert.TabIndex = 10;
            // 
            // DashboardForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(34, 33, 74);
            ClientSize = new Size(1360, 613);
            Controls.Add(chart1);
            Controls.Add(pnlStockAlert);
            Controls.Add(pnlTotalRevenue);
            Controls.Add(panel1);
            Controls.Add(pnlOrderCount);
            FormBorderStyle = FormBorderStyle.None;
            Name = "DashboardForm";
            Text = "DashboardForm";
            Load += DashboardForm_Load;
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)btnBackdash).EndInit();
            ((System.ComponentModel.ISupportInitialize)chart1).EndInit();
            pnlTotalRevenue.ResumeLayout(false);
            pnlTotalRevenue.PerformLayout();
            pnlOrderCount.ResumeLayout(false);
            pnlOrderCount.PerformLayout();
            pnlStockAlert.ResumeLayout(false);
            pnlStockAlert.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private PictureBox btnBackdash;
        private Label label2;
        private Label label1;
        private System.Windows.Forms.DataVisualization.Charting.Chart chart1;
        private Label lblDailyRevenue;
        private Label lblOrderCount;
        private Label lblStockAlert;
        private Label label3;
        private Label label4;
        private Label label;
        private Panel pnlTotalRevenue;
        private Panel pnlOrderCount;
        private Panel pnlStockAlert;
    }
}