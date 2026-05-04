using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using Guna.UI2.WinForms;

namespace TheMatchaClubApp.Forms
{
    public partial class ItemsView
    {
        private static readonly Color IBgColor = ColorTranslator.FromHtml("#FAFAFA");
        private static readonly Color ICardBg = Color.White;
        private static readonly Color IBorderLight = ColorTranslator.FromHtml("#E5E7EB");
        private static readonly Color ITextPrimary = ColorTranslator.FromHtml("#111827");
        private static readonly Color ITextSecondary = ColorTranslator.FromHtml("#6B7280");
        private static readonly Color ITextMuted = ColorTranslator.FromHtml("#9CA3AF");
        private static readonly Color IGreen = ColorTranslator.FromHtml("#52B743");
        private static readonly Color IGreenBg = ColorTranslator.FromHtml("#F2FAEF");
        private static readonly Color IGreenBorder = ColorTranslator.FromHtml("#E2F3DD");

        private Guna2Button[] _catButtons = Array.Empty<Guna2Button>();

        private void InitializeDesign()
        {
            this.BackColor = IBgColor;
            this.Dock = DockStyle.Fill;

            // Sidebar
            pnlSidebar.BackColor = Color.Transparent;
            pnlSidebar.FillColor = ICardBg;
            pnlSidebar.BorderThickness = 0;
            pnlSidebar.ShadowDecoration.Enabled = false;
            pnlSidebar.Paint += (s, e) =>
            {
                using var pen = new Pen(IBorderLight, 1);
                e.Graphics.DrawLine(pen, pnlSidebar.Width - 1, 0, pnlSidebar.Width - 1, pnlSidebar.Height);
            };

            lblCategoriesHeader.Font = new Font("Segoe UI", 8F, FontStyle.Bold);
            lblCategoriesHeader.ForeColor = ITextMuted;
            lblCategoriesHeader.BackColor = Color.Transparent;

            // Category buttons
            string[] cats = { "All Items", "Matcha Drinks", "Lattes & Coffees", "Traditional Teas", "Pastries", "Merchandise" };
            _catButtons = new Guna2Button[cats.Length];
            for (int i = 0; i < cats.Length; i++)
            {
                var btn = new Guna2Button
                {
                    Text = cats[i],
                    Size = new Size(220, 36),
                    Margin = new Padding(0, 2, 0, 2),
                    BorderRadius = 8,
                    Font = new Font("Segoe UI", 9F),
                    Cursor = Cursors.Hand,
                    TextAlign = HorizontalAlignment.Left,
                    BorderThickness = 1
                };
                btn.Click += CategoryBtn_Click;
                _catButtons[i] = btn;
                flpCategoryButtons.Controls.Add(btn);
            }
            UpdateCategoryButtons();

            // Quick stats
            pnlQuickStats.BackColor = Color.Transparent;
            pnlQuickStats.FillColor = IGreenBg;
            pnlQuickStats.BorderColor = IGreenBorder;
            pnlQuickStats.BorderThickness = 1;
            pnlQuickStats.BorderRadius = 12;
            pnlQuickStats.ShadowDecoration.Enabled = false;

            lblQuickStatsHeader.Font = new Font("Segoe UI", 8F, FontStyle.Bold);
            lblQuickStatsHeader.ForeColor = IGreen;
            lblQuickStatsHeader.BackColor = Color.Transparent;

            lblRevenue.Font = new Font("Segoe UI", 7F, FontStyle.Bold);
            lblRevenue.ForeColor = ITextMuted;
            lblRevenue.BackColor = Color.Transparent;
            lblRevenueValue.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblRevenueValue.ForeColor = ITextPrimary;
            lblRevenueValue.BackColor = Color.Transparent;

            lblStockVol.Font = new Font("Segoe UI", 7F, FontStyle.Bold);
            lblStockVol.ForeColor = ITextMuted;
            lblStockVol.BackColor = Color.Transparent;
            lblStockVolValue.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblStockVolValue.ForeColor = ITextPrimary;
            lblStockVolValue.BackColor = Color.Transparent;

            // Right area
            pnlRightArea.BackColor = IBgColor;

            // Sub header buttons
            StyleSmallBtn(btnImportCsv);
            StyleSmallBtn(btnExportList);
            StyleSmallBtn(btnBulkImages);

            pnlSubHeader.BackColor = ICardBg;
            pnlSubHeader.Paint += (s, e) =>
            {
                using var pen = new Pen(IBorderLight, 1);
                e.Graphics.DrawLine(pen, 0, pnlSubHeader.Height - 1, pnlSubHeader.Width, pnlSubHeader.Height - 1);
            };

            lblLowStock.Font = new Font("Segoe UI", 8F, FontStyle.Bold);
            lblLowStock.ForeColor = ColorTranslator.FromHtml("#EF4444");
            lblLowStock.BackColor = Color.Transparent;

            lblTotalItems.Font = new Font("Segoe UI", 8F);
            lblTotalItems.ForeColor = ITextSecondary;
            lblTotalItems.BackColor = Color.Transparent;

            lblItemCount.Font = new Font("Segoe UI Semibold", 11F, FontStyle.Bold);
            lblItemCount.ForeColor = ITextPrimary;
            lblItemCount.BackColor = IBgColor;

            flpItems.BackColor = IBgColor;
        }

        private void StyleSmallBtn(Guna2Button btn)
        {
            btn.FillColor = ICardBg;
            btn.ForeColor = ITextSecondary;
            btn.BorderColor = IBorderLight;
            btn.BorderRadius = 6;
            btn.BorderThickness = 1;
            btn.Font = new Font("Segoe UI", 8F);
            btn.HoverState.FillColor = Color.FromArgb(249, 250, 251);
        }

        private void UpdateCategoryButtons()
        {
            foreach (var btn in _catButtons)
            {
                bool active = btn.Text == _activeCategory;
                if (active)
                {
                    btn.FillColor = IGreen;
                    btn.ForeColor = Color.White;
                    btn.BorderColor = IGreen;
                    btn.BorderThickness = 0;
                }
                else
                {
                    btn.FillColor = ICardBg;
                    btn.ForeColor = ITextSecondary;
                    btn.BorderColor = IBorderLight;
                    btn.BorderThickness = 1;
                }
            }
        }
    }
}
