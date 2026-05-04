using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using TheMatchaClubApp.Models;

namespace TheMatchaClubApp.Forms
{
    public partial class ItemsView : UserControl
    {
        private static readonly List<ProductItem> AllItems = new()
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

        private string _activeCategory = "All Items";

        public ItemsView()
        {
            SetStyle(
                ControlStyles.AllPaintingInWmPaint |
                ControlStyles.UserPaint |
                ControlStyles.OptimizedDoubleBuffer, true);
            DoubleBuffered = true;

            InitializeComponent();
            InitializeDesign();
            PopulateItems("All Items");
        }

        private void PopulateItems(string category)
        {
            _activeCategory = category;
            flpItems.SuspendLayout();
            flpItems.Controls.Clear();

            var filtered = category == "All Items"
                ? AllItems
                : AllItems.Where(p => p.Category.Equals(
                    category.Replace("Matcha Drinks", "MATCHA")
                            .Replace("Traditional Teas", "TEA")
                            .Replace("Lattes & Coffees", "TEA")
                            .Replace("Pastries", "PASTRIES")
                            .Replace("Merchandise", "MERCH"),
                    StringComparison.OrdinalIgnoreCase)).ToList();

            foreach (var item in filtered)
            {
                var card = new InventoryCard
                {
                    Product = item,
                    Size = new Size(196, 290),
                    Margin = new Padding(8)
                };
                flpItems.Controls.Add(card);
            }

            lblItemCount.Text = $"All Items ({filtered.Count})";
            int lowStockCount = filtered.Count(p => p.Stock < 10);
            lblLowStock.Text = lowStockCount > 0 ? $"⚠ {lowStockCount} Low Stock Items" : "";
            lblTotalItems.Text = $"Total: {AllItems.Count} Items";

            flpItems.ResumeLayout();
            UpdateCategoryButtons();
        }

        private void CategoryBtn_Click(object? sender, EventArgs e)
        {
            if (sender is Guna.UI2.WinForms.Guna2Button btn)
            {
                PopulateItems(btn.Text);
            }
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing) components?.Dispose();
            base.Dispose(disposing);
        }
    }
}
