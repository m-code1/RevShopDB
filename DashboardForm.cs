using Microsoft.Data.SqlClient;
using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;

namespace RevShopDB_1
{
    public partial class DashboardForm : Form
    {
        string connStr = "Data Source=LAPTOP-0FJQBHUB\\SQLEXPRESS;Initial Catalog=RevShopDB;Integrated Security=True;TrustServerCertificate=True;";


        private int _currentDays = 30;
        private Label lblLastUpdated;
        private Label lblTrend;
        private Label lblSummary30;
        private Label lblSummaryAvg;
        private Label lblSummaryPeak;
        private Panel pnlSummaryBar;
        private Panel pnlStockList;
        private ListView lvStockItems;
        private Button btn7D, btn30D, btn90D;
        private bool _stockListVisible = false;

        public DashboardForm()
        {
            InitializeComponent();
        }


        private void DashboardForm_Load(object sender, EventArgs e)
        {
            this.BackColor = Color.FromArgb(18, 18, 35);


            const int topReserve = 84;
            chart1.Top += topReserve;
            chart1.Height -= topReserve;

            StyleCards();
            BuildSummaryBar();
            BuildDateRangeButtons();
            BuildStockListPanel();
            BuildLastUpdatedLabel();
            SetupChartAnchoring();
            LoadSalesTrend();

            System.Windows.Forms.Timer refreshTimer = new System.Windows.Forms.Timer();
            refreshTimer.Interval = 30000;
            refreshTimer.Tick += (s, ev) => LoadSalesTrend();
            refreshTimer.Start();
        }


        private void SetupChartAnchoring()
        {
            chart1.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            pnlTotalRevenue.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            pnlOrderCount.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            pnlStockAlert.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        }


        private void StyleCards()
        {
            StyleRevenueCard();
            StyleOrderCard();
            StyleStockCard();
        }

        private void StyleRevenueCard()
        {
            pnlTotalRevenue.Size = new Size(330, 130);
            pnlTotalRevenue.BackColor = Color.FromArgb(20, 20, 40);
            pnlTotalRevenue.Paint += (s, e) =>
            {
                using (var brush = new SolidBrush(Color.FromArgb(255, 170, 0)))
                    e.Graphics.FillRectangle(brush, 0, 0, 5, pnlTotalRevenue.Height);
                using (var pen = new Pen(Color.FromArgb(80, 255, 170, 0), 2))
                    e.Graphics.DrawLine(pen, 5, pnlTotalRevenue.Height - 1, pnlTotalRevenue.Width, pnlTotalRevenue.Height - 1);
            };

            pnlTotalRevenue.Controls.Clear();

            pnlTotalRevenue.Controls.Add(MakeIconLabel("💰", Color.FromArgb(255, 170, 0), new Point(12, 12)));
            pnlTotalRevenue.Controls.Add(MakeTitleLabel("TODAY'S REVENUE", new Point(65, 14)));

            lblDailyRevenue.Font = new Font("Segoe UI", 22f, FontStyle.Bold);
            lblDailyRevenue.ForeColor = Color.FromArgb(255, 200, 0);
            lblDailyRevenue.Location = new Point(65, 36);
            lblDailyRevenue.Size = new Size(255, 44);
            lblDailyRevenue.AutoSize = false;
            lblDailyRevenue.TextAlign = ContentAlignment.MiddleLeft;
            lblDailyRevenue.BackColor = Color.Transparent;
            pnlTotalRevenue.Controls.Add(lblDailyRevenue);



            lblTrend = new Label
            {
                Text = "",
                Font = new Font("Segoe UI", 8f, FontStyle.Bold),
                Location = new Point(65, 88),
                Size = new Size(200, 22),
                BackColor = Color.Transparent,
                ForeColor = Color.Gray
            };
            pnlTotalRevenue.Controls.Add(lblTrend);
        }

