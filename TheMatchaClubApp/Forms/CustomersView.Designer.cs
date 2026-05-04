namespace TheMatchaClubApp.Forms
{
    partial class CustomersView
    {
        private System.ComponentModel.IContainer? components = null;

        private void InitializeComponent()
        {
            pnlTopHeader = new System.Windows.Forms.Panel();
            lblChevron = new System.Windows.Forms.Label();
            lblViewName = new System.Windows.Forms.Label();
            btnAddCustomer = new Guna.UI2.WinForms.Guna2Button();
            pnlTable = new System.Windows.Forms.Panel();

            SuspendLayout();

            // Top Header
            pnlTopHeader.Controls.Add(lblChevron);
            pnlTopHeader.Controls.Add(lblViewName);
            pnlTopHeader.Controls.Add(btnAddCustomer);
            pnlTopHeader.Dock = System.Windows.Forms.DockStyle.Top;
            pnlTopHeader.Size = new System.Drawing.Size(1004, 64);

            lblChevron.Location = new System.Drawing.Point(16, 20);
            lblChevron.Size = new System.Drawing.Size(16, 24);
            lblChevron.Text = "\u25B6";

            lblViewName.Location = new System.Drawing.Point(34, 18);
            lblViewName.Size = new System.Drawing.Size(120, 28);
            lblViewName.Text = "Customers";

            btnAddCustomer.Location = new System.Drawing.Point(860, 16);
            btnAddCustomer.Size = new System.Drawing.Size(128, 32);
            btnAddCustomer.Text = "+ Add Customer";
            btnAddCustomer.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;

            // Table panel
            pnlTable.Dock = System.Windows.Forms.DockStyle.Fill;
            pnlTable.Name = "pnlTable";

            // CustomersView
            AutoScaleDimensions = new System.Drawing.SizeF(8F, 20F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            Controls.Add(pnlTable);
            Controls.Add(pnlTopHeader);
            Name = "CustomersView";
            Size = new System.Drawing.Size(1004, 600);

            ResumeLayout(false);
        }

        private System.Windows.Forms.Panel pnlTopHeader;
        private System.Windows.Forms.Label lblChevron;
        private System.Windows.Forms.Label lblViewName;
        private Guna.UI2.WinForms.Guna2Button btnAddCustomer;
        private System.Windows.Forms.Panel pnlTable;
    }
}
