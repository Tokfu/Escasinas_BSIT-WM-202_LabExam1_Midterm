namespace MDIProject
{
    partial class OrderingPOS_Admin
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.panelRight = new System.Windows.Forms.Panel();
            this.lblStockID = new System.Windows.Forms.Label();
            this.txtStockID = new System.Windows.Forms.TextBox();
            this.lblPriceRight = new System.Windows.Forms.Label();
            this.txtPriceRight = new System.Windows.Forms.TextBox();
            this.btnSearch = new System.Windows.Forms.Button();
            this.btnSave = new System.Windows.Forms.Button();
            this.btnUpdate = new System.Windows.Forms.Button();
            this.btnDelete = new System.Windows.Forms.Button();
            this.btnNew = new System.Windows.Forms.Button();
            this.flowProducts = new System.Windows.Forms.FlowLayoutPanel();

            this.panelRight.SuspendLayout();
            this.SuspendLayout();

            this.panelRight.BackColor = System.Drawing.Color.Silver;
            this.panelRight.Controls.Add(this.lblStockID);
            this.panelRight.Controls.Add(this.txtStockID);
            this.panelRight.Controls.Add(this.lblPriceRight);
            this.panelRight.Controls.Add(this.txtPriceRight);
            this.panelRight.Controls.Add(this.btnSearch);
            this.panelRight.Controls.Add(this.btnSave);
            this.panelRight.Controls.Add(this.btnUpdate);
            this.panelRight.Controls.Add(this.btnDelete);
            this.panelRight.Controls.Add(this.btnNew);
            this.panelRight.Dock = System.Windows.Forms.DockStyle.Right;
            this.panelRight.Name = "panelRight";
            this.panelRight.Size = new System.Drawing.Size(130, 560);
            this.panelRight.TabIndex = 0;

            this.lblStockID.AutoSize = true;
            this.lblStockID.Font = new System.Drawing.Font("Microsoft Sans Serif", 7F);
            this.lblStockID.Location = new System.Drawing.Point(5, 8);
            this.lblStockID.Name = "lblStockID";
            this.lblStockID.TabIndex = 0;
            this.lblStockID.Text = "Stock ID:";

            this.txtStockID.Location = new System.Drawing.Point(5, 24);
            this.txtStockID.Name = "txtStockID";
            this.txtStockID.Size = new System.Drawing.Size(118, 20);
            this.txtStockID.TabIndex = 1;

            this.lblPriceRight.AutoSize = true;
            this.lblPriceRight.Font = new System.Drawing.Font("Microsoft Sans Serif", 7F);
            this.lblPriceRight.Location = new System.Drawing.Point(5, 50);
            this.lblPriceRight.Name = "lblPriceRight";
            this.lblPriceRight.TabIndex = 2;
            this.lblPriceRight.Text = "Price:";

            this.txtPriceRight.Location = new System.Drawing.Point(5, 66);
            this.txtPriceRight.Name = "txtPriceRight";
            this.txtPriceRight.Size = new System.Drawing.Size(118, 20);
            this.txtPriceRight.TabIndex = 3;

            this.btnSearch.BackColor = System.Drawing.Color.DimGray;
            this.btnSearch.ForeColor = System.Drawing.Color.White;
            this.btnSearch.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Bold);
            this.btnSearch.Location = new System.Drawing.Point(5, 100);
            this.btnSearch.Name = "btnSearch";
            this.btnSearch.Size = new System.Drawing.Size(118, 28);
            this.btnSearch.TabIndex = 4;
            this.btnSearch.Text = "SEA";

            this.btnSave.BackColor = System.Drawing.Color.DimGray;
            this.btnSave.ForeColor = System.Drawing.Color.White;
            this.btnSave.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Bold);
            this.btnSave.Location = new System.Drawing.Point(5, 138);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(118, 28);
            this.btnSave.TabIndex = 5;
            this.btnSave.Text = "SAVE";

            this.btnUpdate.BackColor = System.Drawing.Color.DimGray;
            this.btnUpdate.ForeColor = System.Drawing.Color.White;
            this.btnUpdate.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Bold);
            this.btnUpdate.Location = new System.Drawing.Point(5, 176);
            this.btnUpdate.Name = "btnUpdate";
            this.btnUpdate.Size = new System.Drawing.Size(118, 28);
            this.btnUpdate.TabIndex = 6;
            this.btnUpdate.Text = "UPDATE";

            this.btnDelete.BackColor = System.Drawing.Color.DimGray;
            this.btnDelete.ForeColor = System.Drawing.Color.White;
            this.btnDelete.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Bold);
            this.btnDelete.Location = new System.Drawing.Point(5, 214);
            this.btnDelete.Name = "btnDelete";
            this.btnDelete.Size = new System.Drawing.Size(118, 28);
            this.btnDelete.TabIndex = 7;
            this.btnDelete.Text = "DELETE";

            this.btnNew.BackColor = System.Drawing.Color.DimGray;
            this.btnNew.ForeColor = System.Drawing.Color.White;
            this.btnNew.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Bold);
            this.btnNew.Location = new System.Drawing.Point(5, 252);
            this.btnNew.Name = "btnNew";
            this.btnNew.Size = new System.Drawing.Size(118, 28);
            this.btnNew.TabIndex = 8;
            this.btnNew.Text = "NEW / C";

            this.flowProducts.AutoScroll = true;
            this.flowProducts.BackColor = System.Drawing.Color.DimGray;
            this.flowProducts.Dock = System.Windows.Forms.DockStyle.Fill;
            this.flowProducts.Name = "flowProducts";
            this.flowProducts.Padding = new System.Windows.Forms.Padding(5);
            this.flowProducts.TabIndex = 1;

            string[] names = { "", "Item 1", "Item 2", "Item 3", "Item 4",
                                "Item 5", "Item 6", "Item 7", "Item 8", "Item 9", "Item 10",
                                "Item 11", "Item 12", "Item 13", "Item 14", "Item 15" };

            for (int i = 0; i < 16; i++)
            {
                System.Windows.Forms.Panel card = new System.Windows.Forms.Panel();
                card.BackColor = System.Drawing.Color.WhiteSmoke;
                card.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
                card.Size = new System.Drawing.Size(142, 172);
                card.Margin = new System.Windows.Forms.Padding(3);

                System.Windows.Forms.PictureBox pb = new System.Windows.Forms.PictureBox();
                pb.BackColor = System.Drawing.Color.White;
                pb.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
                pb.Location = new System.Drawing.Point(5, 5);
                pb.Size = new System.Drawing.Size(130, 112);
                pb.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;

                System.Windows.Forms.Label noImg = new System.Windows.Forms.Label();
                noImg.Text = "NO IMAGE";
                noImg.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
                noImg.Size = pb.Size;
                noImg.Location = new System.Drawing.Point(0, 0);
                noImg.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F);
                pb.Controls.Add(noImg);

                System.Windows.Forms.Label lblN = new System.Windows.Forms.Label();
                lblN.Text = "Name:";
                lblN.AutoSize = true;
                lblN.Font = new System.Drawing.Font("Microsoft Sans Serif", 7F);
                lblN.Location = new System.Drawing.Point(5, 120);

                System.Windows.Forms.TextBox txN = new System.Windows.Forms.TextBox();
                txN.Location = new System.Drawing.Point(40, 118);
                txN.Size = new System.Drawing.Size(94, 18);
                txN.Font = new System.Drawing.Font("Microsoft Sans Serif", 7F);
                txN.Text = names[i];

                System.Windows.Forms.Label lblP = new System.Windows.Forms.Label();
                lblP.Text = "Price:";
                lblP.AutoSize = true;
                lblP.Font = new System.Drawing.Font("Microsoft Sans Serif", 7F);
                lblP.Location = new System.Drawing.Point(5, 144);

                System.Windows.Forms.TextBox txP = new System.Windows.Forms.TextBox();
                txP.Location = new System.Drawing.Point(40, 142);
                txP.Size = new System.Drawing.Size(94, 18);
                txP.Font = new System.Drawing.Font("Microsoft Sans Serif", 7F);

                card.Controls.Add(pb);
                card.Controls.Add(lblN);
                card.Controls.Add(txN);
                card.Controls.Add(lblP);
                card.Controls.Add(txP);

                this.flowProducts.Controls.Add(card);
            }

            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(900, 560);
            this.Controls.Add(this.flowProducts);
            this.Controls.Add(this.panelRight);
            this.Name = "OrderingPOS_Admin";
            this.Text = "OrderingPOS_Admin";
            this.panelRight.ResumeLayout(false);
            this.panelRight.PerformLayout();
            this.ResumeLayout(false);
        }

        private System.Windows.Forms.Panel panelRight;
        private System.Windows.Forms.Label lblStockID;
        private System.Windows.Forms.TextBox txtStockID;
        private System.Windows.Forms.Label lblPriceRight;
        private System.Windows.Forms.TextBox txtPriceRight;
        private System.Windows.Forms.Button btnSearch;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.Button btnUpdate;
        private System.Windows.Forms.Button btnDelete;
        private System.Windows.Forms.Button btnNew;
        private System.Windows.Forms.FlowLayoutPanel flowProducts;
    }
}