        private void StyleOrderCard()
        {
            pnlOrderCount.Size = new Size(330, 130);
            pnlOrderCount.BackColor = Color.FromArgb(20, 20, 40);
            pnlOrderCount.Paint += (s, e) =>
            {
                using (var brush = new SolidBrush(Color.FromArgb(0, 200, 150)))
                    e.Graphics.FillRectangle(brush, 0, 0, 5, pnlOrderCount.Height);
                using (var pen = new Pen(Color.FromArgb(80, 0, 200, 150), 2))
                    e.Graphics.DrawLine(pen, 5, pnlOrderCount.Height - 1, pnlOrderCount.Width, pnlOrderCount.Height - 1);
            };

            pnlOrderCount.Controls.Clear();

            pnlOrderCount.Controls.Add(MakeIconLabel("🛒", Color.FromArgb(0, 200, 150), new Point(12, 12)));
            pnlOrderCount.Controls.Add(MakeTitleLabel("ORDERS TODAY", new Point(65, 14)));

            lblOrderCount.Font = new Font("Segoe UI", 22f, FontStyle.Bold);
            lblOrderCount.ForeColor = Color.FromArgb(0, 230, 180);
            lblOrderCount.Location = new Point(65, 36);
            lblOrderCount.Size = new Size(255, 55);
            lblOrderCount.AutoSize = false;
            lblOrderCount.TextAlign = ContentAlignment.MiddleLeft;
            lblOrderCount.BackColor = Color.Transparent;
            pnlOrderCount.Controls.Add(lblOrderCount);
        }

        private void StyleStockCard()
        {
            pnlStockAlert.Size = new Size(330, 130);
            pnlStockAlert.BackColor = Color.FromArgb(20, 20, 40);
            pnlStockAlert.Paint += (s, e) =>
            {
                using (var brush = new SolidBrush(Color.FromArgb(220, 50, 80)))
                    e.Graphics.FillRectangle(brush, 0, 0, 5, pnlStockAlert.Height);
                using (var pen = new Pen(Color.FromArgb(80, 220, 50, 80), 2))
                    e.Graphics.DrawLine(pen, 5, pnlStockAlert.Height - 1, pnlStockAlert.Width, pnlStockAlert.Height - 1);
            };

            pnlStockAlert.Controls.Clear();

            pnlStockAlert.Controls.Add(MakeIconLabel("⚠️", Color.FromArgb(220, 50, 80), new Point(12, 12)));
            pnlStockAlert.Controls.Add(MakeTitleLabel("LOW STOCK ALERT", new Point(65, 14)));

            lblStockAlert.Font = new Font("Segoe UI", 22f, FontStyle.Bold);
            lblStockAlert.ForeColor = Color.FromArgb(255, 80, 100);
            lblStockAlert.Location = new Point(65, 36);
            lblStockAlert.Size = new Size(255, 50);
            lblStockAlert.AutoSize = false;
            lblStockAlert.TextAlign = ContentAlignment.MiddleLeft;
            lblStockAlert.BackColor = Color.Transparent;
            lblStockAlert.Cursor = Cursors.Hand;

            Label lblHint = new Label
            {
                Text = "▼ click to expand list",
                Font = new Font("Segoe UI", 7.5f, FontStyle.Italic),
                ForeColor = Color.FromArgb(120, 120, 140),
                Location = new Point(65, 98),
                Size = new Size(255, 20),
                BackColor = Color.Transparent
            };

            pnlStockAlert.Controls.Add(lblStockAlert);
            pnlStockAlert.Controls.Add(lblHint);

            lblStockAlert.Click += ToggleStockList;
            pnlStockAlert.Click += ToggleStockList;
            lblHint.Click += ToggleStockList;
        }


