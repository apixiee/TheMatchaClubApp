using System;
using System.Drawing;
using System.Windows.Forms;

namespace TheMatchaClubApp.Forms
{
    public partial class MainShell : Form
    {
        // ── Lazy-initialized views ─────────────────────────────────
        private DashboardView? _dashboard;
        private QuickSaleView? _quickSale;
        private OrdersView? _orders;
        private ItemsView? _items;
        private CustomersView? _customers;
        private ReportsView? _reports;
        private SettingsView? _settings;

        public MainShell()
        {
            SetStyle(
                ControlStyles.AllPaintingInWmPaint |
                ControlStyles.UserPaint |
                ControlStyles.OptimizedDoubleBuffer, true);
            DoubleBuffered = true;

            InitializeComponent();
            InitializeDesign();

            // Default: show Dashboard on launch
            NavDashboard_Click(this, EventArgs.Empty);
        }

        // ────────────────────────────────────────────────────────────
        //  VIEW SWITCHING
        // ────────────────────────────────────────────────────────────
        public void ShowView(UserControl view)
        {
            pnlContent.SuspendLayout();
            foreach (Control c in pnlContent.Controls)
                c.Visible = false;

            if (!pnlContent.Controls.Contains(view))
            {
                view.Dock = DockStyle.Fill;
                pnlContent.Controls.Add(view);
            }
            view.Visible = true;
            view.BringToFront();
            pnlContent.ResumeLayout();
        }

        // ────────────────────────────────────────────────────────────
        //  NAV ACTIVE STATE
        // ────────────────────────────────────────────────────────────
        private void SetActiveNav(NavItem activeItem)
        {
            foreach (var item in _navItems)
                item.SetActive(item == activeItem);
        }

        // ────────────────────────────────────────────────────────────
        //  NAV CLICK HANDLERS
        // ────────────────────────────────────────────────────────────
        private void NavDashboard_Click(object? s, EventArgs e)
        {
            SetActiveNav(navDashboard);
            _dashboard ??= new DashboardView();
            ShowView(_dashboard);
        }

        private void NavQuickSale_Click(object? s, EventArgs e)
        {
            SetActiveNav(navQuickSale);
            _quickSale ??= new QuickSaleView();
            ShowView(_quickSale);
        }

        private void NavOrders_Click(object? s, EventArgs e)
        {
            SetActiveNav(navOrders);
            _orders ??= new OrdersView();
            ShowView(_orders);
        }

        private void NavItems_Click(object? s, EventArgs e)
        {
            SetActiveNav(navItems);
            _items ??= new ItemsView();
            ShowView(_items);
        }

        private void NavCustomers_Click(object? s, EventArgs e)
        {
            SetActiveNav(navCustomers);
            _customers ??= new CustomersView();
            ShowView(_customers);
        }

        private void NavReports_Click(object? s, EventArgs e)
        {
            SetActiveNav(navReports);
            _reports ??= new ReportsView();
            ShowView(_reports);
        }

        private void NavSettings_Click(object? s, EventArgs e)
        {
            SetActiveNav(navSettings);
            _settings ??= new SettingsView();
            ShowView(_settings);
        }

        // ────────────────────────────────────────────────────────────
        //  SETUP WIZARD
        // ────────────────────────────────────────────────────────────
        public void ShowSetupWizard()
        {
            using var wizard = new SetupWizardForm();
            wizard.ShowDialog(this);
        }
    }
}
