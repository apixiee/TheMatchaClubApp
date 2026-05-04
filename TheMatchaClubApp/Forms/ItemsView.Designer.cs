namespace TheMatchaClubApp.Forms
{
    partial class ItemsView
    {
        private System.ComponentModel.IContainer? components = null;

        private void InitializeComponent()
        {
            pnlSidebar = new Guna.UI2.WinForms.Guna2Panel();
            lblCategoriesHeader = new System.Windows.Forms.Label();
            flpCategoryButtons = new System.Windows.Forms.FlowLayoutPanel();
            pnlQuickStats = new Guna.UI2.WinForms.Guna2Panel();
            lblQuickStatsHeader = new System.Windows.Forms.Label();
            lblRevenue = new System.Windows.Forms.Label();
            lblRevenueValue = new System.Windows.Forms.Label();
            lblStockVol = new System.Windows.Forms.Label();
            lblStockVolValue = new System.Windows.Forms.Label();

            pnlRightArea = new System.Windows.Forms.Panel();
            pnlSubHeader = new System.Windows.Forms.Panel();
            btnImportCsv = new Guna.UI2.WinForms.Guna2Button();
            btnExportList = new Guna.UI2.WinForms.Guna2Button();
            btnBulkImages = new Guna.UI2.WinForms.Guna2Button();
            lblLowStock = new System.Windows.Forms.Label();
            lblTotalItems = new System.Windows.Forms.Label();
            lblItemCount = new System.Windows.Forms.Label();
            flpItems = new System.Windows.Forms.FlowLayoutPanel();

            SuspendLayout();

            // pnlSidebar
            pnlSidebar.Controls.Add(flpCategoryButtons);
            pnlSidebar.Controls.Add(lblCategoriesHeader);
            pnlSidebar.Controls.Add(pnlQuickStats);
            pnlSidebar.Dock = System.Windows.Forms.DockStyle.Left;
            pnlSidebar.Size = new System.Drawing.Size(256, 600);

            lblCategoriesHeader.Location = new System.Drawing.Point(16, 16);
            lblCategoriesHeader.Size = new System.Drawing.Size(200, 18);
            lblCategoriesHeader.Text = "CATEGORIES";

            flpCategoryButtons.Location = new System.Drawing.Point(12, 42);
            flpCategoryButtons.Size = new System.Drawing.Size(232, 270);
            flpCategoryButtons.FlowDirection = System.Windows.Forms.FlowDirection.TopDown;
            flpCategoryButtons.WrapContents = false;
            flpCategoryButtons.Padding = new System.Windows.Forms.Padding(4);

            // Quick stats
            pnlQuickStats.Location = new System.Drawing.Point(12, 320);
            pnlQuickStats.Size = new System.Drawing.Size(232, 180);

            lblQuickStatsHeader.Location = new System.Drawing.Point(12, 12);
            lblQuickStatsHeader.Size = new System.Drawing.Size(200, 18);
            lblQuickStatsHeader.Text = "QUICK STATS";
            pnlQuickStats.Controls.Add(lblQuickStatsHeader);

            lblRevenue.Location = new System.Drawing.Point(12, 42);
            lblRevenue.Size = new System.Drawing.Size(100, 16);
            lblRevenue.Text = "REVENUE";
            pnlQuickStats.Controls.Add(lblRevenue);

            lblRevenueValue.Location = new System.Drawing.Point(12, 60);
            lblRevenueValue.Size = new System.Drawing.Size(100, 22);
            lblRevenueValue.Text = "$12.4k";
            pnlQuickStats.Controls.Add(lblRevenueValue);

            lblStockVol.Location = new System.Drawing.Point(120, 42);
            lblStockVol.Size = new System.Drawing.Size(100, 16);
            lblStockVol.Text = "STOCK VOL.";
            pnlQuickStats.Controls.Add(lblStockVol);

            lblStockVolValue.Location = new System.Drawing.Point(120, 60);
            lblStockVolValue.Size = new System.Drawing.Size(100, 22);
            lblStockVolValue.Text = "4.2k";
            pnlQuickStats.Controls.Add(lblStockVolValue);

            // pnlRightArea
            pnlRightArea.Controls.Add(flpItems);
            pnlRightArea.Controls.Add(lblItemCount);
            pnlRightArea.Controls.Add(pnlSubHeader);
            pnlRightArea.Dock = System.Windows.Forms.DockStyle.Fill;

            // Sub header
            pnlSubHeader.Controls.Add(btnImportCsv);
            pnlSubHeader.Controls.Add(btnExportList);
            pnlSubHeader.Controls.Add(btnBulkImages);
            pnlSubHeader.Controls.Add(lblLowStock);
            pnlSubHeader.Controls.Add(lblTotalItems);
            pnlSubHeader.Dock = System.Windows.Forms.DockStyle.Top;
            pnlSubHeader.Size = new System.Drawing.Size(748, 48);

            btnImportCsv.Location = new System.Drawing.Point(16, 10);
            btnImportCsv.Size = new System.Drawing.Size(90, 28);
            btnImportCsv.Text = "Import CSV";

            btnExportList.Location = new System.Drawing.Point(112, 10);
            btnExportList.Size = new System.Drawing.Size(90, 28);
            btnExportList.Text = "Export List";

            btnBulkImages.Location = new System.Drawing.Point(208, 10);
            btnBulkImages.Size = new System.Drawing.Size(100, 28);
            btnBulkImages.Text = "Bulk Images";

            lblLowStock.Location = new System.Drawing.Point(450, 14);
            lblLowStock.Size = new System.Drawing.Size(140, 20);
            lblLowStock.Text = "\u26A0 2 Low Stock Items";
            lblLowStock.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;

            lblTotalItems.Location = new System.Drawing.Point(610, 14);
            lblTotalItems.Size = new System.Drawing.Size(120, 20);
            lblTotalItems.Text = "Total: 124 Items";
            lblTotalItems.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;

            // Item count title
            lblItemCount.Location = new System.Drawing.Point(16, 52);
            lblItemCount.Size = new System.Drawing.Size(200, 28);
            lblItemCount.Text = "All Items (9)";
            lblItemCount.Dock = System.Windows.Forms.DockStyle.Top;
            lblItemCount.Padding = new System.Windows.Forms.Padding(16, 4, 0, 4);

            // Items flow
            flpItems.Dock = System.Windows.Forms.DockStyle.Fill;
            flpItems.WrapContents = true;
            flpItems.AutoScroll = true;
            flpItems.Padding = new System.Windows.Forms.Padding(8);

            // ItemsView
            AutoScaleDimensions = new System.Drawing.SizeF(8F, 20F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            Controls.Add(pnlRightArea);
            Controls.Add(pnlSidebar);
            Name = "ItemsView";
            Size = new System.Drawing.Size(1004, 600);
            ResumeLayout(false);
        }

        private Guna.UI2.WinForms.Guna2Panel pnlSidebar;
        private System.Windows.Forms.Label lblCategoriesHeader;
        private System.Windows.Forms.FlowLayoutPanel flpCategoryButtons;
        private Guna.UI2.WinForms.Guna2Panel pnlQuickStats;
        private System.Windows.Forms.Label lblQuickStatsHeader;
        private System.Windows.Forms.Label lblRevenue;
        private System.Windows.Forms.Label lblRevenueValue;
        private System.Windows.Forms.Label lblStockVol;
        private System.Windows.Forms.Label lblStockVolValue;
        private System.Windows.Forms.Panel pnlRightArea;
        private System.Windows.Forms.Panel pnlSubHeader;
        private Guna.UI2.WinForms.Guna2Button btnImportCsv;
        private Guna.UI2.WinForms.Guna2Button btnExportList;
        private Guna.UI2.WinForms.Guna2Button btnBulkImages;
        private System.Windows.Forms.Label lblLowStock;
        private System.Windows.Forms.Label lblTotalItems;
        private System.Windows.Forms.Label lblItemCount;
        private System.Windows.Forms.FlowLayoutPanel flpItems;
    }
}