        private void BuildSummaryBar()
        {
            const int cardH = 70;
            const int gap = 8;

            pnlSummaryBar = new Panel
            {
                BackColor = Color.Transparent,
                Size = new Size(chart1.Width, cardH),

                Location = new Point(chart1.Left, chart1.Top - cardH - gap),
                Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right
            };
            this.Controls.Add(pnlSummaryBar);
            pnlSummaryBar.BringToFront();

            int totalW = chart1.Width;
            int cardW = (totalW - gap * 2) / 3;

            lblSummary30 = MakeSummaryCard("30-DAY TOTAL", "—", new Point(0, 0), cardW, cardH);
            lblSummaryAvg = MakeSummaryCard("DAILY AVERAGE", "—", new Point(cardW + gap, 0), cardW, cardH);
            lblSummaryPeak = MakeSummaryCard("PEAK DAY", "—", new Point((cardW + gap) * 2, 0), cardW, cardH);

            pnlSummaryBar.Controls.Add(lblSummary30.Parent);
            pnlSummaryBar.Controls.Add(lblSummaryAvg.Parent);
            pnlSummaryBar.Controls.Add(lblSummaryPeak.Parent);
        }

        private Label MakeSummaryCard(string title, string value, Point loc, int width, int height)
        {
            Panel card = new Panel
            {
                BackColor = Color.FromArgb(25, 25, 45),
                Size = new Size(width, height),
                Location = loc
            };
            card.Paint += (s, e) =>
            {
                using (var pen = new Pen(Color.FromArgb(55, 55, 80), 1))
                    e.Graphics.DrawRectangle(pen, 0, 0, card.Width - 1, card.Height - 1);
                using (var brush = new SolidBrush(Color.FromArgb(60, 80, 160)))
                    e.Graphics.FillRectangle(brush, 0, 0, 3, card.Height);
            };

            Label lTitle = new Label
            {
                Text = title,
                Font = new Font("Segoe UI", 7.5f, FontStyle.Bold),
                ForeColor = Color.FromArgb(120, 120, 150),
                Location = new Point(10, 8),
                Size = new Size(width - 14, 16),
                BackColor = Color.Transparent
            };

            Label lValue = new Label
            {
                Text = value,
                Font = new Font("Segoe UI", 14f, FontStyle.Bold),
                ForeColor = Color.FromArgb(215, 215, 235),
                Location = new Point(10, 28),
                Size = new Size(width - 14, 34),
                BackColor = Color.Transparent,
                AutoSize = false,
                TextAlign = ContentAlignment.MiddleLeft
            };

            card.Controls.Add(lTitle);
            card.Controls.Add(lValue);
            return lValue;
        }


        private void BuildDateRangeButtons()
        {
            Point basePos = new Point(chart1.Right - 240, chart1.Top - 68);

            btn7D = MakeRangeButton("7D", new Point(basePos.X, basePos.Y + 16), 7);
            btn30D = MakeRangeButton("30D", new Point(basePos.X + 68, basePos.Y + 16), 30);
            btn90D = MakeRangeButton("90D", new Point(basePos.X + 140, basePos.Y + 16), 90);

            HighlightRangeButton(btn30D);

            this.Controls.Add(btn7D);
            this.Controls.Add(btn30D);
            this.Controls.Add(btn90D);
            btn7D.BringToFront();
            btn30D.BringToFront();
            btn90D.BringToFront();
        }

        private Button MakeRangeButton(string text, Point loc, int days)
        {
            var btn = new Button
            {
                Text = text,
                Size = new Size(58, 26),
                Location = loc,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 8.5f, FontStyle.Bold),
                ForeColor = Color.FromArgb(160, 160, 190),
                BackColor = Color.FromArgb(30, 30, 50),
                Cursor = Cursors.Hand,
                Anchor = AnchorStyles.Top | AnchorStyles.Right
            };
            btn.FlatAppearance.BorderColor = Color.FromArgb(60, 60, 90);
            btn.FlatAppearance.BorderSize = 1;
            btn.Click += (s, e) =>
            {
                _currentDays = days;
                HighlightRangeButton(btn);
                LoadSalesTrend();
            };
            return btn;
        }

