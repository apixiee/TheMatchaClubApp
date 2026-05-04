namespace TheMatchaClubApp.Forms
{
    partial class InventoryCard
    {
        private System.ComponentModel.IContainer? components = null;

        private void InitializeComponent()
        {
            pnlCard = new Guna.UI2.WinForms.Guna2Panel();
            picImage = new Guna.UI2.WinForms.Guna2PictureBox();
            pnlStockBadge = new Guna.UI2.WinForms.Guna2Panel();
            lblStockStatus = new System.Windows.Forms.Label();
            lblProductId = new System.Windows.Forms.Label();
            lblPrice = new System.Windows.Forms.Label();
            lblName = new System.Windows.Forms.Label();
            lblInventoryLabel = new System.Windows.Forms.Label();
            lblStock = new System.Windows.Forms.Label();
            barStock = new Guna.UI2.WinForms.Guna2ProgressBar();
            btnEdit = new Guna.UI2.WinForms.Guna2Button();
            btnDelete = new Guna.UI2.WinForms.Guna2Button();

            pnlCard.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)picImage).BeginInit();
            pnlStockBadge.SuspendLayout();
            SuspendLayout();

            // pnlCard
            pnlCard.Controls.Add(picImage);
            pnlCard.Controls.Add(pnlStockBadge);
            pnlCard.Controls.Add(lblProductId);
            pnlCard.Controls.Add(lblPrice);
            pnlCard.Controls.Add(lblName);
            pnlCard.Controls.Add(lblInventoryLabel);
            pnlCard.Controls.Add(lblStock);
            pnlCard.Controls.Add(barStock);
            pnlCard.Controls.Add(btnEdit);
            pnlCard.Controls.Add(btnDelete);
            pnlCard.Location = new System.Drawing.Point(0, 0);
            pnlCard.Name = "pnlCard";
            pnlCard.Size = new System.Drawing.Size(196, 290);
            pnlCard.TabIndex = 0;

            // picImage
            picImage.Location = new System.Drawing.Point(0, 0);
            picImage.Name = "picImage";
            picImage.Size = new System.Drawing.Size(196, 130);
            picImage.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            picImage.TabIndex = 0;
            picImage.TabStop = false;

            // pnlStockBadge
            pnlStockBadge.Controls.Add(lblStockStatus);
            pnlStockBadge.Location = new System.Drawing.Point(120, 8);
            pnlStockBadge.Name = "pnlStockBadge";
            pnlStockBadge.Size = new System.Drawing.Size(70, 20);
            pnlStockBadge.TabIndex = 1;

            // lblStockStatus
            lblStockStatus.Dock = System.Windows.Forms.DockStyle.Fill;
            lblStockStatus.Name = "lblStockStatus";
            lblStockStatus.Size = new System.Drawing.Size(70, 20);
            lblStockStatus.Text = "IN STOCK";
            lblStockStatus.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;

            // lblProductId
            lblProductId.Location = new System.Drawing.Point(10, 136);
            lblProductId.Name = "lblProductId";
            lblProductId.Size = new System.Drawing.Size(60, 16);
            lblProductId.Text = "P1";

            // lblPrice
            lblPrice.Location = new System.Drawing.Point(100, 136);
            lblPrice.Name = "lblPrice";
            lblPrice.Size = new System.Drawing.Size(82, 16);
            lblPrice.Text = "$0.00";
            lblPrice.TextAlign = System.Drawing.ContentAlignment.MiddleRight;

            // lblName
            lblName.Location = new System.Drawing.Point(10, 156);
            lblName.Name = "lblName";
            lblName.Size = new System.Drawing.Size(176, 20);
            lblName.Text = "Product Name";

            // lblInventoryLabel
            lblInventoryLabel.Location = new System.Drawing.Point(10, 180);
            lblInventoryLabel.Name = "lblInventoryLabel";
            lblInventoryLabel.Size = new System.Drawing.Size(70, 16);
            lblInventoryLabel.Text = "Inventory";

            // lblStock
            lblStock.Location = new System.Drawing.Point(100, 180);
            lblStock.Name = "lblStock";
            lblStock.Size = new System.Drawing.Size(82, 16);
            lblStock.Text = "0 units";
            lblStock.TextAlign = System.Drawing.ContentAlignment.MiddleRight;

            // barStock
            barStock.Location = new System.Drawing.Point(10, 200);
            barStock.Name = "barStock";
            barStock.Size = new System.Drawing.Size(176, 6);
            barStock.TabIndex = 7;

            // btnEdit
            btnEdit.Location = new System.Drawing.Point(10, 218);
            btnEdit.Name = "btnEdit";
            btnEdit.Size = new System.Drawing.Size(120, 30);
            btnEdit.TabIndex = 8;
            btnEdit.Text = "✏ Edit";

            // btnDelete
            btnDelete.Location = new System.Drawing.Point(136, 218);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new System.Drawing.Size(50, 30);
            btnDelete.TabIndex = 9;
            btnDelete.Text = "🗑";

            // InventoryCard
            AutoScaleDimensions = new System.Drawing.SizeF(8F, 20F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            Controls.Add(pnlCard);
            Name = "InventoryCard";
            Size = new System.Drawing.Size(196, 290);

            pnlCard.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)picImage).EndInit();
            pnlStockBadge.ResumeLayout(false);
            ResumeLayout(false);
        }

        private Guna.UI2.WinForms.Guna2Panel pnlCard;
        private Guna.UI2.WinForms.Guna2PictureBox picImage;
        private Guna.UI2.WinForms.Guna2Panel pnlStockBadge;
        private System.Windows.Forms.Label lblStockStatus;
        private System.Windows.Forms.Label lblProductId;
        private System.Windows.Forms.Label lblPrice;
        private System.Windows.Forms.Label lblName;
        private System.Windows.Forms.Label lblInventoryLabel;
        private System.Windows.Forms.Label lblStock;
        private Guna.UI2.WinForms.Guna2ProgressBar barStock;
        private Guna.UI2.WinForms.Guna2Button btnEdit;
        private Guna.UI2.WinForms.Guna2Button btnDelete;
    }
}
