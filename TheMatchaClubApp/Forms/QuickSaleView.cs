using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using TheMatchaClubApp.Models;

namespace TheMatchaClubApp.Forms
{
    public partial class QuickSaleView : UserControl
    {
        private static readonly List<ProductItem> Products = new()
        {
            new("p1", "Ceremonial Matcha", "MATCHA", 6.50m, 45),
            new("p2", "Matcha Latte", "MATCHA", 5.75m, 120),
            new("p3", "Iced Strawberry Matcha", "MATCHA", 7.25m, 58),
            new("p4", "Hojicha Latte", "TEA", 5.50m, 22),
            new("p5", "Sencha Green Tea", "TEA", 4.50m, 85),
            new("p6", "Matcha Mille Crepe", "SNACKS", 8.00m, 12),
            new("p7", "Mochi Trio", "SNACKS", 6.00m, 30),
            new("p8", "Matcha Croissant", "PASTRIES", 4.75m, 8),
            new("p9", "Matcha Whisk (Chasen)", "MERCH", 24.00m, 3),
        };

        private List<CartLine> _cart = new();
        private string _activeCategory = "All";

        public QuickSaleView()
        {
            SetStyle(
                ControlStyles.AllPaintingInWmPaint |
                ControlStyles.UserPaint |
                ControlStyles.OptimizedDoubleBuffer, true);
            DoubleBuffered = true;

            InitializeComponent();
            InitializeDesign();

            PopulateProducts("All");
        }

        private void PopulateProducts(string category)
        {
            _activeCategory = category;
            flpProducts.SuspendLayout();
            flpProducts.Controls.Clear();

            var filtered = category == "All"
                ? Products
                : Products.Where(p => p.Category.Equals(category, StringComparison.OrdinalIgnoreCase)).ToList();

            foreach (var product in filtered)
            {
                var card = new ProductCard
                {
                    Product = product,
                    Size = new Size(160, 190),
                    Margin = new Padding(8)
                };
                card.ProductClicked += (s, p) => AddToCart(p);
                flpProducts.Controls.Add(card);
            }
            flpProducts.ResumeLayout();
        }

        private void AddToCart(ProductItem product)
        {
            var existing = _cart.FirstOrDefault(c => c.Product.Id == product.Id);
            if (existing != null) existing.Qty++;
            else _cart.Add(new CartLine(product, 1));
            RefreshCartUI();
        }

        private void RefreshCartUI()
        {
            pnlCartItems.SuspendLayout();
            pnlCartItems.Controls.Clear();

            if (_cart.Count == 0)
            {
                var emptyPanel = new Panel { Dock = DockStyle.Fill, BackColor = Color.Transparent };
                emptyPanel.Paint += (s, e) =>
                {
                    var g = e.Graphics;
                    g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
                    g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;

                    using var brush = new SolidBrush(Color.FromArgb(180, 156, 163, 175));
                    using var font = new Font("Segoe UI", 10F);
                    string msg = "No items in cart";
                    var sz = g.MeasureString(msg, font);
                    g.DrawString(msg, font, brush,
                        (emptyPanel.Width - sz.Width) / 2,
                        (emptyPanel.Height - sz.Height) / 2 + 20);

                    // Cart icon
                    using var pen = new Pen(Color.FromArgb(120, 156, 163, 175), 2f);
                    int cx = emptyPanel.Width / 2;
                    int cy = emptyPanel.Height / 2 - 20;
                    g.DrawLine(pen, cx - 20, cy - 10, cx - 14, cy - 10);
                    g.DrawLine(pen, cx - 14, cy - 10, cx - 10, cy + 10);
                    g.DrawLine(pen, cx - 10, cy + 10, cx + 14, cy + 10);
                    g.DrawLine(pen, cx + 14, cy + 10, cx + 18, cy - 6);
                    g.FillEllipse(brush, cx - 10, cy + 14, 5, 5);
                    g.FillEllipse(brush, cx + 8, cy + 14, 5, 5);
                };
                pnlCartItems.Controls.Add(emptyPanel);
                btnCompleteSale.Enabled = false;
                btnCompleteSale.FillColor = ColorTranslator.FromHtml("#F3F4F6");
                btnCompleteSale.ForeColor = ColorTranslator.FromHtml("#D1D5DB");
                btnCompleteSale.Text = "$ Complete Sale (Cash)";
            }
            else
            {
                int y = 4;
                foreach (var line in _cart)
                {
                    var linePanel = new Panel
                    {
                        Location = new Point(0, y),
                        Size = new Size(pnlCartItems.Width - 16, 44),
                        BackColor = Color.Transparent,
                        Anchor = AnchorStyles.Left | AnchorStyles.Right | AnchorStyles.Top
                    };

                    var lblQty = new Label
                    {
                        Text = $"x{line.Qty}",
                        Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                        ForeColor = ColorTranslator.FromHtml("#111827"),
                        Location = new Point(8, 4),
                        Size = new Size(28, 20),
                        BackColor = Color.Transparent
                    };

                    var lblItemName = new Label
                    {
                        Text = line.Product.Name,
                        Font = new Font("Segoe UI", 9F),
                        ForeColor = ColorTranslator.FromHtml("#374151"),
                        Location = new Point(40, 4),
                        Size = new Size(140, 20),
                        BackColor = Color.Transparent
                    };

                    var lblUnitPrice = new Label
                    {
                        Text = $"@ {line.Product.Price:C2}",
                        Font = new Font("Segoe UI", 8F),
                        ForeColor = ColorTranslator.FromHtml("#9CA3AF"),
                        Location = new Point(40, 24),
                        Size = new Size(100, 16),
                        BackColor = Color.Transparent
                    };

                    var lblLineTotal = new Label
                    {
                        Text = line.Total.ToString("C2"),
                        Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold),
                        ForeColor = ColorTranslator.FromHtml("#111827"),
                        TextAlign = ContentAlignment.MiddleRight,
                        Dock = DockStyle.Right,
                        Size = new Size(70, 44),
                        BackColor = Color.Transparent
                    };

                    linePanel.Controls.Add(lblQty);
                    linePanel.Controls.Add(lblItemName);
                    linePanel.Controls.Add(lblUnitPrice);
                    linePanel.Controls.Add(lblLineTotal);
                    pnlCartItems.Controls.Add(linePanel);

                    y += 52;
                }

                btnCompleteSale.Enabled = true;
                btnCompleteSale.FillColor = ColorTranslator.FromHtml("#98D88A");
                btnCompleteSale.ForeColor = Color.White;
            }

            // Update totals
            decimal subtotal = _cart.Sum(c => c.Total);
            decimal tax = subtotal * 0.08m;
            decimal total = subtotal + tax;

            lblSubtotalValue.Text = subtotal.ToString("C2");
            lblTaxValue.Text = tax.ToString("C2");
            lblTotalValue.Text = total.ToString("C2");
            btnCompleteSale.Text = $"$ Complete Sale (Cash)";

            pnlCartItems.ResumeLayout();
        }

        private void CategoryFilter_Click(object? sender, EventArgs e)
        {
            if (sender is Guna.UI2.WinForms.Guna2Button btn)
            {
                PopulateProducts(btn.Tag?.ToString() ?? "All");
                UpdateCategoryPills();
            }
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing) components?.Dispose();
            base.Dispose(disposing);
        }
    }
}