        private void HighlightRangeButton(Button active)
        {
            foreach (var b in new[] { btn7D, btn30D, btn90D })
            {
                if (b == null) continue;
                b.BackColor = (b == active)
                    ? Color.FromArgb(0, 150, 255)
                    : Color.FromArgb(30, 30, 50);
                b.ForeColor = (b == active)
                    ? Color.White
                    : Color.FromArgb(160, 160, 190);
            }
        }



        private void BuildStockListPanel()
        {
            pnlStockList = new Panel
            {
                BackColor = Color.FromArgb(28, 10, 16),
                Size = new Size(330, 200),
                Location = new Point(pnlStockAlert.Left, pnlStockAlert.Bottom + 4),
                Visible = false,
                Anchor = AnchorStyles.Top | AnchorStyles.Right
            };
            pnlStockList.Paint += (s, e) =>
            {
                using (var pen = new Pen(Color.FromArgb(180, 40, 60), 1))
                    e.Graphics.DrawRectangle(pen, 0, 0, pnlStockList.Width - 1, pnlStockList.Height - 1);
            };

            Label hdr = new Label
            {
                Text = "ITEMS NEEDING RESTOCK",
                Font = new Font("Segoe UI", 7.5f, FontStyle.Bold),
                ForeColor = Color.FromArgb(200, 60, 80),
                Location = new Point(8, 6),
                Size = new Size(314, 16),
                BackColor = Color.Transparent
            };

            lvStockItems = new ListView
            {
                View = View.Details,
                FullRowSelect = true,
                GridLines = false,
                HeaderStyle = ColumnHeaderStyle.Nonclickable,
                BackColor = Color.FromArgb(28, 10, 16),
                ForeColor = Color.FromArgb(220, 200, 210),
                BorderStyle = BorderStyle.None,
                Font = new Font("Segoe UI", 8.5f),
                Location = new Point(8, 28),
                Size = new Size(314, 164)
            };
            lvStockItems.Columns.Add("Product", 220);
            lvStockItems.Columns.Add("Qty", 80, HorizontalAlignment.Center);

            pnlStockList.Controls.Add(hdr);
            pnlStockList.Controls.Add(lvStockItems);
            this.Controls.Add(pnlStockList);
            pnlStockList.BringToFront();
        }

        private void ToggleStockList(object sender, EventArgs e)
        {
            _stockListVisible = !_stockListVisible;
            pnlStockList.Visible = _stockListVisible;

            if (_stockListVisible)
                RefreshStockList();
        }

