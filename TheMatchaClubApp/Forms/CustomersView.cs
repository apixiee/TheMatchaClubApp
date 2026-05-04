using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using TheMatchaClubApp.Models;

namespace TheMatchaClubApp.Forms
{
    public partial class CustomersView : UserControl
    {
        private static readonly List<MockCustomer> Customers = new()
        {
            new("Alex Johnson", "alex.j@example.com", "+1(555)012-3456", 24, 345.50m, "Today, 2:23 PM"),
            new("Sarah Miller", "sarah.m@example.com", "+1(555)987-6543", 12, 180.25m, "Today, 2:30 PM"),
            new("Michael Chen", "m.chen@example.com", "+1(555)456-7890", 45, 890.00m, "Today, 2:45 PM"),
            new("Emily Davis", "emily.d@example.com", "+1(555)234-5678", 8, 112.00m, "Today, 3:02 PM"),
            new("David Wilson", "david.w@example.com", "+1(555)345-6789", 3, 45.50m, "Today, 3:40 PM"),
        };

        private int _hoverRow = -1;

        public CustomersView()
        {
            SetStyle(
                ControlStyles.AllPaintingInWmPaint |
                ControlStyles.UserPaint |
                ControlStyles.OptimizedDoubleBuffer |
                ControlStyles.ResizeRedraw, true);
            DoubleBuffered = true;

            InitializeComponent();
            InitializeDesign();
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing) components?.Dispose();
            base.Dispose(disposing);
        }
    }
}
