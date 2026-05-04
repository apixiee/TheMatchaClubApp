using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace TheMatchaClubApp.Forms
{
    public partial class DashboardView : UserControl
    {
        // ════════════════════════════════════════════════════════════════
        //  PUBLIC DATA PROPERTIES — MainShell pushes data via these
        // ════════════════════════════════════════════════════════════════

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        [Browsable(false)]
        public string TotalSales
        {
            get => lblCard1Value.Text;
            set => lblCard1Value.Text = value;
        }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        [Browsable(false)]
        public string OrderCount
        {
            get => lblCard2Value.Text;
            set => lblCard2Value.Text = value;
        }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        [Browsable(false)]
        public string AverageOrderValue
        {
            get => lblCard3Value.Text;
            set => lblCard3Value.Text = value;
        }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        [Browsable(false)]
        public string CashOnHand
        {
            get => lblCard4Value.Text;
            set => lblCard4Value.Text = value;
        }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
        [Category("Design")]
        [Description("The main chart panel placeholder.")]
        public Guna.UI2.WinForms.Guna2Panel PnlChart
        {
            get => pnlChart;
        }

        // ════════════════════════════════════════════════════════════════
        //  EVENTS
        // ════════════════════════════════════════════════════════════════

        /// <summary>Raised when the user clicks "+ New Order".</summary>
        public event EventHandler? NewOrderClicked;

        // ════════════════════════════════════════════════════════════════
        //  CONSTRUCTOR
        // ════════════════════════════════════════════════════════════════
        public DashboardView()
        {
            SetStyle(
                ControlStyles.AllPaintingInWmPaint |
                ControlStyles.UserPaint |
                ControlStyles.OptimizedDoubleBuffer,
                true);
            DoubleBuffered = true;

            InitializeComponent();
            InitializeDesign();

            // Wire New Order click → public event

        }
    }
}
