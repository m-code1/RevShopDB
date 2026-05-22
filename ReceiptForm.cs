using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Printing;
using System.Windows.Forms;

namespace RevShopDB_1
{
    public partial class ReceiptForm : Form
    {


        private int _txnID;
        private string _cashier;
        private string _customer;
        private string _payment;
        private decimal _total;
        private decimal _change;
        private List<CartItem> _items;



        public class CartItem
        {
            public string Name { get; set; }
            public string Brand { get; set; }
            public int Quantity { get; set; }
            public decimal UnitPrice { get; set; }
            public decimal Subtotal => UnitPrice * Quantity;
        }



        public ReceiptForm(
            int txnID,
            string cashier,
            string customer,
            string payment,
            decimal total,
            decimal change,
            List<CartItem> items)
        {
            InitializeComponent();

            _txnID = txnID;
            _cashier = cashier;
            _customer = customer;
            _payment = payment;
            _total = total;
            _change = change;
            _items = items;

            StyleForm();
            FillReceipt();
        }



        private void StyleForm()
        {
            this.BackColor = Color.FromArgb(14, 14, 30);


            lblShopName.ForeColor = Color.FromArgb(255, 159, 67);
            lblShopName.Font = new Font("Segoe UI", 13f, FontStyle.Bold);
            lblShopName.TextAlign = ContentAlignment.MiddleCenter;


            lblInvoiceNo.ForeColor = Color.FromArgb(130, 130, 170);
            lblInvoiceNo.Font = new Font("Segoe UI", 9f);


            lblReceiptCustomer.ForeColor = Color.White;
            lblReceiptCustomer.Font = new Font("Segoe UI", 9f);


            label4.ForeColor = Color.FromArgb(46, 204, 113);
            label4.Font = new Font("Segoe UI", 9f);


            lblReceiptTotal.ForeColor = Color.FromArgb(46, 204, 113);
            lblReceiptTotal.Font = new Font("Segoe UI", 10f, FontStyle.Bold);


            label1.ForeColor = Color.Gray;
            label1.Font = new Font("Segoe UI", 9f, FontStyle.Italic);
            label1.TextAlign = ContentAlignment.MiddleCenter;


            rtbItems.BackColor = Color.FromArgb(14, 14, 30);
            rtbItems.ForeColor = Color.White;
            rtbItems.Font = new Font("Courier New", 9.5f);
            rtbItems.BorderStyle = BorderStyle.None;
            rtbItems.ReadOnly = true;
            rtbItems.ScrollBars = RichTextBoxScrollBars.Vertical;


            StyleBtn(btnPrintReceipt, "🖨  Print Receipt", Color.FromArgb(26, 95, 160));
            StyleBtn(btnOK, "OK / Close", Color.FromArgb(30, 30, 60));
            btnOK.FlatAppearance.BorderColor = Color.FromArgb(60, 60, 90);
            btnOK.FlatAppearance.BorderSize = 1;
        }

        private void StyleBtn(Button btn, string text, Color color)
        {
            btn.Text = text;
            btn.BackColor = color;
            btn.ForeColor = Color.White;
            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 0;
            btn.Font = new Font("Segoe UI", 9.5f, FontStyle.Bold);
            btn.Cursor = Cursors.Hand;
        }


        private void FillReceipt()
        {

            lblInvoiceNo.Text = $"Invoice: #{_txnID:D4}  |  Cashier: {_cashier}  |  {DateTime.Now:MM/dd/yyyy h:mm tt}";


            lblReceiptCustomer.Text = $"Customer: {(string.IsNullOrWhiteSpace(_customer) ? "Walk-in Customer" : _customer)}  |  Payment: {_payment}";


            label4.Text = $"Change:  ₱ {_change:N2}";


            lblReceiptTotal.Text = $"Total:  ₱ {_total:N2}";


            rtbItems.Clear();
            foreach (var item in _items)
            {

                rtbItems.SelectionFont = new Font("Courier New", 9.5f, FontStyle.Bold);
                rtbItems.SelectionColor = Color.White;
                rtbItems.AppendText($"{item.Name} x{item.Quantity}\n");


                rtbItems.SelectionFont = new Font("Courier New", 9f);
                rtbItems.SelectionColor = Color.LightGray;
                rtbItems.AppendText($"  @ ₱{item.UnitPrice:N2}  =  ₱{item.Subtotal:N2}\n");
            }
        }


        private void btnPrintReceipt_Click(object sender, EventArgs e)
        {
            string d1 = "================================\n";
            string d2 = "--------------------------------\n";

            string r = d1;
            r += "         REVSHOP DB\n";
            r += "  Automotive Performance Parts\n";
            r += d1;
            r += $"  Invoice : TXN-{_txnID:D4}\n";
            r += $"  Cashier : {_cashier}\n";
            r += $"  Customer: {(string.IsNullOrWhiteSpace(_customer) ? "Walk-in" : _customer)}\n";
            r += $"  Date    : {DateTime.Now:MM/dd/yyyy h:mm tt}\n";
            r += d2;

            foreach (var item in _items)
            {
                r += $"  {item.Name} x{item.Quantity}\n";
                r += $"    ₱{item.UnitPrice:N2}  =  ₱{item.Subtotal:N2}\n";
            }

            r += d2;
            r += $"  TOTAL   : ₱{_total:N2}\n";
            r += $"  Payment : {_payment}\n";
            r += $"  Change  : ₱{_change:N2}\n";
            r += d1;
            r += "  Thank you for your purchase!\n";
            r += d1;

            var pd = new PrintDocument();
            pd.DocumentName = $"Receipt-TXN-{_txnID:D4}";
            pd.PrintPage += (s, pe) =>
            {
                var font = new Font("Courier New", 10f);
                float x = 40f;
                float y = 40f;
                float lineH = font.GetHeight(pe.Graphics);
                foreach (string ln in r.Split('\n'))
                {
                    pe.Graphics.DrawString(ln, font, Brushes.Black, x, y);
                    y += lineH;
                }
                font.Dispose();
                pe.HasMorePages = false;
            };

            using (var preview = new PrintPreviewDialog())
            {
                preview.Document = pd;
                preview.Width = 650;
                preview.Height = 800;
                preview.Text = $"Print Preview — TXN-{_txnID:D4}";
                preview.ShowDialog();
            }
        }


        private void btnOK_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}