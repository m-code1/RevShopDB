namespace RevShopDB_1
{
    partial class ReportsForm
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
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea1 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Legend legend1 = new System.Windows.Forms.DataVisualization.Charting.Legend();
            System.Windows.Forms.DataVisualization.Charting.Series series1 = new System.Windows.Forms.DataVisualization.Charting.Series();
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea2 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Legend legend2 = new System.Windows.Forms.DataVisualization.Charting.Legend();
            System.Windows.Forms.DataVisualization.Charting.Series series2 = new System.Windows.Forms.DataVisualization.Charting.Series();
            panel1 = new Panel();
            btnExportPDF = new Button();
            btnGenerate = new Button();
            cmbFilter = new ComboBox();
            label2 = new Label();
            dtpTo = new DateTimePicker();
            lblTo = new Label();
            dtpFrom = new DateTimePicker();
            lblFrom = new Label();
            pnlRevenue = new Panel();
            lblRevenue = new Label();
            lblRevenueTitle = new Label();
            pnlUnits = new Panel();
            lblUnitsTitle = new Label();
            lblUnits = new Label();
            pnlOrders = new Panel();
            lblOrders = new Label();
            lblOrdersTitle = new Label();
            pnlLowStock = new Panel();
            lblLowStock = new Label();
            lblLowStockTitle = new Label();
            panel2 = new Panel();
            chartReport = new System.Windows.Forms.DataVisualization.Charting.Chart();
            panelTopProduct = new Panel();
            label1 = new Label();
            lblTopProducts = new Label();
            panelTransactionHistory = new Panel();
            dgvTransactionHistory = new DataGridView();
            txtTransactionSearch = new TextBox();
            label10 = new Label();
            btnPrintReport = new Button();
            btnExportExcel = new Button();
            btnSalesSummary = new Button();
            panel4 = new Panel();
            chartPie = new System.Windows.Forms.DataVisualization.Charting.Chart();
            panel1.SuspendLayout();
            pnlRevenue.SuspendLayout();
            pnlUnits.SuspendLayout();
            pnlOrders.SuspendLayout();
            pnlLowStock.SuspendLayout();
            panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)chartReport).BeginInit();
            panelTopProduct.SuspendLayout();
            panelTransactionHistory.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvTransactionHistory).BeginInit();
            panel4.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)chartPie).BeginInit();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.Controls.Add(btnExportPDF);
            panel1.Controls.Add(btnGenerate);
            panel1.Controls.Add(cmbFilter);
            panel1.Controls.Add(label2);
            panel1.Controls.Add(dtpTo);
            panel1.Controls.Add(lblTo);
            panel1.Controls.Add(dtpFrom);
            panel1.Controls.Add(lblFrom);
            panel1.Dock = DockStyle.Top;
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(1404, 50);
            panel1.TabIndex = 0;
            // 
            // btnExportPDF
            // 
            btnExportPDF.Anchor = AnchorStyles.Right;
            btnExportPDF.Location = new Point(1289, 8);
            btnExportPDF.Name = "btnExportPDF";
            btnExportPDF.Size = new Size(94, 29);
            btnExportPDF.TabIndex = 7;
            btnExportPDF.Text = "Export PDF";
            btnExportPDF.UseVisualStyleBackColor = true;
            btnExportPDF.Click += btnExportPDF_Click;
            // 
            // btnGenerate
            // 
            btnGenerate.Anchor = AnchorStyles.Right;
            btnGenerate.Location = new Point(1175, 8);
            btnGenerate.Name = "btnGenerate";
            btnGenerate.Size = new Size(94, 29);
            btnGenerate.TabIndex = 6;
            btnGenerate.Text = "Generate";
            btnGenerate.UseVisualStyleBackColor = true;
            btnGenerate.Click += btnGenerate_Click;
            // 
            // cmbFilter
            // 
            cmbFilter.FormattingEnabled = true;
            cmbFilter.Items.AddRange(new object[] { "Daily", "Weekly", "Monthly", "Yearly" });
            cmbFilter.Location = new Point(812, 8);
            cmbFilter.Name = "cmbFilter";
            cmbFilter.Size = new Size(110, 28);
            cmbFilter.TabIndex = 5;
            cmbFilter.SelectedIndexChanged += cmbFilter_SelectedIndexChanged;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.ForeColor = Color.White;
            label2.Location = new Point(761, 16);
            label2.Name = "label2";
            label2.Size = new Size(45, 20);
            label2.TabIndex = 4;
            label2.Text = "Filter:";
            // 
            // dtpTo
            // 
            dtpTo.Format = DateTimePickerFormat.Short;
            dtpTo.Location = new Point(384, 12);
            dtpTo.Name = "dtpTo";
            dtpTo.Size = new Size(135, 27);
            dtpTo.TabIndex = 3;
            // 
            // lblTo
            // 
            lblTo.AutoSize = true;
            lblTo.ForeColor = Color.White;
            lblTo.Location = new Point(350, 17);
            lblTo.Name = "lblTo";
            lblTo.Size = new Size(28, 20);
            lblTo.TabIndex = 2;
            lblTo.Text = "To:";
            // 
            // dtpFrom
            // 
            dtpFrom.Format = DateTimePickerFormat.Short;
            dtpFrom.Location = new Point(106, 12);
            dtpFrom.Name = "dtpFrom";
            dtpFrom.Size = new Size(117, 27);
            dtpFrom.TabIndex = 1;
            // 
            // lblFrom
            // 
            lblFrom.AutoSize = true;
            lblFrom.ForeColor = Color.White;
            lblFrom.Location = new Point(54, 17);
            lblFrom.Name = "lblFrom";
            lblFrom.Size = new Size(46, 20);
            lblFrom.TabIndex = 0;
            lblFrom.Text = "From:";
            // 
            // pnlRevenue
            // 
            pnlRevenue.BackColor = Color.Gainsboro;
            pnlRevenue.Controls.Add(lblRevenue);
            pnlRevenue.Controls.Add(lblRevenueTitle);
            pnlRevenue.Location = new Point(1040, 365);
            pnlRevenue.Name = "pnlRevenue";
            pnlRevenue.Size = new Size(125, 68);
            pnlRevenue.TabIndex = 1;
            // 
            // lblRevenue
            // 
            lblRevenue.AutoSize = true;
            lblRevenue.Location = new Point(12, 20);
            lblRevenue.Name = "lblRevenue";
            lblRevenue.Size = new Size(69, 20);
            lblRevenue.TabIndex = 4;
            lblRevenue.Text = "₱000,000";
            // 
            // lblRevenueTitle
            // 
            lblRevenueTitle.AutoSize = true;
            lblRevenueTitle.ForeColor = Color.Black;
            lblRevenueTitle.Location = new Point(5, 0);
            lblRevenueTitle.Name = "lblRevenueTitle";
            lblRevenueTitle.Size = new Size(69, 20);
            lblRevenueTitle.TabIndex = 4;
            lblRevenueTitle.Text = "Revenue ";
            // 
            // pnlUnits
            // 
            pnlUnits.BackColor = Color.Gainsboro;
            pnlUnits.Controls.Add(lblUnitsTitle);
            pnlUnits.Controls.Add(lblUnits);
            pnlUnits.Location = new Point(1040, 439);
            pnlUnits.Name = "pnlUnits";
            pnlUnits.Size = new Size(125, 66);
            pnlUnits.TabIndex = 2;
            // 
            // lblUnitsTitle
            // 
            lblUnitsTitle.AutoSize = true;
            lblUnitsTitle.ForeColor = Color.Black;
            lblUnitsTitle.Location = new Point(3, 0);
            lblUnitsTitle.Name = "lblUnitsTitle";
            lblUnitsTitle.Size = new Size(42, 20);
            lblUnitsTitle.TabIndex = 6;
            lblUnitsTitle.Text = "Units";
            // 
            // lblUnits
            // 
            lblUnits.AutoSize = true;
            lblUnits.Location = new Point(20, 20);
            lblUnits.Name = "lblUnits";
            lblUnits.Size = new Size(25, 20);
            lblUnits.TabIndex = 5;
            lblUnits.Text = "00";
            // 
            // pnlOrders
            // 
            pnlOrders.BackColor = Color.Gainsboro;
            pnlOrders.Controls.Add(lblOrders);
            pnlOrders.Controls.Add(lblOrdersTitle);
            pnlOrders.Location = new Point(1250, 365);
            pnlOrders.Name = "pnlOrders";
            pnlOrders.Size = new Size(123, 68);
            pnlOrders.TabIndex = 3;
            // 
            // lblOrders
            // 
            lblOrders.AutoSize = true;
            lblOrders.Location = new Point(13, 20);
            lblOrders.Name = "lblOrders";
            lblOrders.Size = new Size(25, 20);
            lblOrders.TabIndex = 6;
            lblOrders.Text = "00";
            // 
            // lblOrdersTitle
            // 
            lblOrdersTitle.AutoSize = true;
            lblOrdersTitle.ForeColor = Color.Black;
            lblOrdersTitle.Location = new Point(3, 0);
            lblOrdersTitle.Name = "lblOrdersTitle";
            lblOrdersTitle.Size = new Size(53, 20);
            lblOrdersTitle.TabIndex = 5;
            lblOrdersTitle.Text = "Orders";
            // 
            // pnlLowStock
            // 
            pnlLowStock.BackColor = Color.Gainsboro;
            pnlLowStock.Controls.Add(lblLowStock);
            pnlLowStock.Controls.Add(lblLowStockTitle);
            pnlLowStock.Location = new Point(1250, 439);
            pnlLowStock.Name = "pnlLowStock";
            pnlLowStock.Size = new Size(123, 66);
            pnlLowStock.TabIndex = 3;
            // 
            // lblLowStock
            // 
            lblLowStock.AutoSize = true;
            lblLowStock.Location = new Point(22, 20);
            lblLowStock.Name = "lblLowStock";
            lblLowStock.Size = new Size(57, 20);
            lblLowStock.TabIndex = 7;
            lblLowStock.Text = "0 Items";
            // 
            // lblLowStockTitle
            // 
            lblLowStockTitle.AutoSize = true;
            lblLowStockTitle.ForeColor = Color.Black;
            lblLowStockTitle.Location = new Point(3, 0);
            lblLowStockTitle.Name = "lblLowStockTitle";
            lblLowStockTitle.Size = new Size(76, 20);
            lblLowStockTitle.TabIndex = 7;
            lblLowStockTitle.Text = "Low Stock";
            // 
            // panel2
            // 
            panel2.BackColor = Color.LightGray;
            panel2.Controls.Add(chartReport);
            panel2.Location = new Point(39, 72);
            panel2.Name = "panel2";
            panel2.Size = new Size(637, 257);
            panel2.TabIndex = 4;
            // 
            // chartReport
            // 
            chartReport.BackColor = Color.FromArgb(18, 18, 32);
            chartArea1.AxisX.LabelStyle.ForeColor = Color.White;
            chartArea1.AxisX.MajorGrid.LineColor = Color.FromArgb(60, 60, 80);
            chartArea1.AxisY.LabelStyle.ForeColor = Color.White;
            chartArea1.AxisY.MajorGrid.LineColor = Color.FromArgb(60, 60, 80);
            chartArea1.Name = "ChartArea1";
            chartReport.ChartAreas.Add(chartArea1);
            legend1.Name = "Legend1";
            chartReport.Legends.Add(legend1);
            chartReport.Location = new Point(3, 3);
            chartReport.Name = "chartReport";
            chartReport.Palette = System.Windows.Forms.DataVisualization.Charting.ChartColorPalette.None;
            series1.ChartArea = "ChartArea1";
            series1.ChartType = System.Windows.Forms.DataVisualization.Charting.SeriesChartType.Bar;
            series1.Color = Color.FromArgb(63, 238, 194);
            series1.CustomProperties = "PointWidth=0.6";
            series1.IsValueShownAsLabel = true;
            series1.LabelForeColor = Color.White;
            series1.Legend = "Legend1";
            series1.Name = "Series1";
            chartReport.Series.Add(series1);
            chartReport.Size = new Size(631, 248);
            chartReport.TabIndex = 5;
            chartReport.Text = "chart1";
            chartReport.Click += chartReport_Click;
            // 
            // panelTopProduct
            // 
            panelTopProduct.BackColor = Color.LightGray;
            panelTopProduct.Controls.Add(label1);
            panelTopProduct.Controls.Add(lblTopProducts);
            panelTopProduct.Location = new Point(659, 347);
            panelTopProduct.Name = "panelTopProduct";
            panelTopProduct.Size = new Size(227, 247);
            panelTopProduct.TabIndex = 5;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(3, 9);
            label1.Name = "label1";
            label1.Size = new Size(98, 20);
            label1.TabIndex = 2;
            label1.Text = "Top Products";
            // 
            // lblTopProducts
            // 
            lblTopProducts.AutoSize = true;
            lblTopProducts.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTopProducts.Location = new Point(3, 48);
            lblTopProducts.Name = "lblTopProducts";
            lblTopProducts.Size = new Size(98, 20);
            lblTopProducts.TabIndex = 1;
            lblTopProducts.Text = "Top Products";
            // 
            // panelTransactionHistory
            // 
            panelTransactionHistory.Controls.Add(dgvTransactionHistory);
            panelTransactionHistory.Controls.Add(txtTransactionSearch);
            panelTransactionHistory.Controls.Add(label10);
            panelTransactionHistory.Location = new Point(54, 347);
            panelTransactionHistory.Name = "panelTransactionHistory";
            panelTransactionHistory.Size = new Size(549, 212);
            panelTransactionHistory.TabIndex = 6;
            // 
            // dgvTransactionHistory
            // 
            dgvTransactionHistory.AllowUserToAddRows = false;
            dgvTransactionHistory.AllowUserToDeleteRows = false;
            dgvTransactionHistory.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvTransactionHistory.Location = new Point(3, 65);
            dgvTransactionHistory.Name = "dgvTransactionHistory";
            dgvTransactionHistory.ReadOnly = true;
            dgvTransactionHistory.RowHeadersWidth = 51;
            dgvTransactionHistory.Size = new Size(528, 144);
            dgvTransactionHistory.TabIndex = 2;
            // 
            // txtTransactionSearch
            // 
            txtTransactionSearch.Location = new Point(275, 6);
            txtTransactionSearch.Name = "txtTransactionSearch";
            txtTransactionSearch.Size = new Size(271, 27);
            txtTransactionSearch.TabIndex = 1;
            txtTransactionSearch.TextChanged += txtTransactionSearch_TextChanged;
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.ForeColor = Color.White;
            label10.Location = new Point(12, 9);
            label10.Name = "label10";
            label10.Size = new Size(135, 20);
            label10.TabIndex = 0;
            label10.Text = "Transaction History";
            // 
            // btnPrintReport
            // 
            btnPrintReport.Location = new Point(63, 565);
            btnPrintReport.Name = "btnPrintReport";
            btnPrintReport.Size = new Size(138, 29);
            btnPrintReport.TabIndex = 7;
            btnPrintReport.Text = "Print Report";
            btnPrintReport.UseVisualStyleBackColor = true;
            btnPrintReport.Click += btnPrintReport_Click;
            // 
            // btnExportExcel
            // 
            btnExportExcel.Location = new Point(207, 565);
            btnExportExcel.Name = "btnExportExcel";
            btnExportExcel.Size = new Size(140, 29);
            btnExportExcel.TabIndex = 8;
            btnExportExcel.Text = "Export Excel";
            btnExportExcel.UseVisualStyleBackColor = true;
            btnExportExcel.Click += btnExportExcel_Click;
            // 
            // btnSalesSummary
            // 
            btnSalesSummary.Location = new Point(353, 565);
            btnSalesSummary.Name = "btnSalesSummary";
            btnSalesSummary.Size = new Size(150, 29);
            btnSalesSummary.TabIndex = 9;
            btnSalesSummary.Text = "Sales Summary";
            btnSalesSummary.UseVisualStyleBackColor = true;
            btnSalesSummary.Click += btnSalesSummary_Click;
            // 
            // panel4
            // 
            panel4.BackColor = Color.FromArgb(224, 224, 224);
            panel4.Controls.Add(chartPie);
            panel4.Location = new Point(718, 72);
            panel4.Name = "panel4";
            panel4.Size = new Size(602, 257);
            panel4.TabIndex = 10;
            // 
            // chartPie
            // 
            chartPie.BackColor = Color.FromArgb(18, 18, 32);
            chartArea2.Name = "ChartArea1";
            chartPie.ChartAreas.Add(chartArea2);
            legend2.Name = "Legend1";
            chartPie.Legends.Add(legend2);
            chartPie.Location = new Point(3, 3);
            chartPie.Name = "chartPie";
            series2.ChartArea = "ChartArea1";
            series2.Legend = "Legend1";
            series2.Name = "Series1";
            chartPie.Series.Add(series2);
            chartPie.Size = new Size(596, 251);
            chartPie.TabIndex = 0;
            chartPie.Text = "chart1";
            // 
            // ReportsForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(34, 33, 74);
            ClientSize = new Size(1404, 775);
            Controls.Add(panel4);
            Controls.Add(btnSalesSummary);
            Controls.Add(btnExportExcel);
            Controls.Add(btnPrintReport);
            Controls.Add(panelTransactionHistory);
            Controls.Add(panelTopProduct);
            Controls.Add(panel2);
            Controls.Add(pnlLowStock);
            Controls.Add(pnlOrders);
            Controls.Add(pnlUnits);
            Controls.Add(pnlRevenue);
            Controls.Add(panel1);
            FormBorderStyle = FormBorderStyle.None;
            Name = "ReportsForm";
            Text = "ReportsForm";
            Load += ReportsForm_Load;
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            pnlRevenue.ResumeLayout(false);
            pnlRevenue.PerformLayout();
            pnlUnits.ResumeLayout(false);
            pnlUnits.PerformLayout();
            pnlOrders.ResumeLayout(false);
            pnlOrders.PerformLayout();
            pnlLowStock.ResumeLayout(false);
            pnlLowStock.PerformLayout();
            panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)chartReport).EndInit();
            panelTopProduct.ResumeLayout(false);
            panelTopProduct.PerformLayout();
            panelTransactionHistory.ResumeLayout(false);
            panelTransactionHistory.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvTransactionHistory).EndInit();
            panel4.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)chartPie).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private Label lblFrom;
        private Button btnExportPDF;
        private Button btnGenerate;
        private ComboBox cmbFilter;
        private Label label2;
        private DateTimePicker dtpTo;
        private Label lblTo;
        private DateTimePicker dtpFrom;
        private Panel pnlRevenue;
        private Panel pnlUnits;
        private Panel pnlOrders;
        private Panel pnlLowStock;
        private Label lblRevenueTitle;
        private Label lblUnitsTitle;
        private Label lblOrdersTitle;
        private Label lblLowStockTitle;
        private Label lblRevenue;
        private Label lblUnits;
        private Label lblOrders;
        private Label lblLowStock;
        private Panel panel2;
        private Panel panelTopProduct;
        private Label pnlSalesTrend;
        private Label lblTopProducts;
        private Panel panelTransactionHistory;
        private DataGridView dgvTransactionHistory;
        private TextBox txtTransactionSearch;
        private Label label10;
        private Button btnPrintReport;
        private Button btnExportExcel;
        private Button btnSalesSummary;
        private System.Windows.Forms.DataVisualization.Charting.Chart chartReport;
        private Label label1;
        private Panel panel4;
        private System.Windows.Forms.DataVisualization.Charting.Chart chartPie;
    }
}