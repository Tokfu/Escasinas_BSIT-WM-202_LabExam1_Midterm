namespace MDIProject
{
    partial class MainForm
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
            this.components = new System.ComponentModel.Container();
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.posCashierToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.jeeToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.jeeToolStripMenuItem1 = new System.Windows.Forms.ToolStripMenuItem();
            this.simplePOSToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.logoutToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.posAdministratorToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.jeeToolStripMenuItem2 = new System.Windows.Forms.ToolStripMenuItem();
            this.jeeToolStripMenuItem3 = new System.Windows.Forms.ToolStripMenuItem();
            this.userAccountToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.userAccountPageToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.payrollToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.payrollApplicationToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.employeeInformationToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.employeeRegistrationPageToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.reportsToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.salesReportsToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.productReportsToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.employeesReportsToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.payrollReportsToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.userReportsToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.windowToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.tileVerticalToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.tileHorizontalToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.cascadeToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStrip1 = new System.Windows.Forms.ToolStrip();
            this.contextMenuStrip1 = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.toolStripMenuItem1 = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripMenuItem2 = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripMenuItem3 = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripMenuItem4 = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripMenuItem5 = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripComboBox1 = new System.Windows.Forms.ToolStripComboBox();
            this.toolStripComboBox2 = new System.Windows.Forms.ToolStripComboBox();
            this.toolStripSeparator1 = new System.Windows.Forms.ToolStripSeparator();
            this.menuStrip1.SuspendLayout();
            this.SuspendLayout();
            // 
            // menuStrip1
            // 
            this.menuStrip1.ImageScalingSize = new System.Drawing.Size(28, 28);
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.posCashierToolStripMenuItem,
            this.posAdministratorToolStripMenuItem,
            this.userAccountToolStripMenuItem,
            this.payrollToolStripMenuItem,
            this.employeeInformationToolStripMenuItem,
            this.reportsToolStripMenuItem,
            this.windowToolStripMenuItem});
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Padding = new System.Windows.Forms.Padding(8, 3, 0, 3);
            this.menuStrip1.Size = new System.Drawing.Size(1388, 30);
            this.menuStrip1.TabIndex = 0;
            this.menuStrip1.Text = "menuStrip1";
            // 
            // posCashierToolStripMenuItem
            // 
            this.posCashierToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.jeeToolStripMenuItem,
            this.jeeToolStripMenuItem1,
            this.simplePOSToolStripMenuItem,
            this.logoutToolStripMenuItem});
            this.posCashierToolStripMenuItem.Name = "posCashierToolStripMenuItem";
            this.posCashierToolStripMenuItem.Size = new System.Drawing.Size(102, 24);
            this.posCashierToolStripMenuItem.Text = "POS Cashier";
            // 
            // jeeToolStripMenuItem
            // 
            this.jeeToolStripMenuItem.Name = "jeeToolStripMenuItem";
            this.jeeToolStripMenuItem.Size = new System.Drawing.Size(224, 26);
            this.jeeToolStripMenuItem.Text = "4Jee POS Inc.";
            this.jeeToolStripMenuItem.Click += new System.EventHandler(this.jeeToolStripMenuItem_Click);
            // 
            // jeeToolStripMenuItem1
            // 
            this.jeeToolStripMenuItem1.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.toolStripMenuItem1,
            this.toolStripMenuItem2,
            this.toolStripMenuItem3});
            this.jeeToolStripMenuItem1.Name = "jeeToolStripMenuItem1";
            this.jeeToolStripMenuItem1.Size = new System.Drawing.Size(224, 26);
            this.jeeToolStripMenuItem1.Text = "4Jee POS Ordering";
            this.jeeToolStripMenuItem1.Click += new System.EventHandler(this.jeeToolStripMenuItem1_Click);
            // 
            // simplePOSToolStripMenuItem
            // 
            this.simplePOSToolStripMenuItem.Name = "simplePOSToolStripMenuItem";
            this.simplePOSToolStripMenuItem.Size = new System.Drawing.Size(224, 26);
            this.simplePOSToolStripMenuItem.Text = "Simple POS";
            this.simplePOSToolStripMenuItem.Click += new System.EventHandler(this.simplePOSToolStripMenuItem_Click);
            // 
            // logoutToolStripMenuItem
            // 
            this.logoutToolStripMenuItem.Name = "logoutToolStripMenuItem";
            this.logoutToolStripMenuItem.Size = new System.Drawing.Size(224, 26);
            this.logoutToolStripMenuItem.Text = "Logout";
            this.logoutToolStripMenuItem.Click += new System.EventHandler(this.logoutToolStripMenuItem_Click);
            // 
            // posAdministratorToolStripMenuItem
            // 
            this.posAdministratorToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.jeeToolStripMenuItem2,
            this.jeeToolStripMenuItem3});
            this.posAdministratorToolStripMenuItem.Name = "posAdministratorToolStripMenuItem";
            this.posAdministratorToolStripMenuItem.Size = new System.Drawing.Size(145, 24);
            this.posAdministratorToolStripMenuItem.Text = "POS Administrator";
            // 
            // jeeToolStripMenuItem2
            // 
            this.jeeToolStripMenuItem2.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.toolStripMenuItem4,
            this.toolStripMenuItem5});
            this.jeeToolStripMenuItem2.Name = "jeeToolStripMenuItem2";
            this.jeeToolStripMenuItem2.Size = new System.Drawing.Size(224, 26);
            this.jeeToolStripMenuItem2.Text = "4Jee POS Inc.";
            this.jeeToolStripMenuItem2.Click += new System.EventHandler(this.jeeToolStripMenuItem2_Click);
            // 
            // jeeToolStripMenuItem3
            // 
            this.jeeToolStripMenuItem3.Name = "jeeToolStripMenuItem3";
            this.jeeToolStripMenuItem3.Size = new System.Drawing.Size(215, 26);
            this.jeeToolStripMenuItem3.Text = "4Jee POS Ordering";
            this.jeeToolStripMenuItem3.Click += new System.EventHandler(this.jeeToolStripMenuItem3_Click);
            // 
            // userAccountToolStripMenuItem
            // 
            this.userAccountToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.userAccountPageToolStripMenuItem});
            this.userAccountToolStripMenuItem.Name = "userAccountToolStripMenuItem";
            this.userAccountToolStripMenuItem.Size = new System.Drawing.Size(110, 24);
            this.userAccountToolStripMenuItem.Text = "User Account";
            // 
            // userAccountPageToolStripMenuItem
            // 
            this.userAccountPageToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.toolStripComboBox1});
            this.userAccountPageToolStripMenuItem.Name = "userAccountPageToolStripMenuItem";
            this.userAccountPageToolStripMenuItem.Size = new System.Drawing.Size(224, 26);
            this.userAccountPageToolStripMenuItem.Text = "User Account Page";
            this.userAccountPageToolStripMenuItem.Click += new System.EventHandler(this.userAccountPageToolStripMenuItem_Click);
            // 
            // payrollToolStripMenuItem
            // 
            this.payrollToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.payrollApplicationToolStripMenuItem});
            this.payrollToolStripMenuItem.Name = "payrollToolStripMenuItem";
            this.payrollToolStripMenuItem.Size = new System.Drawing.Size(67, 24);
            this.payrollToolStripMenuItem.Text = "Payroll";
            // 
            // payrollApplicationToolStripMenuItem
            // 
            this.payrollApplicationToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.toolStripComboBox2});
            this.payrollApplicationToolStripMenuItem.Name = "payrollApplicationToolStripMenuItem";
            this.payrollApplicationToolStripMenuItem.Size = new System.Drawing.Size(224, 26);
            this.payrollApplicationToolStripMenuItem.Text = "Payroll Application";
            this.payrollApplicationToolStripMenuItem.Click += new System.EventHandler(this.payrollApplicationToolStripMenuItem_Click);
            // 
            // employeeInformationToolStripMenuItem
            // 
            this.employeeInformationToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.employeeRegistrationPageToolStripMenuItem});
            this.employeeInformationToolStripMenuItem.Name = "employeeInformationToolStripMenuItem";
            this.employeeInformationToolStripMenuItem.Size = new System.Drawing.Size(171, 24);
            this.employeeInformationToolStripMenuItem.Text = "Employee Information";
            // 
            // employeeRegistrationPageToolStripMenuItem
            // 
            this.employeeRegistrationPageToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.toolStripSeparator1});
            this.employeeRegistrationPageToolStripMenuItem.Name = "employeeRegistrationPageToolStripMenuItem";
            this.employeeRegistrationPageToolStripMenuItem.Size = new System.Drawing.Size(278, 26);
            this.employeeRegistrationPageToolStripMenuItem.Text = "Employee Registration Page";
            this.employeeRegistrationPageToolStripMenuItem.Click += new System.EventHandler(this.employeeRegistrationPageToolStripMenuItem_Click);
            // 
            // reportsToolStripMenuItem
            // 
            this.reportsToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.salesReportsToolStripMenuItem,
            this.productReportsToolStripMenuItem,
            this.employeesReportsToolStripMenuItem,
            this.payrollReportsToolStripMenuItem,
            this.userReportsToolStripMenuItem});
            this.reportsToolStripMenuItem.Name = "reportsToolStripMenuItem";
            this.reportsToolStripMenuItem.Size = new System.Drawing.Size(74, 24);
            this.reportsToolStripMenuItem.Text = "Reports";
            // 
            // salesReportsToolStripMenuItem
            // 
            this.salesReportsToolStripMenuItem.Name = "salesReportsToolStripMenuItem";
            this.salesReportsToolStripMenuItem.Size = new System.Drawing.Size(219, 26);
            this.salesReportsToolStripMenuItem.Text = "Sales Reports";
            this.salesReportsToolStripMenuItem.Click += new System.EventHandler(this.salesReportsToolStripMenuItem_Click);
            // 
            // productReportsToolStripMenuItem
            // 
            this.productReportsToolStripMenuItem.Name = "productReportsToolStripMenuItem";
            this.productReportsToolStripMenuItem.Size = new System.Drawing.Size(219, 26);
            this.productReportsToolStripMenuItem.Text = "Product Reports";
            this.productReportsToolStripMenuItem.Click += new System.EventHandler(this.productReportsToolStripMenuItem_Click);
            // 
            // employeesReportsToolStripMenuItem
            // 
            this.employeesReportsToolStripMenuItem.Name = "employeesReportsToolStripMenuItem";
            this.employeesReportsToolStripMenuItem.Size = new System.Drawing.Size(219, 26);
            this.employeesReportsToolStripMenuItem.Text = "Employees Reports";
            this.employeesReportsToolStripMenuItem.Click += new System.EventHandler(this.employeesReportsToolStripMenuItem_Click);
            // 
            // payrollReportsToolStripMenuItem
            // 
            this.payrollReportsToolStripMenuItem.Name = "payrollReportsToolStripMenuItem";
            this.payrollReportsToolStripMenuItem.Size = new System.Drawing.Size(219, 26);
            this.payrollReportsToolStripMenuItem.Text = "Payroll Reports";
            this.payrollReportsToolStripMenuItem.Click += new System.EventHandler(this.payrollReportsToolStripMenuItem_Click);
            // 
            // userReportsToolStripMenuItem
            // 
            this.userReportsToolStripMenuItem.Name = "userReportsToolStripMenuItem";
            this.userReportsToolStripMenuItem.Size = new System.Drawing.Size(219, 26);
            this.userReportsToolStripMenuItem.Text = "User Reports";
            this.userReportsToolStripMenuItem.Click += new System.EventHandler(this.userReportsToolStripMenuItem_Click);
            // 
            // windowToolStripMenuItem
            // 
            this.windowToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.tileVerticalToolStripMenuItem,
            this.tileHorizontalToolStripMenuItem,
            this.cascadeToolStripMenuItem});
            this.windowToolStripMenuItem.Name = "windowToolStripMenuItem";
            this.windowToolStripMenuItem.Size = new System.Drawing.Size(78, 24);
            this.windowToolStripMenuItem.Text = "Window";
            // 
            // tileVerticalToolStripMenuItem
            // 
            this.tileVerticalToolStripMenuItem.Name = "tileVerticalToolStripMenuItem";
            this.tileVerticalToolStripMenuItem.Size = new System.Drawing.Size(190, 26);
            this.tileVerticalToolStripMenuItem.Text = "Tile Vertical";
            this.tileVerticalToolStripMenuItem.Click += new System.EventHandler(this.tileVerticalToolStripMenuItem_Click);
            // 
            // tileHorizontalToolStripMenuItem
            // 
            this.tileHorizontalToolStripMenuItem.Name = "tileHorizontalToolStripMenuItem";
            this.tileHorizontalToolStripMenuItem.Size = new System.Drawing.Size(224, 26);
            this.tileHorizontalToolStripMenuItem.Text = "Tile Horizontal";
            this.tileHorizontalToolStripMenuItem.Click += new System.EventHandler(this.tileHorizontalToolStripMenuItem_Click);
            // 
            // cascadeToolStripMenuItem
            // 
            this.cascadeToolStripMenuItem.Name = "cascadeToolStripMenuItem";
            this.cascadeToolStripMenuItem.Size = new System.Drawing.Size(190, 26);
            this.cascadeToolStripMenuItem.Text = "Cascade";
            this.cascadeToolStripMenuItem.Click += new System.EventHandler(this.cascadeToolStripMenuItem_Click);
            // 
            // toolStrip1
            // 
            this.toolStrip1.ImageScalingSize = new System.Drawing.Size(28, 28);
            this.toolStrip1.Location = new System.Drawing.Point(0, 30);
            this.toolStrip1.Name = "toolStrip1";
            this.toolStrip1.Padding = new System.Windows.Forms.Padding(0, 0, 3, 0);
            this.toolStrip1.Size = new System.Drawing.Size(1388, 25);
            this.toolStrip1.TabIndex = 1;
            this.toolStrip1.Text = "toolStrip1";
            // 
            // contextMenuStrip1
            // 
            this.contextMenuStrip1.ImageScalingSize = new System.Drawing.Size(28, 28);
            this.contextMenuStrip1.Name = "contextMenuStrip1";
            this.contextMenuStrip1.Size = new System.Drawing.Size(61, 4);
            // 
            // toolStripMenuItem1
            // 
            this.toolStripMenuItem1.Name = "toolStripMenuItem1";
            this.toolStripMenuItem1.Size = new System.Drawing.Size(225, 26);
            this.toolStripMenuItem1.Text = "toolStripMenuItem1";
            // 
            // toolStripMenuItem2
            // 
            this.toolStripMenuItem2.Name = "toolStripMenuItem2";
            this.toolStripMenuItem2.Size = new System.Drawing.Size(225, 26);
            this.toolStripMenuItem2.Text = "toolStripMenuItem2";
            // 
            // toolStripMenuItem3
            // 
            this.toolStripMenuItem3.Name = "toolStripMenuItem3";
            this.toolStripMenuItem3.Size = new System.Drawing.Size(225, 26);
            this.toolStripMenuItem3.Text = "toolStripMenuItem3";
            // 
            // toolStripMenuItem4
            // 
            this.toolStripMenuItem4.Name = "toolStripMenuItem4";
            this.toolStripMenuItem4.Size = new System.Drawing.Size(225, 26);
            this.toolStripMenuItem4.Text = "toolStripMenuItem4";
            // 
            // toolStripMenuItem5
            // 
            this.toolStripMenuItem5.Name = "toolStripMenuItem5";
            this.toolStripMenuItem5.Size = new System.Drawing.Size(225, 26);
            this.toolStripMenuItem5.Text = "toolStripMenuItem5";
            // 
            // toolStripComboBox1
            // 
            this.toolStripComboBox1.Name = "toolStripComboBox1";
            this.toolStripComboBox1.Size = new System.Drawing.Size(121, 28);
            // 
            // toolStripComboBox2
            // 
            this.toolStripComboBox2.Name = "toolStripComboBox2";
            this.toolStripComboBox2.Size = new System.Drawing.Size(121, 28);
            // 
            // toolStripSeparator1
            // 
            this.toolStripSeparator1.Name = "toolStripSeparator1";
            this.toolStripSeparator1.Size = new System.Drawing.Size(221, 6);
            // 
            // MainForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1388, 703);
            this.ContextMenuStrip = this.contextMenuStrip1;
            this.Controls.Add(this.toolStrip1);
            this.Controls.Add(this.menuStrip1);
            this.IsMdiContainer = true;
            this.MainMenuStrip = this.menuStrip1;
            this.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.Name = "MainForm";
            this.Text = "MainFrm";
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStripMenuItem posCashierToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem jeeToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem jeeToolStripMenuItem1;
        private System.Windows.Forms.ToolStripMenuItem simplePOSToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem logoutToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem posAdministratorToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem jeeToolStripMenuItem2;
        private System.Windows.Forms.ToolStripMenuItem jeeToolStripMenuItem3;
        private System.Windows.Forms.ToolStripMenuItem userAccountToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem userAccountPageToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem payrollToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem payrollApplicationToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem employeeInformationToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem employeeRegistrationPageToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem reportsToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem salesReportsToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem productReportsToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem employeesReportsToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem payrollReportsToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem userReportsToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem windowToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem tileVerticalToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem tileHorizontalToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem cascadeToolStripMenuItem;
        private System.Windows.Forms.ToolStrip toolStrip1;
        private System.Windows.Forms.ContextMenuStrip contextMenuStrip1;
        private System.Windows.Forms.ToolStripMenuItem toolStripMenuItem1;
        private System.Windows.Forms.ToolStripMenuItem toolStripMenuItem2;
        private System.Windows.Forms.ToolStripMenuItem toolStripMenuItem3;
        private System.Windows.Forms.ToolStripMenuItem toolStripMenuItem4;
        private System.Windows.Forms.ToolStripMenuItem toolStripMenuItem5;
        private System.Windows.Forms.ToolStripComboBox toolStripComboBox1;
        private System.Windows.Forms.ToolStripComboBox toolStripComboBox2;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator1;
    }
}
