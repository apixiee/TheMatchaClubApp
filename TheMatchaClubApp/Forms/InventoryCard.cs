using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using TheMatchaClubApp.Models;

namespace TheMatchaClubApp.Forms
{
    public partial class InventoryCard : UserControl
    {
        private ProductItem? _product;

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        [Browsable(false)]
        public ProductItem? Product
        {
            get => _product;
            set
            {
                _product = value;
                if (value != null) BindData();
            }
        }

        public event EventHandler? EditClicked;
        public event EventHandler? DeleteClicked;

        public InventoryCard()
        {
            SetStyle(
                ControlStyles.AllPaintingInWmPaint |
                ControlStyles.UserPaint |
                ControlStyles.OptimizedDoubleBuffer, true);
            DoubleBuffered = true;

            InitializeComponent();
            InitializeDesign();
        }

        private void BindData()
        {
            if (_product == null) return;
            lblProductId.Text = _product.Id.ToUpper();
            lblPrice.Text = _product.Price.ToString("C2");
            lblName.Text = _product.Name;
            lblStock.Text = $"{_product.Stock} units";
            barStock.Value = Math.Min(100, _product.Stock);

            bool lowStock = _product.Stock < 10;
            lblStockStatus.Text = lowStock ? "LOW STOCK" : "IN STOCK";
            lblStockStatus.ForeColor = lowStock ? Color.White : Color.White;
            pnlStockBadge.FillColor = lowStock
                ? ColorTranslator.FromHtml("#EF4444")
                : ColorTranslator.FromHtml("#52B743");
            barStock.FillColor = lowStock
                ? ColorTranslator.FromHtml("#EF4444")
                : ColorTranslator.FromHtml("#52B743");
            lblStock.ForeColor = lowStock
                ? ColorTranslator.FromHtml("#EF4444")
                : ColorTranslator.FromHtml("#6B7280");
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing) components?.Dispose();
            base.Dispose(disposing);
        }
    }
}
