using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;
using Microsoft.Data.SqlClient;
using System.IO;
using System.Drawing.Printing;

namespace RevShopDB_1
{
    public partial class ReportsForm : Form
    {
        string connStr = "Data Source=LAPTOP-0FJQBHUB\\SQLEXPRESS;Initial Catalog=RevShopDB;Integrated Security=True;TrustServerCertificate=True;";

        public ReportsForm()
        {
            InitializeComponent();
        }

        private void chartReport_Click(object sender, EventArgs e) { }

        private void ReportsForm_Load(object sender, EventArgs e)
        {
            dtpFrom.Value = DateTime.Today;
            dtpTo.Value = DateTime.Today;
            StyleReportCards();
            RepositionControls();
            GenerateReport();
            this.Resize += (s, ev) => RepositionControls();
        }

        private void StyleButton(Button btn, string text, Color color)
        {
            btn.Text = text;
            btn.BackColor = color;
            btn.ForeColor = Color.White;
            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 0;
            btn.Font = new Font("Segoe UI", 9f, FontStyle.Bold);
            btn.Cursor = Cursors.Hand;
        }

        private void StyleReportCards()
        {
            void StyleCard(Panel pnl, Label titleLbl, Label valueLbl,
                           string titleText, Color accentColor, string icon)
            {
                pnl.BackColor = Color.FromArgb(20, 20, 40);
                pnl.Size = new Size(210, 90);
                pnl.Controls.Clear();


                pnl.Paint += (s, e) =>
                {
                    using (var brush = new SolidBrush(accentColor))
                        e.Graphics.FillRectangle(brush, 0, 0, 5, pnl.Height);
                    using (var pen = new Pen(Color.FromArgb(60, accentColor.R, accentColor.G, accentColor.B), 2))
                        e.Graphics.DrawLine(pen, 5, pnl.Height - 1, pnl.Width, pnl.Height - 1);


                    e.Graphics.TextRenderingHint = System.Drawing.Text.TextRenderingHint.AntiAlias;
                    using (var font = new Font("Segoe UI Emoji", 20f, GraphicsUnit.Point))
                    using (var brush2 = new SolidBrush(accentColor))
                    {
                        var sf = new StringFormat
                        {
                            Alignment = StringAlignment.Center,
                            LineAlignment = StringAlignment.Center
                        };
                        e.Graphics.DrawString(icon, font, brush2,
                            new RectangleF(8, pnl.Height / 2 - 20, 36, 36), sf);
                    }
                };


                titleLbl.Text = titleText;
                titleLbl.Font = new Font("Segoe UI", 7.5f, FontStyle.Bold);
                titleLbl.ForeColor = Color.FromArgb(150, 150, 170);
                titleLbl.Location = new Point(15, 8);
                titleLbl.Size = new Size(pnl.Width - 20, 20);
                titleLbl.BackColor = Color.Transparent;
                titleLbl.AutoSize = false;


                valueLbl.Font = new Font("Segoe UI", 14f, FontStyle.Bold);
                valueLbl.ForeColor = accentColor;
                valueLbl.Location = new Point(58, 30);
                valueLbl.Size = new Size(148, 48);
                valueLbl.BackColor = Color.Transparent;
                valueLbl.AutoSize = false;
                valueLbl.TextAlign = ContentAlignment.MiddleLeft;

                pnl.Controls.Add(titleLbl);
                pnl.Controls.Add(valueLbl);
            }


            int cardY = 330;
            int cardX = 790;
            int cardW = 210;
            int cardH = 90;
            int gap = 8;


            StyleCard(pnlRevenue, lblRevenueTitle, lblRevenue, "REVENUE", Color.FromArgb(255, 200, 0), "💰");
            StyleCard(pnlOrders, lblOrdersTitle, lblOrders, "ORDERS", Color.FromArgb(0, 200, 150), "🛒");
            StyleCard(pnlUnits, lblUnitsTitle, lblUnits, "UNITS SOLD", Color.FromArgb(0, 150, 255), "📦");
            StyleCard(pnlLowStock, lblLowStockTitle, lblLowStock, "LOW STOCK", Color.FromArgb(220, 60, 80), "⚠️");


            panelTopProduct.BackColor = Color.FromArgb(20, 20, 40);
            panelTopProduct.Size = new Size(227, 247);
            panelTopProduct.Paint += (s, e) =>
            {
                using (var brush = new SolidBrush(Color.FromArgb(153, 102, 255)))
                    e.Graphics.FillRectangle(brush, 0, 0, 5, panelTopProduct.Height);
                using (var pen = new Pen(Color.FromArgb(60, 153, 102, 255), 2))
                    e.Graphics.DrawLine(pen, 5, panelTopProduct.Height - 1, panelTopProduct.Width, panelTopProduct.Height - 1);
                using (var pen = new Pen(Color.FromArgb(50, 153, 102, 255), 1))
                    e.Graphics.DrawLine(pen, 10, 38, panelTopProduct.Width - 10, 38);


                e.Graphics.TextRenderingHint = System.Drawing.Text.TextRenderingHint.AntiAlias;
                using (var font = new Font("Segoe UI Emoji", 13f, GraphicsUnit.Point))
                using (var brush2 = new SolidBrush(Color.FromArgb(153, 102, 255)))
                {
                    e.Graphics.DrawString("🏆", font, brush2, new PointF(8, 10));
                }
            };

            label1.Text = "   TOP PRODUCTS";
            label1.Font = new Font("Segoe UI", 9f, FontStyle.Bold);
            label1.ForeColor = Color.FromArgb(153, 102, 255);
            label1.Location = new Point(35, 12);
            label1.Size = new Size(207, 22);
            label1.BackColor = Color.Transparent;
            label1.AutoSize = true;

            lblTopProducts.Font = new Font("Segoe UI", 9.5f);
            lblTopProducts.ForeColor = Color.White;
            lblTopProducts.Location = new Point(10, 48);
            lblTopProducts.Size = new Size(207, 180);
            lblTopProducts.BackColor = Color.Transparent;
            lblTopProducts.AutoSize = false;


            panelTransactionHistory.BackColor = Color.FromArgb(20, 20, 40);
            panelTransactionHistory.Paint += (s, e) =>
            {
                e.Graphics.TextRenderingHint = System.Drawing.Text.TextRenderingHint.AntiAlias;
                using (var font = new Font("Segoe UI Emoji", 11f, GraphicsUnit.Point))
                using (var brush = new SolidBrush(Color.FromArgb(0, 191, 255)))
                {
                    e.Graphics.DrawString("📋", font, brush, new PointF(8, 7));
                }
            };

            label10.Text = "      TRANSACTION HISTORY";
            label10.Font = new Font("Segoe UI", 9f, FontStyle.Bold);
            label10.ForeColor = Color.FromArgb(0, 191, 255);
            label10.Location = new Point(35, 10);
            label10.AutoSize = true;
            label10.BackColor = Color.Transparent;

            txtTransactionSearch.BackColor = Color.FromArgb(30, 30, 55);
            txtTransactionSearch.ForeColor = Color.White;
            txtTransactionSearch.Font = new Font("Segoe UI", 9f);
            txtTransactionSearch.BorderStyle = BorderStyle.FixedSingle;

            dgvTransactionHistory.BackgroundColor = Color.FromArgb(18, 18, 32);
            dgvTransactionHistory.GridColor = Color.FromArgb(50, 50, 70);
            dgvTransactionHistory.DefaultCellStyle.BackColor = Color.FromArgb(25, 25, 45);
            dgvTransactionHistory.DefaultCellStyle.ForeColor = Color.White;
            dgvTransactionHistory.DefaultCellStyle.SelectionBackColor = Color.FromArgb(0, 120, 180);
            dgvTransactionHistory.DefaultCellStyle.SelectionForeColor = Color.White;
            dgvTransactionHistory.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(30, 30, 60);
            dgvTransactionHistory.ColumnHeadersDefaultCellStyle.ForeColor = Color.FromArgb(0, 191, 255);
            dgvTransactionHistory.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 8.5f, FontStyle.Bold);
            dgvTransactionHistory.EnableHeadersVisualStyles = false;
            dgvTransactionHistory.RowHeadersVisible = false;
            dgvTransactionHistory.BorderStyle = BorderStyle.None;

            
            StyleButton(btnPrintReport, "🖨 Print Report", Color.FromArgb(0, 150, 200));
            StyleButton(btnExportExcel, "📊 Export Excel", Color.FromArgb(0, 160, 100));
            StyleButton(btnSalesSummary, "📋 Sales Summary", Color.FromArgb(120, 80, 200));
            StyleButton(btnGenerate, "▶ Generate", Color.FromArgb(0, 180, 120));
            StyleButton(btnExportPDF, "📄 Export PDF", Color.FromArgb(200, 80, 80));
        }