        private void RefreshStockList()
        {
            lvStockItems.Items.Clear();
            using (SqlConnection conn = new SqlConnection(connStr))
            {
                try
                {
                    conn.Open();
                    SqlCommand cmd = new SqlCommand(
                        "SELECT Name, StockQuantity FROM Products WHERE StockQuantity < 5 ORDER BY StockQuantity ASC",
                        conn);
                    SqlDataReader reader = cmd.ExecuteReader();
                    bool any = false;
                    while (reader.Read())
                    {
                        any = true;
                        var item = new ListViewItem(reader["Name"].ToString());
                        item.SubItems.Add(reader["StockQuantity"].ToString() + " left");
                        item.ForeColor = Convert.ToInt32(reader["StockQuantity"]) <= 1
                            ? Color.FromArgb(255, 80, 100)
                            : Color.FromArgb(220, 180, 185);
                        lvStockItems.Items.Add(item);
                    }
                    if (!any)
                    {
                        var ok = new ListViewItem("All items well-stocked");
                        ok.ForeColor = Color.FromArgb(0, 200, 150);
                        lvStockItems.Items.Add(ok);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Stock list error: " + ex.Message);
                }
            }
        }



        private void BuildLastUpdatedLabel()
        {
            lblLastUpdated = new Label
            {
                Text = "",
                Font = new Font("Segoe UI", 7.5f, FontStyle.Italic),
                ForeColor = Color.FromArgb(90, 90, 115),
                Size = new Size(220, 18),
                BackColor = Color.Transparent,
                Anchor = AnchorStyles.Bottom | AnchorStyles.Right
            };


            lblLastUpdated.Location = new Point(chart1.Right - 224, chart1.Bottom + 4);
            this.Controls.Add(lblLastUpdated);
            lblLastUpdated.BringToFront();
        }



        public void LoadSalesTrend()
        {
            using (SqlConnection conn = new SqlConnection(connStr))
            {
                conn.Open();
                try
                {


                    string revSql = @"SELECT ISNULL(SUM(TotalAmount),0)
                                      FROM Transactions
                                      WHERE CAST(TransactionTime AS DATE) = CAST(GETDATE() AS DATE)";
                    decimal todayRev = Convert.ToDecimal(new SqlCommand(revSql, conn).ExecuteScalar());
                    lblDailyRevenue.Text = "₱" + todayRev.ToString("N0");



                    string avgSql = @"SELECT ISNULL(AVG(DailyTotal), 0)
                                      FROM (
                                          SELECT CAST(TransactionTime AS DATE) d,
                                                 SUM(TotalAmount) DailyTotal
                                          FROM Transactions
                                          WHERE TransactionTime >= DATEADD(day, -7, GETDATE())
                                            AND CAST(TransactionTime AS DATE) <> CAST(GETDATE() AS DATE)
                                          GROUP BY CAST(TransactionTime AS DATE)
                                      ) t";
                    decimal avg7 = Convert.ToDecimal(new SqlCommand(avgSql, conn).ExecuteScalar());
                    UpdateTrendBadge(todayRev, avg7);


                    string countSql = @"SELECT COUNT(*) FROM Transactions
                                        WHERE CAST(TransactionTime AS DATE) = CAST(GETDATE() AS DATE)";
                    int orders = Convert.ToInt32(new SqlCommand(countSql, conn).ExecuteScalar());
                    lblOrderCount.Text = orders + " Orders";


                    string stockSql = "SELECT COUNT(*) FROM Products WHERE StockQuantity < 5";
                    int lowStock = Convert.ToInt32(new SqlCommand(stockSql, conn).ExecuteScalar());
                    lblStockAlert.Text = lowStock + " Items";
                    pnlStockAlert.BackColor = lowStock > 0
                        ? Color.FromArgb(35, 15, 20)
                        : Color.FromArgb(20, 20, 40);


                    if (_stockListVisible) RefreshStockList();



                    string summarySql = @"SELECT
                                            SUM(DailyRevenue) AS Total,
                                            AVG(DailyRevenue) AS DailyAvg,
                                            MAX(DailyRevenue) AS PeakRev
                                          FROM (
                                              SELECT CAST(TransactionTime AS DATE) AS SaleDate,
                                                     SUM(TotalAmount)              AS DailyRevenue
                                              FROM Transactions
                                              WHERE TransactionTime >= DATEADD(day, -30, GETDATE())
                                              GROUP BY CAST(TransactionTime AS DATE)
                                          ) d";

                    using (SqlDataReader sr = new SqlCommand(summarySql, conn).ExecuteReader())
                    {
                        if (sr.Read() && sr["Total"] != DBNull.Value)
                        {
                            decimal total = Convert.ToDecimal(sr["Total"]);
                            decimal dailyAvg = Convert.ToDecimal(sr["DailyAvg"]);
                            decimal peakRev = Convert.ToDecimal(sr["PeakRev"]);
                            sr.Close();



                            string peakDateSql = @"SELECT TOP 1 CAST(TransactionTime AS DATE)
                                                   FROM Transactions
                                                   WHERE TransactionTime >= DATEADD(day, -30, GETDATE())
                                                   GROUP BY CAST(TransactionTime AS DATE)
                                                   ORDER BY SUM(TotalAmount) DESC";
                            object peakDateObj = new SqlCommand(peakDateSql, conn).ExecuteScalar();
                            string peakDateStr = peakDateObj != null
                                ? Convert.ToDateTime(peakDateObj).ToString("MM/dd")
                                : "—";

                            if (lblSummary30 != null)
                            {
                                lblSummary30.Text = "₱" + total.ToString("N0");
                                lblSummaryAvg.Text = "₱" + dailyAvg.ToString("N0");
                                lblSummaryPeak.Text = "₱" + peakRev.ToString("N0") + " (" + peakDateStr + ")";
                            }
                        }
                    }



                    string chartSql = @"SELECT CAST(TransactionTime AS DATE) AS SaleDate,
                                               SUM(TotalAmount) AS DailyRevenue
                                        FROM Transactions
                                        WHERE TransactionTime >= DATEADD(day, -@days, GETDATE())
                                        GROUP BY CAST(TransactionTime AS DATE)
                                        ORDER BY SaleDate ASC";
                    SqlCommand cmdChart = new SqlCommand(chartSql, conn);
                    cmdChart.Parameters.AddWithValue("@days", _currentDays);

                    DataTable dt = new DataTable();
                    new SqlDataAdapter(cmdChart).Fill(dt);

                    BuildChart(dt);


                    if (lblLastUpdated != null)
                        lblLastUpdated.Text = "Last updated: " + DateTime.Now.ToString("hh:mm:ss tt");
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Dashboard Error: " + ex.Message);
                }
            }
        }


        private void BuildChart(DataTable dt)
        {
            chart1.Series.Clear();
            chart1.ChartAreas.Clear();
            chart1.Titles.Clear();
            chart1.Legends.Clear();
            chart1.BackColor = Color.FromArgb(22, 22, 38);
            chart1.BorderlineColor = Color.Transparent;


            string rangeLabel = _currentDays == 7 ? "Last 7 Days"
                               : _currentDays == 30 ? "Last 30 Days"
                               : "Last 90 Days";
            chart1.Titles.Add(new Title("Sales Revenue Trend — " + rangeLabel)
            {
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 13f, FontStyle.Bold),
                Docking = Docking.Top,
                Alignment = ContentAlignment.MiddleCenter,
                BackColor = Color.Transparent,
            });


            ChartArea area = new ChartArea("Main");
            area.BackColor = Color.Transparent;
            area.BorderColor = Color.Transparent;
            area.InnerPlotPosition = new ElementPosition(5, 10, 88, 78);

            area.AxisX.LabelStyle.ForeColor = Color.LightSteelBlue;
            area.AxisX.LabelStyle.Format = "MM/dd";
            area.AxisX.LabelStyle.Font = new Font("Segoe UI", 8f);
            area.AxisX.LineColor = Color.FromArgb(80, 80, 100);
            area.AxisX.MajorGrid.LineColor = Color.FromArgb(40, 40, 60);
            area.AxisX.MajorGrid.LineDashStyle = ChartDashStyle.Dash;
            area.AxisX.MajorTickMark.LineColor = Color.Transparent;
            area.AxisX.Interval = _currentDays <= 7 ? 1 : (_currentDays <= 30 ? 2 : 7);
            area.AxisX.IntervalType = DateTimeIntervalType.Days;

            area.AxisY.LabelStyle.ForeColor = Color.LightSteelBlue;
            area.AxisY.LabelStyle.Font = new Font("Segoe UI", 8f);
            area.AxisY.LabelStyle.Format = "₱#,##0";
            area.AxisY.LineColor = Color.FromArgb(80, 80, 100);
            area.AxisY.MajorGrid.LineColor = Color.FromArgb(40, 40, 60);
            area.AxisY.MajorGrid.LineDashStyle = ChartDashStyle.Dash;
            area.AxisY.MajorTickMark.LineColor = Color.Transparent;

            chart1.ChartAreas.Add(area);


            Series revSeries = new Series("Revenue")
            {
                ChartType = SeriesChartType.Spline,
                XValueType = ChartValueType.Date,
                Color = Color.FromArgb(0, 191, 255),
                BorderWidth = 3,
                MarkerStyle = MarkerStyle.Circle,
                MarkerSize = 8,
                MarkerColor = Color.White,
                MarkerBorderColor = Color.FromArgb(0, 191, 255),
                MarkerBorderWidth = 2,
                IsValueShownAsLabel = true,
                LabelForeColor = Color.SpringGreen,
                LabelFormat = "₱#,##0",
                Font = new Font("Segoe UI", 7f, FontStyle.Bold),
            };

            decimal maxVal = 0;
            int maxIdx = -1;
            int idx = 0;

            foreach (DataRow row in dt.Rows)
            {
                decimal rev = Convert.ToDecimal(row["DailyRevenue"]);
                revSeries.Points.AddXY(Convert.ToDateTime(row["SaleDate"]), rev);
                if (rev > maxVal) { maxVal = rev; maxIdx = idx; }
                idx++;
            }

            if (dt.Rows.Count == 0)
                revSeries.Points.AddXY(DateTime.Today, 0);

            chart1.Series.Add(revSeries);


            if (maxIdx >= 0)
            {
                chart1.Series["Revenue"].Points[maxIdx].MarkerColor = Color.FromArgb(255, 190, 0);
                chart1.Series["Revenue"].Points[maxIdx].MarkerSize = 13;
                chart1.Series["Revenue"].Points[maxIdx].MarkerBorderColor = Color.White;
                chart1.Series["Revenue"].Points[maxIdx].MarkerBorderWidth = 2;
                chart1.Series["Revenue"].Points[maxIdx].LabelForeColor = Color.FromArgb(255, 215, 0);
            }


            chart1.Legends.Add(new Legend("Main")
            {
                BackColor = Color.Transparent,
                ForeColor = Color.LightSteelBlue,
                Font = new Font("Segoe UI", 8.5f),
                Docking = Docking.Bottom,
                Alignment = StringAlignment.Center
            });

            chart1.Update();
        }



