using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace RevShopDB_1
{
    public partial class ProductCard : UserControl
    {
        public event EventHandler<int> AddToCartClicked;
        public event EventHandler<int> ViewClicked;

        private int _productId;
        private bool _isLowStock = false;
        private Label _stockBadge;

        private readonly Color _normalAccent = Color.FromArgb(255, 105, 180);
        private readonly Color _lowAccent = Color.FromArgb(220, 50, 50);
        private readonly Color _hoverBg = Color.FromArgb(28, 28, 58);
        private readonly Color _normalBg = Color.FromArgb(20, 20, 40);

        public ProductCard()
        {
            InitializeComponent();
            ApplyStyles();
            AddStockBadge();

        }


        private void ApplyStyles()
        {
            this.BackColor = Color.Transparent;
            this.DoubleBuffered = true;


            pnlProductCard.BackColor = _normalBg;
            pnlProductCard.Paint += PnlCard_Paint;
            pnlProductCard.MouseEnter += (s, e) => { pnlProductCard.BackColor = _hoverBg; pnlProductCard.Invalidate(); };
            pnlProductCard.MouseLeave += (s, e) => { pnlProductCard.BackColor = _normalBg; pnlProductCard.Invalidate(); };
            ApplyRounded(pnlProductCard, 12);


            picProduct.BackColor = Color.FromArgb(12, 12, 28);


            lblCategory.Font = new Font("Segoe UI", 7.5f, FontStyle.Bold);
            lblCategory.ForeColor = Color.FromArgb(0, 200, 180);
            lblCategory.BackColor = Color.Transparent;

            lblBrand.Font = new Font("Segoe UI", 8f);
            lblBrand.ForeColor = Color.FromArgb(110, 110, 145);
            lblBrand.BackColor = Color.Transparent;

            lblName.Font = new Font("Segoe UI", 9.5f, FontStyle.Bold);
            lblName.ForeColor = Color.White;
            lblName.BackColor = Color.Transparent;

            lblPrice.Font = new Font("Segoe UI", 10f, FontStyle.Bold);
            lblPrice.ForeColor = Color.FromArgb(255, 200, 0);
            lblPrice.BackColor = Color.Transparent;


            btnAddCart.BackColor = Color.FromArgb(0, 180, 140);
            btnAddCart.ForeColor = Color.White;
            btnAddCart.FlatStyle = FlatStyle.Flat;
            btnAddCart.FlatAppearance.BorderSize = 0;
            btnAddCart.Font = new Font("Segoe UI", 9f, FontStyle.Bold);
            btnAddCart.Cursor = Cursors.Hand;
            ApplyRounded(btnAddCart, 8);
            btnAddCart.MouseEnter += (s, e) => { if (!_isLowStock) btnAddCart.BackColor = Color.FromArgb(0, 210, 165); };
            btnAddCart.MouseLeave += (s, e) => { if (!_isLowStock) btnAddCart.BackColor = Color.FromArgb(0, 180, 140); };

            
            btnView.BackColor = Color.FromArgb(25, 25, 52);
            btnView.ForeColor = Color.FromArgb(160, 160, 210);
            btnView.FlatStyle = FlatStyle.Flat;
            btnView.FlatAppearance.BorderColor = Color.FromArgb(50, 50, 85);
            btnView.FlatAppearance.BorderSize = 1;
            btnView.Font = new Font("Segoe UI", 11f);
            btnView.Cursor = Cursors.Hand;
            ApplyRounded(btnView, 8);
            btnView.MouseEnter += (s, e) => { btnView.BackColor = Color.FromArgb(40, 40, 75); btnView.ForeColor = Color.White; };
            btnView.MouseLeave += (s, e) => { btnView.BackColor = Color.FromArgb(25, 25, 52); btnView.ForeColor = Color.FromArgb(160, 160, 210); };
        }

        private void AddStockBadge()
        {
            _stockBadge = new Label
            {
                AutoSize = false,
                Size = new Size(88, 22),
                Location = new Point(8, 8),
                TextAlign = ContentAlignment.MiddleLeft,
                Font = new Font("Segoe UI", 7.5f, FontStyle.Bold),
                BackColor = Color.FromArgb(140, 20, 20),
                ForeColor = Color.FromArgb(255, 170, 170),
                Visible = false,
                Padding = new Padding(4, 0, 0, 0),
                Text = "⚠ Only X left"
            };
            ApplyRounded(_stockBadge, 10);
            picProduct.Controls.Add(_stockBadge);
            _stockBadge.BringToFront();
        }

        private void PnlCard_Paint(object sender, PaintEventArgs e)
        {
            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            Color accent = _isLowStock ? _lowAccent : _normalAccent;
            int w = pnlProductCard.Width - 1;
            int h = pnlProductCard.Height - 1;

            using (var pen = new Pen(accent, 1.5f))
            using (var path = MakeRoundedPath(new Rectangle(1, 1, w - 1, h - 1), 12))
                g.DrawPath(pen, path);

            using (var brush = new SolidBrush(accent))
            using (var bar = MakeRoundedTopPath(new Rectangle(0, 0, pnlProductCard.Width, 3), 12))
                g.FillPath(brush, bar);

            using (var pen = new Pen(Color.FromArgb(40, 40, 72), 1))
                g.DrawLine(pen, 10, 218, pnlProductCard.Width - 10, 218);
        }

        public void SetData(int productId, string brand, string name,
                            decimal price, byte[] imageData, string category = "")
        {
            _productId = productId;
            lblCategory.Text = category.Length > 22 ? category.Substring(0, 20) + "…" : category;
            lblBrand.Text = brand;
            lblName.Text = name;
            lblPrice.Text = $"₱ {price:N2}";

            if (imageData != null && imageData.Length > 0)
            {
                using (var ms = new System.IO.MemoryStream(imageData))
                    picProduct.Image = Image.FromStream(ms);
            }
        }

        public void SetInCartState(int qty)
        {

            if (btnAddCart != null)
            {
                btnAddCart.Text = $"✔  In Cart ({qty})";
                btnAddCart.BackColor = Color.FromArgb(8, 80, 65);
                btnAddCart.ForeColor = Color.FromArgb(100, 210, 180);
            }


            this.BackColor = Color.FromArgb(8, 60, 50);
            this.Paint += (s, e) =>
            {
                using (var pen = new Pen(Color.FromArgb(0, 180, 140), 2))
                    e.Graphics.DrawRectangle(pen, 1, 1, this.Width - 3, this.Height - 3);
            };
            this.Invalidate();
        }

        public void SetStockBadge(int stock)
        {
            _isLowStock = true;
            pnlProductCard.Invalidate();


            btnAddCart.BackColor = Color.FromArgb(160, 30, 30);
            btnAddCart.MouseEnter -= null;
            btnAddCart.MouseEnter += (s, e) => btnAddCart.BackColor = Color.FromArgb(190, 50, 50);
            btnAddCart.MouseLeave += (s, e) => btnAddCart.BackColor = Color.FromArgb(160, 30, 30);


            lblPrice.ForeColor = Color.FromArgb(220, 60, 60);


            _stockBadge.Text = stock <= 0 ? "⚠ Out of Stock" : $"⚠ Only {stock} left";
            _stockBadge.Width = stock <= 0 ? 98 : 86;
            _stockBadge.Visible = true;
            ApplyRounded(_stockBadge, 10);
        }


        private static void ApplyRounded(Control ctrl, int r)
        {
            using (var p = MakeRoundedPath(new Rectangle(0, 0, ctrl.Width, ctrl.Height), r))
                ctrl.Region = new Region(p);
        }

        private static GraphicsPath MakeRoundedPath(Rectangle rect, int r)
        {
            int d = r * 2;
            var p = new GraphicsPath();
            p.AddArc(rect.X, rect.Y, d, d, 180, 90);
            p.AddArc(rect.Right - d, rect.Y, d, d, 270, 90);
            p.AddArc(rect.Right - d, rect.Bottom - d, d, d, 0, 90);
            p.AddArc(rect.X, rect.Bottom - d, d, d, 90, 90);
            p.CloseFigure();
            return p;
        }

        private static GraphicsPath MakeRoundedTopPath(Rectangle rect, int r)
        {
            int d = r * 2;
            var p = new GraphicsPath();
            p.AddArc(rect.X, rect.Y, d, d, 180, 90);
            p.AddArc(rect.Right - d, rect.Y, d, d, 270, 90);
            p.AddLine(rect.Right, rect.Bottom, rect.X, rect.Bottom);
            p.CloseFigure();
            return p;
        }

        private void btnAddCart_Click(object sender, EventArgs e)
            => AddToCartClicked?.Invoke(this, _productId);

        private void btnView_Click(object sender, EventArgs e)
            => ViewClicked?.Invoke(this, _productId);
    }
}