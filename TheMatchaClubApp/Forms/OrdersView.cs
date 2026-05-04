using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using TheMatchaClubApp.Models;

namespace TheMatchaClubApp.Forms
{
    public partial class OrdersView : UserControl
    {
        private static readonly List<MockOrder> Orders = new()
        {
            new("ORD-8821","14:23:45","2024-05-20","Alex Johnson","2x Iced Matcha Latte, 1x Avocado T...","Dine-in",25.00m),
            new("ORD-8822","14:30:12","2024-05-20","Sarah Miller","1x Hojicha Tea, 1x Matcha Brownie","Takeaway",9.50m),
            new("ORD-8823","14:45:00","2024-05-20","Michael Chen","3x Matcha Soft Serve","Dine-in",16.50m),
            new("ORD-8824","15:02:33","2024-05-20","Emily Davis","1x Ceremonial Matcha, 1x Salmon B...","Takeaway",18.50m),
            new("ORD-8825","15:15:10","2024-05-20","Walk-in Customer","1x Flat White, 2x Lemon Matcha Cal...","Dine-in",14.50m),
            new("ORD-8826","15:40:00","2024-05-20","David Wilson","1x Matcha Latte (Large), 1x Tuna Sa...","Takeaway",16.00m),
        };

        public OrdersView()
        {
            SetStyle(
                ControlStyles.AllPaintingInWmPaint |
                ControlStyles.UserPaint |
                ControlStyles.OptimizedDoubleBuffer, true);
            DoubleBuffered = true;

            InitializeComponent();
            InitializeDesign();

            orderTable.Orders = Orders;
            orderTable.OrderSelected += OrderTable_OrderSelected;

            if (Orders.Count > 0)
                UpdateReceipt(Orders[0]);
        }

        private void OrderTable_OrderSelected(object? sender, MockOrder order)
        {
            UpdateReceipt(order);
        }

        private void UpdateReceipt(MockOrder order)
        {
            lblReceiptOrderId.Text = order.OrderNo;
            lblReceiptDate.Text = $"{order.Date} {order.Time}";
            lblReceiptCustomer.Text = order.Customer;
            lblReceiptItems.Text = order.ItemsSummary;
            lblReceiptTotal.Text = order.Total.ToString("C2");
            decimal tax = order.Total * 0.08m;
            decimal subtotal = order.Total - tax;
            lblReceiptSubtotal.Text = subtotal.ToString("C2");
            lblReceiptTax.Text = tax.ToString("C2");
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing) components?.Dispose();
            base.Dispose(disposing);
        }
    }
}