        private void UpdateTrendBadge(decimal today, decimal avg7)
        {
            if (lblTrend == null) return;

            if (avg7 == 0)
            {
                lblTrend.Text = "";
                return;
            }

            double pct = (double)((today - avg7) / avg7 * 100);
            bool up = pct >= 0;
            lblTrend.Text = (up ? "▲ +" : "▼ ") + Math.Abs(pct).ToString("F1") + "% vs 7-day avg";
            lblTrend.ForeColor = up
                ? Color.FromArgb(0, 210, 140)
                : Color.FromArgb(255, 90, 110);
        }



        private Label MakeIconLabel(string emoji, Color color, Point loc) =>
            new Label
            {
                Text = emoji,
                Font = new Font("Segoe UI Emoji", 20f),
                ForeColor = color,
                Location = loc,
                Size = new Size(45, 45),
                BackColor = Color.Transparent,
                TextAlign = ContentAlignment.MiddleCenter
            };

        private Label MakeTitleLabel(string text, Point loc) =>
            new Label
            {
                Text = text,
                Font = new Font("Segoe UI", 8f, FontStyle.Bold),
                ForeColor = Color.FromArgb(160, 160, 180),
                Location = loc,
                Size = new Size(255, 20),
                BackColor = Color.Transparent
            };




        private void btnBack_Click(object sender, EventArgs e) { this.Close(); }
        private void btnBackdash_Click(object sender, EventArgs e) { this.Close(); }



        private void lblStockAlert_Click(object sender, EventArgs e)
        {
            ToggleStockList(sender, e);
        }
    }
}