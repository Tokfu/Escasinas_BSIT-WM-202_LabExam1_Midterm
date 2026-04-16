namespace MDIProject
{
    partial class Example2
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
            this.panelLeft = new System.Windows.Forms.Panel();
            this.lblTitle = new System.Windows.Forms.Label();
            this.lblLabel = new System.Windows.Forms.Label();
            this.lblBy = new System.Windows.Forms.Label();
            this.lblTerminal = new System.Windows.Forms.Label();
            this.lblNameItem = new System.Windows.Forms.Label();
            this.txtNameItem = new System.Windows.Forms.TextBox();
            this.lblQty = new System.Windows.Forms.Label();
            this.txtQty = new System.Windows.Forms.TextBox();
            this.lblPrice = new System.Windows.Forms.Label();
            this.txtPrice = new System.Windows.Forms.TextBox();
            this.lblDiscount = new System.Windows.Forms.Label();
            this.txtDiscount = new System.Windows.Forms.TextBox();
            this.lblDiscounted = new System.Windows.Forms.Label();
            this.txtDiscounted = new System.Windows.Forms.TextBox();
            this.rbSenior = new System.Windows.Forms.RadioButton();
            this.rb10pct = new System.Windows.Forms.RadioButton();
            this.rbEmployee = new System.Windows.Forms.RadioButton();
            this.rbNone = new System.Windows.Forms.RadioButton();
            this.lblSummary = new System.Windows.Forms.Label();
            this.lblTotalQty = new System.Windows.Forms.Label();
            this.txtTotalQty = new System.Windows.Forms.TextBox();
            this.lblTotalDiscount = new System.Windows.Forms.Label();
            this.txtTotalDiscount = new System.Windows.Forms.TextBox();
            this.lblTotalDiscounted = new System.Windows.Forms.Label();
            this.txtTotalDiscounted = new System.Windows.Forms.TextBox();
            this.lblCash = new System.Windows.Forms.Label();
            this.txtCash = new System.Windows.Forms.TextBox();
            this.lblChange = new System.Windows.Forms.Label();
            this.txtChange = new System.Windows.Forms.TextBox();
            this.panelNumpad = new System.Windows.Forms.Panel();
            this.panelRight = new System.Windows.Forms.Panel();
            this.lblMenuDisplay = new System.Windows.Forms.Label();
            this.flowMenu = new System.Windows.Forms.FlowLayoutPanel();

            this.panelLeft.SuspendLayout();
            this.panelRight.SuspendLayout();
            this.SuspendLayout();

            // panelLeft
            this.panelLeft.BackColor = System.Drawing.Color.WhiteSmoke;
            this.panelLeft.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panelLeft.Controls.Add(this.lblTitle);
            this.panelLeft.Controls.Add(this.lblLabel);
            this.panelLeft.Controls.Add(this.lblBy);
            this.panelLeft.Controls.Add(this.lblTerminal);
            this.panelLeft.Controls.Add(this.lblNameItem);
            this.panelLeft.Controls.Add(this.txtNameItem);
            this.panelLeft.Controls.Add(this.lblQty);
            this.panelLeft.Controls.Add(this.txtQty);
            this.panelLeft.Controls.Add(this.lblPrice);
            this.panelLeft.Controls.Add(this.txtPrice);
            this.panelLeft.Controls.Add(this.lblDiscount);
            this.panelLeft.Controls.Add(this.txtDiscount);
            this.panelLeft.Controls.Add(this.lblDiscounted);
            this.panelLeft.Controls.Add(this.txtDiscounted);
            this.panelLeft.Controls.Add(this.rbSenior);
            this.panelLeft.Controls.Add(this.rb10pct);
            this.panelLeft.Controls.Add(this.rbEmployee);
            this.panelLeft.Controls.Add(this.rbNone);
            this.panelLeft.Controls.Add(this.lblSummary);
            this.panelLeft.Controls.Add(this.lblTotalQty);
            this.panelLeft.Controls.Add(this.txtTotalQty);
            this.panelLeft.Controls.Add(this.lblTotalDiscount);
            this.panelLeft.Controls.Add(this.txtTotalDiscount);
            this.panelLeft.Controls.Add(this.lblTotalDiscounted);
            this.panelLeft.Controls.Add(this.txtTotalDiscounted);
            this.panelLeft.Controls.Add(this.lblCash);
            this.panelLeft.Controls.Add(this.txtCash);
            this.panelLeft.Controls.Add(this.lblChange);
            this.panelLeft.Controls.Add(this.txtChange);
            this.panelLeft.Controls.Add(this.panelNumpad);
            this.panelLeft.Location = new System.Drawing.Point(0, 0);
            this.panelLeft.Name = "panelLeft";
            this.panelLeft.Size = new System.Drawing.Size(330, 620);
            this.panelLeft.TabIndex = 0;

            // lblTitle
            this.lblTitle.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold);
            this.lblTitle.Location = new System.Drawing.Point(5, 5);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(318, 40);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "4JEE FOODS INC. POINT OF SALE";
            this.lblTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;

            // lblLabel
            this.lblLabel.AutoSize = true;
            this.lblLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 7F);
            this.lblLabel.Location = new System.Drawing.Point(5, 48);
            this.lblLabel.Name = "lblLabel";
            this.lblLabel.TabIndex = 1;
            this.lblLabel.Text = "LABEL: 12";

            // lblBy
            this.lblBy.AutoSize = true;
            this.lblBy.Font = new System.Drawing.Font("Microsoft Sans Serif", 7F);
            this.lblBy.Location = new System.Drawing.Point(90, 48);
            this.lblBy.Name = "lblBy";
            this.lblBy.TabIndex = 2;
            this.lblBy.Text = "By: Arabella C. Dorios";

            // lblTerminal
            this.lblTerminal.AutoSize = true;
            this.lblTerminal.Font = new System.Drawing.Font("Microsoft Sans Serif", 7F);
            this.lblTerminal.Location = new System.Drawing.Point(218, 48);
            this.lblTerminal.Name = "lblTerminal";
            this.lblTerminal.TabIndex = 3;
            this.lblTerminal.Text = "Terminal #21";

            // lblNameItem
            this.lblNameItem.AutoSize = true;
            this.lblNameItem.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F);
            this.lblNameItem.Location = new System.Drawing.Point(5, 70);
            this.lblNameItem.Name = "lblNameItem";
            this.lblNameItem.TabIndex = 4;
            this.lblNameItem.Text = "Name of an Item:";

            // txtNameItem
            this.txtNameItem.Location = new System.Drawing.Point(110, 68);
            this.txtNameItem.Name = "txtNameItem";
            this.txtNameItem.Size = new System.Drawing.Size(210, 20);
            this.txtNameItem.TabIndex = 5;

            // lblQty
            this.lblQty.AutoSize = true;
            this.lblQty.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F);
            this.lblQty.Location = new System.Drawing.Point(5, 96);
            this.lblQty.Name = "lblQty";
            this.lblQty.TabIndex = 6;
            this.lblQty.Text = "Quantity:";

            // txtQty
            this.txtQty.Location = new System.Drawing.Point(110, 94);
            this.txtQty.Name = "txtQty";
            this.txtQty.Size = new System.Drawing.Size(80, 20);
            this.txtQty.TabIndex = 7;

            // lblPrice
            this.lblPrice.AutoSize = true;
            this.lblPrice.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F);
            this.lblPrice.Location = new System.Drawing.Point(5, 122);
            this.lblPrice.Name = "lblPrice";
            this.lblPrice.TabIndex = 8;
            this.lblPrice.Text = "Price:";

            // txtPrice
            this.txtPrice.Location = new System.Drawing.Point(110, 120);
            this.txtPrice.Name = "txtPrice";
            this.txtPrice.Size = new System.Drawing.Size(80, 20);
            this.txtPrice.TabIndex = 9;

            // rbSenior
            this.rbSenior.AutoSize = true;
            this.rbSenior.Font = new System.Drawing.Font("Microsoft Sans Serif", 7F);
            this.rbSenior.Location = new System.Drawing.Point(200, 94);
            this.rbSenior.Name = "rbSenior";
            this.rbSenior.Size = new System.Drawing.Size(80, 17);
            this.rbSenior.TabIndex = 10;
            this.rbSenior.Text = "Senior Citizen";

            // rb10pct
            this.rb10pct.AutoSize = true;
            this.rb10pct.Font = new System.Drawing.Font("Microsoft Sans Serif", 7F);
            this.rb10pct.Location = new System.Drawing.Point(200, 114);
            this.rb10pct.Name = "rb10pct";
            this.rb10pct.Size = new System.Drawing.Size(80, 17);
            this.rb10pct.TabIndex = 11;
            this.rb10pct.Text = "10% Dis. Cost";

            // rbEmployee
            this.rbEmployee.AutoSize = true;
            this.rbEmployee.Font = new System.Drawing.Font("Microsoft Sans Serif", 7F);
            this.rbEmployee.Location = new System.Drawing.Point(200, 134);
            this.rbEmployee.Name = "rbEmployee";
            this.rbEmployee.Size = new System.Drawing.Size(85, 17);
            this.rbEmployee.TabIndex = 12;
            this.rbEmployee.Text = "Employee Dis.";

            // rbNone
            this.rbNone.AutoSize = true;
            this.rbNone.Checked = true;
            this.rbNone.Font = new System.Drawing.Font("Microsoft Sans Serif", 7F);
            this.rbNone.Location = new System.Drawing.Point(200, 154);
            this.rbNone.Name = "rbNone";
            this.rbNone.Size = new System.Drawing.Size(75, 17);
            this.rbNone.TabIndex = 13;
            this.rbNone.TabStop = true;
            this.rbNone.Text = "No Discount";

            // lblDiscount
            this.lblDiscount.AutoSize = true;
            this.lblDiscount.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F);
            this.lblDiscount.Location = new System.Drawing.Point(5, 148);
            this.lblDiscount.Name = "lblDiscount";
            this.lblDiscount.TabIndex = 14;
            this.lblDiscount.Text = "Discount Amount:";

            // txtDiscount
            this.txtDiscount.Location = new System.Drawing.Point(110, 146);
            this.txtDiscount.Name = "txtDiscount";
            this.txtDiscount.Size = new System.Drawing.Size(80, 20);
            this.txtDiscount.TabIndex = 15;

            // lblDiscounted
            this.lblDiscounted.AutoSize = true;
            this.lblDiscounted.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F);
            this.lblDiscounted.Location = new System.Drawing.Point(5, 174);
            this.lblDiscounted.Name = "lblDiscounted";
            this.lblDiscounted.TabIndex = 16;
            this.lblDiscounted.Text = "Discounted Amount:";

            // txtDiscounted
            this.txtDiscounted.Location = new System.Drawing.Point(110, 172);
            this.txtDiscounted.Name = "txtDiscounted";
            this.txtDiscounted.Size = new System.Drawing.Size(80, 20);
            this.txtDiscounted.TabIndex = 17;

            // lblSummary
            this.lblSummary.AutoSize = true;
            this.lblSummary.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Bold);
            this.lblSummary.Location = new System.Drawing.Point(5, 200);
            this.lblSummary.Name = "lblSummary";
            this.lblSummary.TabIndex = 18;
            this.lblSummary.Text = "Summary";

            // lblTotalQty
            this.lblTotalQty.AutoSize = true;
            this.lblTotalQty.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F);
            this.lblTotalQty.Location = new System.Drawing.Point(5, 222);
            this.lblTotalQty.Name = "lblTotalQty";
            this.lblTotalQty.TabIndex = 19;
            this.lblTotalQty.Text = "Total Quantity:";

            // txtTotalQty
            this.txtTotalQty.Location = new System.Drawing.Point(140, 220);
            this.txtTotalQty.Name = "txtTotalQty";
            this.txtTotalQty.Size = new System.Drawing.Size(80, 20);
            this.txtTotalQty.TabIndex = 20;

            // lblTotalDiscount
            this.lblTotalDiscount.AutoSize = true;
            this.lblTotalDiscount.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F);
            this.lblTotalDiscount.Location = new System.Drawing.Point(5, 248);
            this.lblTotalDiscount.Name = "lblTotalDiscount";
            this.lblTotalDiscount.TabIndex = 21;
            this.lblTotalDiscount.Text = "Total Discount Given:";

            // txtTotalDiscount
            this.txtTotalDiscount.Location = new System.Drawing.Point(140, 246);
            this.txtTotalDiscount.Name = "txtTotalDiscount";
            this.txtTotalDiscount.Size = new System.Drawing.Size(80, 20);
            this.txtTotalDiscount.TabIndex = 22;

            // lblTotalDiscounted
            this.lblTotalDiscounted.AutoSize = true;
            this.lblTotalDiscounted.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F);
            this.lblTotalDiscounted.Location = new System.Drawing.Point(5, 274);
            this.lblTotalDiscounted.Name = "lblTotalDiscounted";
            this.lblTotalDiscounted.TabIndex = 23;
            this.lblTotalDiscounted.Text = "Total Discounted Amount:";

            // txtTotalDiscounted
            this.txtTotalDiscounted.Location = new System.Drawing.Point(165, 272);
            this.txtTotalDiscounted.Name = "txtTotalDiscounted";
            this.txtTotalDiscounted.Size = new System.Drawing.Size(80, 20);
            this.txtTotalDiscounted.TabIndex = 24;

            // lblCash
            this.lblCash.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold);
            this.lblCash.Location = new System.Drawing.Point(5, 305);
            this.lblCash.Name = "lblCash";
            this.lblCash.Size = new System.Drawing.Size(120, 22);
            this.lblCash.TabIndex = 25;
            this.lblCash.Text = "Cash Rendered:";

            // txtCash
            this.txtCash.Location = new System.Drawing.Point(5, 330);
            this.txtCash.Name = "txtCash";
            this.txtCash.Size = new System.Drawing.Size(150, 30);
            this.txtCash.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.txtCash.TabIndex = 26;

            // lblChange
            this.lblChange.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold);
            this.lblChange.Location = new System.Drawing.Point(165, 305);
            this.lblChange.Name = "lblChange";
            this.lblChange.Size = new System.Drawing.Size(80, 22);
            this.lblChange.TabIndex = 27;
            this.lblChange.Text = "Change:";

            // txtChange
            this.txtChange.Location = new System.Drawing.Point(165, 330);
            this.txtChange.Name = "txtChange";
            this.txtChange.Size = new System.Drawing.Size(155, 30);
            this.txtChange.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.txtChange.TabIndex = 28;

            // panelNumpad
            this.panelNumpad.BackColor = System.Drawing.Color.DarkGray;
            this.panelNumpad.Location = new System.Drawing.Point(5, 370);
            this.panelNumpad.Name = "panelNumpad";
            this.panelNumpad.Size = new System.Drawing.Size(318, 240);
            this.panelNumpad.TabIndex = 29;

            string[] numLabels = { "7","8","9","4","5","6","1","2","3","0",".","C" };
            for (int i = 0; i < numLabels.Length; i++)
            {
                System.Windows.Forms.Button b = new System.Windows.Forms.Button();
                b.Text = numLabels[i];
                b.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold);
                b.BackColor = System.Drawing.Color.Gray;
                b.ForeColor = System.Drawing.Color.White;
                b.Size = new System.Drawing.Size(72, 55);
                b.Location = new System.Drawing.Point((i % 4) * 76 + 3, (i / 4) * 59 + 3);
                this.panelNumpad.Controls.Add(b);
            }

            // panelRight
            this.panelRight.BackColor = System.Drawing.Color.WhiteSmoke;
            this.panelRight.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panelRight.Controls.Add(this.lblMenuDisplay);
            this.panelRight.Controls.Add(this.flowMenu);
            this.panelRight.Location = new System.Drawing.Point(336, 0);
            this.panelRight.Name = "panelRight";
            this.panelRight.Size = new System.Drawing.Size(614, 620);
            this.panelRight.TabIndex = 1;

            // lblMenuDisplay
            this.lblMenuDisplay.BackColor = System.Drawing.Color.DarkGray;
            this.lblMenuDisplay.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold);
            this.lblMenuDisplay.ForeColor = System.Drawing.Color.White;
            this.lblMenuDisplay.Location = new System.Drawing.Point(0, 0);
            this.lblMenuDisplay.Name = "lblMenuDisplay";
            this.lblMenuDisplay.Size = new System.Drawing.Size(612, 28);
            this.lblMenuDisplay.TabIndex = 0;
            this.lblMenuDisplay.Text = "Menu Display";
            this.lblMenuDisplay.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;

            // flowMenu
            this.flowMenu.AutoScroll = true;
            this.flowMenu.BackColor = System.Drawing.Color.Silver;
            this.flowMenu.Location = new System.Drawing.Point(0, 30);
            this.flowMenu.Name = "flowMenu";
            this.flowMenu.Padding = new System.Windows.Forms.Padding(4);
            this.flowMenu.Size = new System.Drawing.Size(612, 588);
            this.flowMenu.TabIndex = 1;

            for (int i = 1; i <= 15; i++)
            {
                System.Windows.Forms.Panel item = new System.Windows.Forms.Panel();
                item.BackColor = System.Drawing.Color.White;
                item.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
                item.Size = new System.Drawing.Size(108, 140);
                item.Margin = new System.Windows.Forms.Padding(3);

                System.Windows.Forms.PictureBox pb = new System.Windows.Forms.PictureBox();
                pb.BackColor = System.Drawing.Color.LightGray;
                pb.Location = new System.Drawing.Point(2, 2);
                pb.Size = new System.Drawing.Size(102, 100);
                pb.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
                pb.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;

                System.Windows.Forms.Label lbl = new System.Windows.Forms.Label();
                lbl.Text = "Pizza " + i;
                lbl.Font = new System.Drawing.Font("Microsoft Sans Serif", 7F, System.Drawing.FontStyle.Bold);
                lbl.Location = new System.Drawing.Point(2, 105);
                lbl.Size = new System.Drawing.Size(60, 14);

                System.Windows.Forms.Label lp = new System.Windows.Forms.Label();
                lp.Text = "500.00";
                lp.Font = new System.Drawing.Font("Microsoft Sans Serif", 7F);
                lp.Location = new System.Drawing.Point(2, 120);
                lp.Size = new System.Drawing.Size(60, 14);

                item.Controls.Add(pb);
                item.Controls.Add(lbl);
                item.Controls.Add(lp);
                this.flowMenu.Controls.Add(item);
            }

            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(960, 620);
            this.Controls.Add(this.panelLeft);
            this.Controls.Add(this.panelRight);
            this.Name = "Example2";
            this.Text = "4JEE FOODS INC. POINT OF SALE";
            this.panelLeft.ResumeLayout(false);
            this.panelLeft.PerformLayout();
            this.panelRight.ResumeLayout(false);
            this.ResumeLayout(false);
        }

        private System.Windows.Forms.Panel panelLeft;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblLabel;
        private System.Windows.Forms.Label lblBy;
        private System.Windows.Forms.Label lblTerminal;
        private System.Windows.Forms.Label lblNameItem;
        private System.Windows.Forms.TextBox txtNameItem;
        private System.Windows.Forms.Label lblQty;
        private System.Windows.Forms.TextBox txtQty;
        private System.Windows.Forms.Label lblPrice;
        private System.Windows.Forms.TextBox txtPrice;
        private System.Windows.Forms.Label lblDiscount;
        private System.Windows.Forms.TextBox txtDiscount;
        private System.Windows.Forms.Label lblDiscounted;
        private System.Windows.Forms.TextBox txtDiscounted;
        private System.Windows.Forms.RadioButton rbSenior;
        private System.Windows.Forms.RadioButton rb10pct;
        private System.Windows.Forms.RadioButton rbEmployee;
        private System.Windows.Forms.RadioButton rbNone;
        private System.Windows.Forms.Label lblSummary;
        private System.Windows.Forms.Label lblTotalQty;
        private System.Windows.Forms.TextBox txtTotalQty;
        private System.Windows.Forms.Label lblTotalDiscount;
        private System.Windows.Forms.TextBox txtTotalDiscount;
        private System.Windows.Forms.Label lblTotalDiscounted;
        private System.Windows.Forms.TextBox txtTotalDiscounted;
        private System.Windows.Forms.Label lblCash;
        private System.Windows.Forms.TextBox txtCash;
        private System.Windows.Forms.Label lblChange;
        private System.Windows.Forms.TextBox txtChange;
        private System.Windows.Forms.Panel panelNumpad;
        private System.Windows.Forms.Panel panelRight;
        private System.Windows.Forms.Label lblMenuDisplay;
        private System.Windows.Forms.FlowLayoutPanel flowMenu;
    }
}
