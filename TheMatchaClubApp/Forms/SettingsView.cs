using System;
using System.Drawing;
using System.Windows.Forms;

namespace TheMatchaClubApp.Forms
{
    public partial class SettingsView : UserControl
    {
        private string _activeTab = "Store Profile";
        private Guna.UI2.WinForms.Guna2Button[] _tabButtons = Array.Empty<Guna.UI2.WinForms.Guna2Button>();

        public SettingsView()
        {
            SetStyle(
                ControlStyles.AllPaintingInWmPaint |
                ControlStyles.UserPaint |
                ControlStyles.OptimizedDoubleBuffer, true);
            DoubleBuffered = true;

            InitializeComponent();
            InitializeDesign();
            ShowTab("Store Profile");
        }

        private void TabBtn_Click(object? sender, EventArgs e)
        {
            if (sender is Guna.UI2.WinForms.Guna2Button btn)
            {
                ShowTab(btn.Text.Trim());
            }
        }

        private void ShowTab(string tabName)
        {
            _activeTab = tabName;
            pnlStoreProfile.Visible = tabName == "Store Profile";
            pnlPlaceholder.Visible = tabName != "Store Profile";
            if (tabName != "Store Profile")
                lblPlaceholderText.Text = $"{tabName} configuration panel loading...";
            UpdateTabStyles();
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing) components?.Dispose();
            base.Dispose(disposing);
        }
    }
}
