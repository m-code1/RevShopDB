using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace RevShopDB_1
{
    public partial class MainForm : Form
    {
        public MainForm(string user)
        {
            InitializeComponent();

            lblHome.Text = "HOME";
            lblHome.ForeColor = Color.White;
            StyleMainForm(user);
        }




        private void StyleMainForm(string user)
        {

            panel1Top.BackColor = Color.FromArgb(12, 12, 28);
            panel1Top.Height = 72;
            panel1Top.Paint += (s, e) =>
            {
                using (var pen = new Pen(Color.FromArgb(60, 60, 120), 1))
                    e.Graphics.DrawLine(pen, 0, panel1Top.Height - 1, panel1Top.Width, panel1Top.Height - 1);
            };

            lblRevshopDB.ForeColor = Color.FromArgb(0, 200, 180);
            lblRevshopDB.Font = new Font("Segoe UI", 16f, FontStyle.Bold);

            lblHome.ForeColor = Color.White;
            lblHome.Font = new Font("Segoe UI", 15f, FontStyle.Bold);


            label2.Text = user;
            label2.ForeColor = Color.White;
            label2.Font = new Font("Segoe UI", 10f, FontStyle.Bold);


            panel1Top.Paint += (s, e) =>
            {
                int badgeX = label2.Left - 12;
                int badgeY = label2.Top - 6;
                int badgeW = label2.Width + 24;
                int badgeH = label2.Height + 12;

                using (var brush = new SolidBrush(Color.FromArgb(40, 0, 200, 180)))
                    e.Graphics.FillRectangle(brush, badgeX, badgeY, badgeW, badgeH);
                using (var pen = new Pen(Color.FromArgb(0, 200, 180), 1))
                    e.Graphics.DrawRectangle(pen, badgeX, badgeY, badgeW, badgeH);
            };


            panel2Left.BackColor = Color.FromArgb(12, 12, 28);
            panel2Left.Width = 205;
            panel2Left.Paint += (s, e) =>
            {

                using (var pen = new Pen(Color.FromArgb(40, 40, 80), 1))
                    e.Graphics.DrawLine(pen, panel2Left.Width - 1, 0, panel2Left.Width - 1, panel2Left.Height);


                using (var brush = new SolidBrush(Color.FromArgb(8, 8, 20)))
                    e.Graphics.FillRectangle(brush, 0, 0, panel2Left.Width, 10);
            };


            var navButtons = new[]
            {
        (btnDashboard, "⬛  Dashboard", Color.FromArgb(102, 102, 255)),
        (btnProducts,  "📦  Products",  Color.FromArgb(255, 105, 180)),
        (btnCategories,"🏷  Categories",Color.LightSeaGreen),
        (btnSales,     "🛒  Sales",     Color.FromArgb(255, 127, 80)),
        (btnReports,   "📊  Reports",   Color.RoyalBlue),
    };

            foreach (var (btn, text, color) in navButtons)
            {
                btn.Text = text;
                btn.Font = new Font("Segoe UI", 11f, FontStyle.Bold);
                btn.ForeColor = Color.FromArgb(180, 180, 210);
                btn.BackColor = Color.Transparent;
                btn.FlatStyle = FlatStyle.Flat;
                btn.FlatAppearance.BorderSize = 0;
                btn.FlatAppearance.MouseOverBackColor = Color.FromArgb(30, 30, 60);
                btn.Cursor = Cursors.Hand;
                btn.TextAlign = ContentAlignment.MiddleLeft;
                btn.Padding = new Padding(15, 0, 0, 0);
                btn.Height = 56;


                btn.MouseEnter += (s, e) =>
                {
                    if (btn != currentButton)
                    {
                        btn.ForeColor = Color.White;
                        btn.BackColor = Color.FromArgb(25, 25, 55);
                    }
                };
                btn.MouseLeave += (s, e) =>
                {
                    if (btn != currentButton)
                    {
                        btn.ForeColor = Color.FromArgb(180, 180, 210);
                        btn.BackColor = Color.Transparent;
                    }
                };
            }


            panelCenter.BackColor = Color.FromArgb(28, 28, 52);


            DrawHomeScreen();
        }

        private void DrawHomeScreen()
        {
            panelCenter.Controls.Clear();


            Panel welcomePanel = new Panel
            {
                Size = new Size(600, 300),
                BackColor = Color.Transparent,
                Location = new Point(
                    (panelCenter.Width - 600) / 2,
                    (panelCenter.Height - 300) / 2 - 40)
            };

            welcomePanel.Paint += (s, e) =>
            {
                var g = e.Graphics;
                g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
                g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.AntiAlias;


                using (var brush = new System.Drawing.Drawing2D.PathGradientBrush(
                    new PointF[] {
                new PointF(300, 120),
                new PointF(0, 240), new PointF(600, 240),
                new PointF(300, 0)
                    }))
                {
                    brush.CenterColor = Color.FromArgb(30, 0, 200, 180);
                    brush.SurroundColors = new[] { Color.Transparent };
                    g.FillEllipse(brush, 100, 20, 400, 200);
                }

                using (var font = new Font("Segoe UI Emoji", 48f, GraphicsUnit.Point))
                using (var brush = new SolidBrush(Color.White))
                {
                    var sf = new StringFormat
                    {
                        Alignment = StringAlignment.Center,
                        LineAlignment = StringAlignment.Center
                    };
                    g.DrawString("🚗", font, brush, new RectangleF(0, 10, 600, 120), sf);
                }

                using (var font = new Font("Segoe UI", 26f, FontStyle.Bold))
                using (var brush = new SolidBrush(Color.White))
                {
                    var sf = new StringFormat { Alignment = StringAlignment.Center };
                    g.DrawString("Welcome to RevShopDB", font, brush, new RectangleF(0, 130, 600, 50), sf);
                }

                using (var font = new Font("Segoe UI", 11f))
                using (var brush = new SolidBrush(Color.FromArgb(150, 150, 200)))
                {
                    var sf = new StringFormat { Alignment = StringAlignment.Center };
                    g.DrawString("Your complete auto parts management system", font, brush,
                        new RectangleF(0, 178, 600, 30), sf);
                }

                using (var pen = new Pen(Color.FromArgb(0, 200, 180), 3))
                    g.DrawLine(pen, 200, 215, 400, 215);
            };

            string[] hints = { "📊 Dashboard", "📦 Products", "🛒 Sales", "📈 Reports" };
            Color[] hintColors = {
        Color.FromArgb(102, 102, 255),
        Color.FromArgb(255, 105, 180),
        Color.FromArgb(255, 127, 80),
        Color.RoyalBlue
    };

            int cardW = 130, cardH = 60, cardGap = 16;
            int totalW = hints.Length * cardW + (hints.Length - 1) * cardGap;
            int startX = (panelCenter.Width - totalW) / 2;

            for (int i = 0; i < hints.Length; i++)
            {
                int idx = i;
                Panel card = new Panel
                {
                    Size = new Size(cardW, cardH),
                    Location = new Point(startX + idx * (cardW + cardGap), 340),
                    BackColor = Color.FromArgb(20, 20, 45),
                    Cursor = Cursors.Hand,
                    Tag = hintColors[idx]
                };

                Color cardColor = hintColors[idx];
                string cardText = hints[idx];

                card.Paint += (s, e) =>
                {
                    e.Graphics.TextRenderingHint = System.Drawing.Text.TextRenderingHint.AntiAlias;
                    using (var brush = new SolidBrush(cardColor))
                        e.Graphics.FillRectangle(brush, 0, 0, 4, card.Height);
                    using (var pen = new Pen(Color.FromArgb(40, cardColor.R, cardColor.G, cardColor.B), 1))
                        e.Graphics.DrawRectangle(pen, 0, 0, card.Width - 1, card.Height - 1);
                    using (var font = new Font("Segoe UI", 9.5f, FontStyle.Bold))
                    using (var brush = new SolidBrush(Color.White))
                    {
                        var sf = new StringFormat
                        {
                            Alignment = StringAlignment.Center,
                            LineAlignment = StringAlignment.Center
                        };
                        e.Graphics.DrawString(cardText, font, brush,
                            new RectangleF(0, 0, card.Width, card.Height), sf);
                    }
                };

                card.MouseEnter += (s, e) => card.BackColor = Color.FromArgb(30, 30, 65);
                card.MouseLeave += (s, e) => card.BackColor = Color.FromArgb(20, 20, 45);

                welcomePanel.Controls.Add(card);
            }

            panelCenter.Controls.Add(welcomePanel);

            panelCenter.Resize += (s, e) =>
            {
                welcomePanel.Location = new Point(
                    (panelCenter.Width - 600) / 2,
                    (panelCenter.Height - 300) / 2 - 40);

                int newStartX = (panelCenter.Width - totalW) / 2;
                for (int i = 0; i < welcomePanel.Controls.Count; i++)
                {
                    if (welcomePanel.Controls[i] is Panel c)
                        c.Location = new Point(newStartX - welcomePanel.Left + i * (cardW + cardGap), 340);
                }
            };
        }




        private void linkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            this.Hide();
            LoginForm login = new LoginForm();
            login.Show();
        }

        private void btnDashboard_MouseEnter(object sender, EventArgs e)
        {

        }

        private void btnDashboard_MouseLeave(object sender, EventArgs e)
        {
        }

        private void btnProducts_MouseEnter(object sender, EventArgs e)
        {
        }

        private void btnProducts_MouseLeave(object sender, EventArgs e)
        {
        }

        private void btnCategories_MouseEnter(object sender, EventArgs e)
        {
        }

        private void btnCategories_MouseLeave(object sender, EventArgs e)
        {
        }

        private void btnSales_MouseEnter(object sender, EventArgs e)
        {

        }

        private void btnSales_MouseLeave(object sender, EventArgs e)
        {
        }

        private void btnReports_MouseEnter(object sender, EventArgs e)
        {
        }

        private void btnReports_MouseLeave(object sender, EventArgs e)
        {
        }

        private void btnProducts_Click(object sender, EventArgs e)
        {
            lblHome.Text = "MANAGE PRODUCTS";
            ActivateButton(sender, Color.FromArgb(255, 105, 180));
            loadForm(new FormProduct());
        }

        private void btnCategories_Click(object sender, EventArgs e)
        {
            lblHome.Text = "CATEGORIES";
            ActivateButton(sender, Color.LightSeaGreen);
            loadForm(new CategoriesForm());
        }

        private void btnSales_Click(object sender, EventArgs e)
        {
            lblHome.Text = "SALES & POS";
            ActivateButton(sender, Color.FromArgb(255, 127, 80));
            loadForm(new SalesForm());
        }

        private void btnDashboard_Click(object sender, EventArgs e)
        {
            lblHome.Text = "DASHBOARD";
            ActivateButton(sender, Color.FromArgb(102, 102, 255));
            loadForm(new DashboardForm());
        }

        private void picList_Click(object sender, EventArgs e)
        {
            if (panel2Left.Width > 0)
            {
                panel2Left.Width = 0;
            }
            else
            {
                panel2Left.Width = 205;
            }
        }


        private void loadForm(object Form)
        {

            if (this.panelCenter.Controls.Count > 0)
                this.panelCenter.Controls.RemoveAt(0);

            Form f = Form as Form;
            f.TopLevel = false;
            f.Dock = DockStyle.Fill;
            this.panelCenter.Controls.Add(f);
            this.panelCenter.Tag = f;
            f.Show();
        }

        private Button currentButton;

        private void ActivateButton(object senderBtn, Color activeColor)
        {
            if (senderBtn is Button btn)
            {
                lblHome.Text = btn.Text.ToUpper();
                lblHome.ForeColor = activeColor; 

                foreach (Control previousBtn in panel2Left.Controls)
                {
                    if (previousBtn is Button)
                    {
                        previousBtn.BackColor = Color.FromArgb(31, 34, 61);
                        previousBtn.ForeColor = Color.White;
                    }
                }

                currentButton = btn;
                currentButton.BackColor = activeColor;
                currentButton.ForeColor = Color.White;
            }
        }

        private void btnReports_Click(object sender, EventArgs e)
        {
            lblHome.Text = "REPORTS";
            ActivateButton(sender, Color.RoyalBlue);

            loadForm(new ReportsForm());
        }


        private void ReturnToHome()
        {

            lblHome.Text = "HOME";
            lblHome.ForeColor = Color.White;

            foreach (Control btn in panel2Left.Controls)
            {
                if (btn is Button b)
                {
                    b.BackColor = Color.Transparent;
                    b.ForeColor = Color.FromArgb(180, 180, 210);
                }
            }

            currentButton = null;
            DrawHomeScreen();
        }

        private void lblRevshopDB_Click(object sender, EventArgs e)
        {
            ReturnToHome();
        }

    }
}
