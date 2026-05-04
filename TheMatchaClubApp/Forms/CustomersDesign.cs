using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Text;
using System.Windows.Forms;

namespace TheMatchaClubApp.Forms
{
    public partial class CustomersView
    {
        private static readonly Color CBgColor = ColorTranslator.FromHtml("#FAFAFA");
        private static readonly Color CCardBg = Color.White;
        private static readonly Color CBorderLight = ColorTranslator.FromHtml("#E5E7EB");
        private static readonly Color CHeaderBg = ColorTranslator.FromHtml("#F9FAFB");
        private static readonly Color CTextPrimary = ColorTranslator.FromHtml("#111827");
        private static readonly Color CTextSecondary = ColorTranslator.FromHtml("#6B7280");
        private static readonly Color CTextMuted = ColorTranslator.FromHtml("#9CA3AF");
        private static readonly Color CTextBody = ColorTranslator.FromHtml("#374151");
        private static readonly Color CGreen = ColorTranslator.FromHtml("#52B743");
        private static readonly Color CGreenBg = ColorTranslator.FromHtml("#F2FAEF");

        private void InitializeDesign()
        {
            this.BackColor = CBgColor;
            this.Dock = DockStyle.Fill;

            // Top header
            pnlTopHeader.BackColor = CCardBg;
            pnlTopHeader.Paint += (s, e) =>
            {
                using var pen = new Pen(CBorderLight, 1);
                e.Graphics.DrawLine(pen, 0, pnlTopHeader.Height - 1, pnlTopHeader.Width, pnlTopHeader.Height - 1);
            };

            lblChevron.Font = new Font("Segoe UI", 8F);
            lblChevron.ForeColor = CTextMuted;
            lblChevron.BackColor = Color.Transparent;

            lblViewName.Font = new Font("Segoe UI Semibold", 11F, FontStyle.Bold);
            lblViewName.ForeColor = CTextPrimary;
            lblViewName.BackColor = Color.Transparent;

            btnAddCustomer.FillColor = CGreen;
            btnAddCustomer.HoverState.FillColor = ColorTranslator.FromHtml("#46A037");
            btnAddCustomer.ForeColor = Color.White;
            btnAddCustomer.BorderRadius = 8;
            btnAddCustomer.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold);
            btnAddCustomer.BorderThickness = 0;

            // Table — owner-draw
            pnlTable.BackColor = CCardBg;
            pnlTable.Paint += PnlTable_Paint;
            pnlTable.MouseMove += PnlTable_MouseMove;
            pnlTable.MouseLeave += (s, e) => { _hoverRow = -1; pnlTable.Invalidate(); };
        }

        private void PnlTable_MouseMove(object? sender, MouseEventArgs e)
        {
            int headerH = 40;
            int rowH = 56;
            int newHover = e.Y >= headerH ? (e.Y - headerH) / rowH : -1;
            if (newHover != _hoverRow) { _hoverRow = newHover; pnlTable.Invalidate(); }
        }

        private void PnlTable_Paint(object? sender, PaintEventArgs e)
        {
            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TextRenderingHint = TextRenderingHint.ClearTypeGridFit;

            int w = pnlTable.Width;
            int headerH = 40;
            int rowH = 56;

            string[] headers = { "CUSTOMER NAME", "CONTACT INFO", "TOTAL ORDERS", "LIFETIME VALUE", "LAST VISIT" };
            int[] colW = { 180, 240, 100, 120, 140 };

            // Adjust last col
            int usedW = 0;
            for (int i = 0; i < colW.Length - 1; i++) usedW += colW[i];
            colW[^1] = Math.Max(100, w - usedW - 32);

            // Header
            using var headerBrush = new SolidBrush(CHeaderBg);
            g.FillRectangle(headerBrush, 0, 0, w, headerH);
            using var borderPen = new Pen(CBorderLight, 1);
            g.DrawLine(borderPen, 0, headerH - 1, w, headerH - 1);

            using var hFont = new Font("Segoe UI", 8F, FontStyle.Bold);
            using var hBrush = new SolidBrush(CTextMuted);
            int hx = 16;
            for (int i = 0; i < headers.Length; i++)
            {
                g.DrawString(headers[i], hFont, hBrush, hx, (headerH - 16) / 2);
                hx += colW[i];
            }

            // Rows
            using var nameFont = new Font("Segoe UI Semibold", 9F, FontStyle.Bold);
            using var bodyFont = new Font("Segoe UI", 8F);
            using var subFont = new Font("Segoe UI", 7.5F);
            using var textPrimBrush = new SolidBrush(CTextPrimary);
            using var textBodyBrush = new SolidBrush(CTextBody);
            using var textGrayBrush = new SolidBrush(CTextSecondary);
            using var greenBrush = new SolidBrush(CGreen);
            using var greenBgBrush = new SolidBrush(CGreenBg);
            using var hoverBrush = new SolidBrush(CHeaderBg);

            for (int r = 0; r < Customers.Count; r++)
            {
                var cust = Customers[r];
                int ry = headerH + r * rowH;

                if (r == _hoverRow)
                    g.FillRectangle(hoverBrush, 0, ry, w, rowH);

                g.DrawLine(borderPen, 0, ry + rowH - 1, w, ry + rowH - 1);

                int rx = 16;
                int textY = ry + (rowH - 18) / 2;

                // Avatar circle
                g.FillEllipse(greenBgBrush, rx, ry + 14, 28, 28);
                string initial = cust.Name[..1];
                using var initFont = new Font("Segoe UI", 10F, FontStyle.Bold);
                var isz = g.MeasureString(initial, initFont);
                g.DrawString(initial, initFont, greenBrush,
                    rx + (28 - isz.Width) / 2, ry + 14 + (28 - isz.Height) / 2);

                // Name
                g.DrawString(cust.Name, nameFont, textPrimBrush, rx + 36, textY);
                rx += colW[0];

                // Contact
                g.DrawString(cust.Email, bodyFont, textBodyBrush, rx, ry + 12);
                g.DrawString(cust.Phone, subFont, textGrayBrush, rx, ry + 30);
                rx += colW[1];

                // Total Orders
                g.DrawString(cust.TotalOrders.ToString(), bodyFont, textBodyBrush, rx, textY);
                rx += colW[2];

                // Lifetime Value
                g.DrawString(cust.LifetimeValue.ToString("C2"), nameFont, greenBrush, rx, textY);
                rx += colW[3];

                // Last Visit
                g.DrawString(cust.LastVisit, bodyFont, textGrayBrush, rx, textY);
            }
        }
    }
}