        private void btnGenerate_Click(object sender, EventArgs e)
        {
            GenerateReport();
        }

        private void GenerateReport()
        {
            using (SqlConnection conn = new SqlConnection(connStr))
            {
                try
                {
                    conn.Open();
                    DateTime from = dtpFrom.Value.Date;
                    DateTime to = dtpTo.Value.Date.AddDays(1);

                    switch (cmbFilter.SelectedItem?.ToString())
                    {
                        case "Daily":
                            from = DateTime.Today;
                            to = DateTime.Today.AddDays(1);
                            dtpFrom.Value = DateTime.Today;
                            dtpTo.Value = DateTime.Today;
                            break;
                        case "Weekly":
                            from = DateTime.Today.AddDays(-7);
                            to = DateTime.Today.AddDays(1);
                            dtpFrom.Value = from;
                            dtpTo.Value = DateTime.Today;
                            break;
                        case "Monthly":
                            from = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1);
                            to = from.AddMonths(1);
                            dtpFrom.Value = from;
                            dtpTo.Value = DateTime.Today;
                            break;
                        case "Yearly":
                            from = new DateTime(DateTime.Today.Year, 1, 1);
                            to = from.AddYears(1);
                            dtpFrom.Value = from;
                            dtpTo.Value = DateTime.Today;
                            break;
                        default:
                            from = dtpFrom.Value.Date;
                            to = dtpTo.Value.Date.AddDays(1);
                            break;
                    }

                    
                    string revSql = @"SELECT ISNULL(SUM(TotalAmount),0), COUNT(*) 
                                      FROM Transactions 
                                      WHERE TransactionTime >= @from AND TransactionTime < @to";
                    SqlCommand cmdRev = new SqlCommand(revSql, conn);
                    cmdRev.Parameters.AddWithValue("@from", from);
                    cmdRev.Parameters.AddWithValue("@to", to);
                    using (SqlDataReader r = cmdRev.ExecuteReader())
                    {
                        if (r.Read())
                        {
                            lblRevenue.Text = "₱" + Convert.ToDecimal(r[0]).ToString("N0");
                            lblOrders.Text = r[1].ToString();
                        }
                    }

                    
                    string unitsSql = @"SELECT ISNULL(SUM(od.Quantity), 0)
                                        FROM OrderDetails od
                                        JOIN Transactions t ON od.OrderID = t.TransactionID
                                        WHERE t.TransactionTime >= @from AND t.TransactionTime < @to";
                    SqlCommand cmdUnits = new SqlCommand(unitsSql, conn);
                    cmdUnits.Parameters.AddWithValue("@from", from);
                    cmdUnits.Parameters.AddWithValue("@to", to);
                    lblUnits.Text = cmdUnits.ExecuteScalar().ToString();

                    
                    string stockSql = "SELECT COUNT(*) FROM Products WHERE StockQuantity < 5";
                    SqlCommand cmdStock = new SqlCommand(stockSql, conn);
                    lblLowStock.Text = cmdStock.ExecuteScalar().ToString() + " Items";

                    
                    string chartSql = @"SELECT 
                                            CAST(TransactionTime AS DATE) as SaleDate,
                                            SUM(TotalAmount) as DailyRevenue
                                        FROM Transactions
                                        WHERE TransactionTime >= @from AND TransactionTime < @to
                                        GROUP BY CAST(TransactionTime AS DATE)
                                        ORDER BY SaleDate ASC";
                    SqlCommand cmdChart = new SqlCommand(chartSql, conn);
                    cmdChart.Parameters.AddWithValue("@from", from);
                    cmdChart.Parameters.AddWithValue("@to", to);

                    chartReport.Series.Clear();
                    chartReport.ChartAreas.Clear();
                    chartReport.Titles.Clear();
                    chartReport.Legends.Clear();
                    chartReport.BackColor = Color.FromArgb(18, 18, 32);
                    chartReport.BorderlineColor = Color.Transparent;
                    chartReport.Palette = ChartColorPalette.None;

                    Title barTitle = new Title("Revenue by Date");
                    barTitle.ForeColor = Color.White;
                    barTitle.Font = new Font("Segoe UI", 10f, FontStyle.Bold);
                    barTitle.BackColor = Color.Transparent;
                    chartReport.Titles.Add(barTitle);

                    ChartArea area = new ChartArea("Main");
                    area.BackColor = Color.FromArgb(25, 25, 45);
                    area.BorderColor = Color.Transparent;
                    area.AxisX.LabelStyle.ForeColor = Color.White;
                    area.AxisX.LabelStyle.Format = "MM/dd";
                    area.AxisX.LabelStyle.Font = new Font("Segoe UI", 8f);
                    area.AxisX.LineColor = Color.FromArgb(80, 80, 100);
                    area.AxisX.MajorGrid.LineColor = Color.FromArgb(45, 45, 65);
                    area.AxisX.MajorGrid.LineDashStyle = ChartDashStyle.Dash;
                    area.AxisX.MajorTickMark.LineColor = Color.Transparent;
                    area.AxisX.IntervalType = DateTimeIntervalType.Days;
                    area.AxisX.Interval = 1;
                    area.AxisY.LabelStyle.ForeColor = Color.White;
                    area.AxisY.LabelStyle.Font = new Font("Segoe UI", 8f);
                    area.AxisY.LabelStyle.Format = "₱#,##0";
                    area.AxisY.LineColor = Color.FromArgb(80, 80, 100);
                    area.AxisY.MajorGrid.LineColor = Color.FromArgb(45, 45, 65);
                    area.AxisY.MajorGrid.LineDashStyle = ChartDashStyle.Dash;
                    area.AxisY.MajorTickMark.LineColor = Color.Transparent;
                    area.Area3DStyle.Enable3D = true;
                    area.Area3DStyle.Inclination = 15;
                    area.Area3DStyle.Rotation = 10;
                    area.Area3DStyle.PointDepth = 100;
                    area.Area3DStyle.WallWidth = 0;
                    area.InnerPlotPosition.Auto = true;
                    chartReport.ChartAreas.Add(area);

                    Series series = new Series("Revenue")
                    {
                        ChartType = SeriesChartType.Column,
                        XValueType = ChartValueType.Date,
                        Color = Color.FromArgb(63, 238, 194),
                        BorderColor = Color.FromArgb(30, 200, 160),
                        BorderWidth = 1,
                        IsValueShownAsLabel = true,
                        LabelForeColor = Color.White,
                        LabelFormat = "₱#,##0",
                        Font = new Font("Segoe UI", 7.5f, FontStyle.Bold),
                    };
                    series["PointWidth"] = "0.6";
                    series["DrawingStyle"] = "Cylinder";

                    bool hasData = false;
                    using (SqlDataReader r = cmdChart.ExecuteReader())
                    {
                        while (r.Read())
                        {
                            series.Points.AddXY(Convert.ToDateTime(r["SaleDate"]), r["DailyRevenue"]);
                            hasData = true;
                        }
                    }
                    if (!hasData) series.Points.AddXY(DateTime.Today, 0);

                    chartReport.Series.Add(series);
                    Legend legend = new Legend("Main");
                    legend.BackColor = Color.Transparent;
                    legend.ForeColor = Color.White;
                    legend.Font = new Font("Segoe UI", 8f);
                    chartReport.Legends.Add(legend);
                    chartReport.Update();

                    
                    string topSql = @"SELECT TOP 3 p.Name, SUM(od.Quantity) as TotalSold
                                      FROM OrderDetails od
                                      JOIN Products p ON od.ProductID = p.ProductID
                                      JOIN Transactions t ON od.OrderID = t.TransactionID
                                      WHERE t.TransactionTime >= @from AND t.TransactionTime < @to
                                      GROUP BY p.Name
                                      ORDER BY TotalSold DESC";
                    SqlCommand cmdTop = new SqlCommand(topSql, conn);
                    cmdTop.Parameters.AddWithValue("@from", from);
                    cmdTop.Parameters.AddWithValue("@to", to);

                    string topText = "";
                    int rank = 1;
                    using (SqlDataReader r = cmdTop.ExecuteReader())
                    {
                        while (r.Read())
                        {
                            topText += $"{rank}. {r["Name"]} - {r["TotalSold"]} sold\n";
                            rank++;
                        }
                    }
                    lblTopProducts.Text = topText == "" ? "No sales in this period." : topText;

                    
                    string histSql = @"SELECT TransactionID, CustomerName, TotalAmount, TransactionTime
                                       FROM Transactions
                                       WHERE TransactionTime >= @from AND TransactionTime < @to
                                       ORDER BY TransactionTime DESC";
                    SqlCommand cmdHist = new SqlCommand(histSql, conn);
                    cmdHist.Parameters.AddWithValue("@from", from);
                    cmdHist.Parameters.AddWithValue("@to", to);

                    System.Data.DataTable dt = new System.Data.DataTable();
                    new SqlDataAdapter(cmdHist).Fill(dt);
                    dgvTransactionHistory.DataSource = dt;

                    LoadPieChart(conn, from, to);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Report Error: " + ex.Message);
                }
            }
        }

        private void LoadPieChart(SqlConnection conn, DateTime from, DateTime to)
        {
            string pieSql = @"SELECT c.CategoryName, ISNULL(SUM(t.TotalAmount), 0) as Revenue
                      FROM Transactions t
                      JOIN OrderDetails od ON od.OrderID = t.TransactionID
                      JOIN Products p ON p.ProductID = od.ProductID
                      JOIN Categories c ON c.CategoryID = p.CategoryID
                      WHERE t.TransactionTime >= @from AND t.TransactionTime < @to
                      GROUP BY c.CategoryName
                      ORDER BY Revenue DESC";

            SqlCommand cmdPie = new SqlCommand(pieSql, conn);
            cmdPie.Parameters.AddWithValue("@from", from);
            cmdPie.Parameters.AddWithValue("@to", to);

            chartPie.Series.Clear();
            chartPie.ChartAreas.Clear();
            chartPie.Titles.Clear();
            chartPie.Legends.Clear();
            chartPie.BackColor = Color.FromArgb(18, 18, 32);
            chartPie.BorderlineColor = Color.Transparent;
            chartPie.Palette = ChartColorPalette.None;

            ChartArea area = new ChartArea("PieArea");
            area.BackColor = Color.Transparent;
            area.BorderColor = Color.Transparent;
            chartPie.ChartAreas.Add(area);

            Series pieSeries = new Series("Sales by Category")
            {
                ChartType = SeriesChartType.Pie,
                IsValueShownAsLabel = true,
                LabelForeColor = Color.White,
                Font = new Font("Segoe UI", 8f, FontStyle.Bold),
            };
            pieSeries["PieLabelStyle"] = "Outside";
            pieSeries["PieLineColor"] = "White";
            pieSeries.LabelFormat = "#,##0";
            pieSeries["Label"] = "#VALX\n#PERCENT{P0}";

            Color[] sliceColors = {
                Color.FromArgb(63, 238, 194),
                Color.FromArgb(0, 191, 255),
                Color.FromArgb(255, 165, 0),
                Color.FromArgb(255, 99, 132),
                Color.FromArgb(153, 102, 255),
                Color.FromArgb(255, 206, 86),
            };

            bool hasData = false;
            int colorIndex = 0;
            using (SqlDataReader r = cmdPie.ExecuteReader())
            {
                while (r.Read())
                {
                    string category = r["CategoryName"].ToString();
                    decimal revenue = Convert.ToDecimal(r["Revenue"]);
                    int pointIndex = pieSeries.Points.AddXY(category, revenue);
                    pieSeries.Points[pointIndex].Color = sliceColors[colorIndex % sliceColors.Length];
                    pieSeries.Points[pointIndex].LegendText = category;
                    colorIndex++;
                    hasData = true;
                }
            }

            if (!hasData)
            {
                pieSeries.Points.AddXY("No Data", 1);
                pieSeries.Points[0].Color = Color.FromArgb(60, 60, 80);
            }

            chartPie.Series.Add(pieSeries);

            Legend legend = new Legend("PieLegend");
            legend.BackColor = Color.Transparent;
            legend.ForeColor = Color.White;
            legend.Font = new Font("Segoe UI", 8f);
            legend.Docking = Docking.Bottom;
            chartPie.Legends.Add(legend);

            Title title = new Title("Revenue by Category");
            title.ForeColor = Color.White;
            title.Font = new Font("Segoe UI", 10f, FontStyle.Bold);
            title.BackColor = Color.Transparent;
            chartPie.Titles.Add(title);
            chartPie.Update();
        }

        private void cmbFilter_SelectedIndexChanged(object sender, EventArgs e)
        {
            GenerateReport();
        }

        private void btnPrintReport_Click(object sender, EventArgs e)
        {
            PrintDocument pd = new PrintDocument();
            pd.PrintPage += (s, ev) =>
            {
                Graphics g = ev.Graphics;
                Font titleFont = new Font("Segoe UI", 14f, FontStyle.Bold);
                Font headerFont = new Font("Segoe UI", 9f, FontStyle.Bold);
                Font bodyFont = new Font("Segoe UI", 9f);
                int y = 40, margin = 60;

                g.DrawString("RevShop Sales Report", titleFont, Brushes.Black, margin, y); y += 30;
                g.DrawString($"Period: {dtpFrom.Value:MM/dd/yyyy} - {dtpTo.Value:MM/dd/yyyy}", bodyFont, Brushes.Black, margin, y); y += 20;
                g.DrawString($"Generated: {DateTime.Now:MM/dd/yyyy hh:mm tt}", bodyFont, Brushes.Gray, margin, y); y += 30;

                g.DrawString("── Summary ──────────────────────────────────", headerFont, Brushes.Black, margin, y); y += 20;
                g.DrawString($"Total Revenue : {lblRevenue.Text}", bodyFont, Brushes.Black, margin, y); y += 18;
                g.DrawString($"Total Orders  : {lblOrders.Text}", bodyFont, Brushes.Black, margin, y); y += 18;
                g.DrawString($"Units Sold    : {lblUnits.Text}", bodyFont, Brushes.Black, margin, y); y += 18;
                g.DrawString($"Low Stock     : {lblLowStock.Text}", bodyFont, Brushes.Black, margin, y); y += 30;

                g.DrawString("── Top Products ─────────────────────────────", headerFont, Brushes.Black, margin, y); y += 20;
                g.DrawString(lblTopProducts.Text, bodyFont, Brushes.Black, margin, y); y += 60;

                g.DrawString("── Transaction History ──────────────────────", headerFont, Brushes.Black, margin, y); y += 20;

                int[] colWidths = { 80, 150, 100, 150 };
                string[] headers = { "Trans. ID", "Customer", "Amount", "Date" };
                int x = margin;
                foreach (var (h, w) in headers.Zip(colWidths, (h, w) => (h, w)))
                {
                    g.DrawString(h, headerFont, Brushes.Black, x, y);
                    x += w;
                }
                y += 18;

                foreach (DataGridViewRow row in dgvTransactionHistory.Rows)
                {
                    if (y > ev.PageBounds.Height - 60) break;
                    x = margin;
                    string[] cols = {
                        row.Cells["TransactionID"].Value?.ToString() ?? "",
                        row.Cells["CustomerName"].Value?.ToString() ?? "",
                        "₱" + Convert.ToDecimal(row.Cells["TotalAmount"].Value).ToString("N2"),
                        Convert.ToDateTime(row.Cells["TransactionTime"].Value).ToString("MM/dd/yyyy hh:mm tt")
                    };
                    foreach (var (val, w) in cols.Zip(colWidths, (v, w) => (v, w)))
                    {
                        g.DrawString(val, bodyFont, Brushes.Black, x, y);
                        x += w;
                    }
                    y += 18;
                }
            };

            PrintPreviewDialog preview = new PrintPreviewDialog();
            preview.Document = pd;
            preview.ShowDialog();
        }

        private void btnExportExcel_Click(object sender, EventArgs e)
        {
            SaveFileDialog sfd = new SaveFileDialog();
            sfd.Filter = "CSV File (*.csv)|*.csv";
            sfd.FileName = $"RevShop_Report_{DateTime.Today:yyyyMMdd}.csv";

            if (sfd.ShowDialog() == DialogResult.OK)
            {
                StringBuilder sb = new StringBuilder();
                sb.AppendLine("RevShop Sales Report");
                sb.AppendLine($"Period:,{dtpFrom.Value:MM/dd/yyyy},{dtpTo.Value:MM/dd/yyyy}");
                sb.AppendLine($"Generated:,{DateTime.Now:MM/dd/yyyy hh:mm tt}");
                sb.AppendLine();
                sb.AppendLine("Summary");
                sb.AppendLine($"Total Revenue,{lblRevenue.Text}");
                sb.AppendLine($"Total Orders,{lblOrders.Text}");
                sb.AppendLine($"Units Sold,{lblUnits.Text}");
                sb.AppendLine($"Low Stock,{lblLowStock.Text}");
                sb.AppendLine();
                sb.AppendLine("Top Products");
                sb.AppendLine(lblTopProducts.Text.Replace("\n", ","));
                sb.AppendLine();
                sb.AppendLine("Transaction History");
                sb.AppendLine("TransactionID,CustomerName,TotalAmount,TransactionTime");

                foreach (DataGridViewRow row in dgvTransactionHistory.Rows)
                {
                    sb.AppendLine($"{row.Cells["TransactionID"].Value}," +
                                  $"{row.Cells["CustomerName"].Value}," +
                                  $"{row.Cells["TotalAmount"].Value}," +
                                  $"{row.Cells["TransactionTime"].Value}");
                }

                File.WriteAllText(sfd.FileName, sb.ToString(), Encoding.UTF8);
                MessageBox.Show("Exported successfully!\n" + sfd.FileName, "Export Excel",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void btnSalesSummary_Click(object sender, EventArgs e)
        {
            StringBuilder sb = new StringBuilder();
            sb.AppendLine("╔══════════════════════════════════════╗");
            sb.AppendLine("║        REVSHOP SALES SUMMARY               ║");
            sb.AppendLine("╠══════════════════════════════════════╣");
            sb.AppendLine($"  Period   : {dtpFrom.Value:MM/dd/yyyy} - {dtpTo.Value:MM/dd/yyyy}");
            sb.AppendLine($"  Filter   : {(cmbFilter.SelectedItem?.ToString() ?? "Custom")}");
            sb.AppendLine("──────────────────────────────────────");
            sb.AppendLine($"  Revenue  : {lblRevenue.Text}");
            sb.AppendLine($"  Orders   : {lblOrders.Text}");
            sb.AppendLine($"  Units    : {lblUnits.Text}");
            sb.AppendLine($"  Low Stock: {lblLowStock.Text}");
            sb.AppendLine("──────────────────────────────────────");
            sb.AppendLine("  TOP PRODUCTS:");
            sb.AppendLine(lblTopProducts.Text);
            sb.AppendLine("╚══════════════════════════════════════╝");
            MessageBox.Show(sb.ToString(), "Sales Summary", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnExportPDF_Click(object sender, EventArgs e)
        {
            SaveFileDialog sfd = new SaveFileDialog();
            sfd.Filter = "PDF File (*.pdf)|*.pdf";
            sfd.FileName = $"RevShop_Report_{DateTime.Today:yyyyMMdd}.pdf";

            if (sfd.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    StringBuilder pdf = new StringBuilder();
                    pdf.AppendLine("REVSHOP SALES REPORT");
                    pdf.AppendLine(new string('=', 50));
                    pdf.AppendLine($"Period   : {dtpFrom.Value:MM/dd/yyyy} - {dtpTo.Value:MM/dd/yyyy}");
                    pdf.AppendLine($"Generated: {DateTime.Now:MM/dd/yyyy hh:mm tt}");
                    pdf.AppendLine(new string('-', 50));
                    pdf.AppendLine("SUMMARY");
                    pdf.AppendLine($"  Total Revenue : {lblRevenue.Text}");
                    pdf.AppendLine($"  Total Orders  : {lblOrders.Text}");
                    pdf.AppendLine($"  Units Sold    : {lblUnits.Text}");
                    pdf.AppendLine($"  Low Stock     : {lblLowStock.Text}");
                    pdf.AppendLine(new string('-', 50));
                    pdf.AppendLine("TOP PRODUCTS");
                    pdf.AppendLine(lblTopProducts.Text);
                    pdf.AppendLine(new string('-', 50));
                    pdf.AppendLine("TRANSACTION HISTORY");
                    pdf.AppendLine($"{"ID",-8} {"Customer",-20} {"Amount",-15} {"Date"}");
                    pdf.AppendLine(new string('-', 60));

                    foreach (DataGridViewRow row in dgvTransactionHistory.Rows)
                    {
                        pdf.AppendLine($"{row.Cells["TransactionID"].Value,-8} " +
                                       $"{row.Cells["CustomerName"].Value?.ToString(),-20} " +
                                       $"{"₱" + Convert.ToDecimal(row.Cells["TotalAmount"].Value).ToString("N2"),-15} " +
                                       $"{Convert.ToDateTime(row.Cells["TransactionTime"].Value):MM/dd/yyyy hh:mm tt}");
                    }

                    string savePath = sfd.FileName.Replace(".pdf", ".txt");
                    File.WriteAllText(savePath, pdf.ToString(), Encoding.UTF8);
                    MessageBox.Show("Saved as .txt (add iTextSharp NuGet for true PDF):\n" + savePath,
                        "Export PDF", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Export Error: " + ex.Message);
                }
            }
        }

        private void txtTransactionSearch_TextChanged(object sender, EventArgs e)
        {
            if (dgvTransactionHistory.DataSource == null) return;
            string search = txtTransactionSearch.Text.Trim();
            if (string.IsNullOrEmpty(search))
                (dgvTransactionHistory.DataSource as DataTable).DefaultView.RowFilter = "";
            else
                (dgvTransactionHistory.DataSource as DataTable).DefaultView.RowFilter =
                    $"CONVERT(TransactionID, System.String) LIKE '%{search}%' " +
                    $"OR CustomerName LIKE '%{search}%' " +
                    $"OR CONVERT(TotalAmount, System.String) LIKE '%{search}%'";
        }


        private void RepositionControls()
        {
            int w = this.ClientSize.Width;
            int h = this.ClientSize.Height;


            int chartTop = 55;
            int chartH = 257;
            int chartGap = 8;
            int leftMargin = 20;


            int chartW1 = (int)(w * 0.44);
            panel2.Location = new Point(leftMargin, chartTop);
            panel2.Size = new Size(chartW1, chartH);
            chartReport.Size = new Size(chartW1 - 6, chartH - 6);


            int chartW2 = w - chartW1 - leftMargin * 2 - chartGap;
            panel4.Location = new Point(leftMargin + chartW1 + chartGap, chartTop);
            panel4.Size = new Size(chartW2, chartH);
            chartPie.Size = new Size(chartW2 - 6, chartH - 6);


            int bottomTop = chartTop + chartH + 8;
            int bottomH = h - bottomTop - 50; 



            int txW = (int)(w * 0.42);
            panelTransactionHistory.Location = new Point(leftMargin, bottomTop);
            panelTransactionHistory.Size = new Size(txW, bottomH);
            dgvTransactionHistory.Size = new Size(txW - 15, bottomH - 75);
            txtTransactionSearch.Size = new Size(txW - 290, 27);


            int tpW = (int)(w * 0.17);
            panelTopProduct.Location = new Point(leftMargin + txW + chartGap, bottomTop);
            panelTopProduct.Size = new Size(tpW, bottomH);
            lblTopProducts.Size = new Size(tpW - 10, bottomH - 55);


            int kpiX = leftMargin + txW + tpW + chartGap * 2;
            int kpiW = (w - kpiX - leftMargin);
            int cardW = (kpiW - chartGap) / 2;
            int cardH = (bottomH - chartGap) / 2;

            pnlRevenue.Location = new Point(kpiX, bottomTop);
            pnlRevenue.Size = new Size(cardW, cardH);

            pnlOrders.Location = new Point(kpiX + cardW + chartGap, bottomTop);
            pnlOrders.Size = new Size(cardW, cardH);

            pnlUnits.Location = new Point(kpiX, bottomTop + cardH + chartGap);
            pnlUnits.Size = new Size(cardW, cardH);

            pnlLowStock.Location = new Point(kpiX + cardW + chartGap, bottomTop + cardH + chartGap);
            pnlLowStock.Size = new Size(cardW, cardH);


            int btnTop = bottomTop + bottomH + 8;
            btnPrintReport.Location = new Point(leftMargin, btnTop);
            btnExportExcel.Location = new Point(leftMargin + 148, btnTop);
            btnSalesSummary.Location = new Point(leftMargin + 298, btnTop);


            RefreshCardLabels();

            this.Invalidate(true);
        }

        private void RefreshCardLabels()
        {
            void UpdateCard(Panel pnl, Label titleLbl, Label valueLbl)
            {

                titleLbl.Location = new Point(15, 10);
                titleLbl.Size = new Size(pnl.Width - 20, 18);


                int midY = (pnl.Height / 2) - 18;
                valueLbl.Location = new Point(52, midY);
                valueLbl.Size = new Size(pnl.Width - 60, 36);
                valueLbl.TextAlign = ContentAlignment.MiddleLeft;
                valueLbl.Font = new Font("Segoe UI", 16f, FontStyle.Bold);
            }
            UpdateCard(pnlRevenue, lblRevenueTitle, lblRevenue);
            UpdateCard(pnlOrders, lblOrdersTitle, lblOrders);
            UpdateCard(pnlUnits, lblUnitsTitle, lblUnits);
            UpdateCard(pnlLowStock, lblLowStockTitle, lblLowStock);
        }
    }
}