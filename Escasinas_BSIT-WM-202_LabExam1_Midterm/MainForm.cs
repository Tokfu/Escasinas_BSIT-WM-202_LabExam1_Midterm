using System;
using System.Windows.Forms;

namespace MDIProject
{
    public partial class MainForm : Form
    {
        public MainForm()
        {
            InitializeComponent();
        }

        private void jeeToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Example2 newMDIChild = new Example2();
            newMDIChild.MdiParent = this;
            newMDIChild.Show();
        }

        private void jeeToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            Example4 newMDIChild = new Example4();
            newMDIChild.MdiParent = this;
            newMDIChild.Show();
        }

        private void simplePOSToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Example1 newMDIChild = new Example1();
            newMDIChild.MdiParent = this;
            newMDIChild.Show();
        }

        private void logoutToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void jeeToolStripMenuItem2_Click(object sender, EventArgs e)
        {
            POS_Admin posAdmin = new POS_Admin();
            posAdmin.MdiParent = this;
            posAdmin.Show();
        }

        private void jeeToolStripMenuItem3_Click(object sender, EventArgs e)
        {
            OrderingPOS_Admin orderAdmin = new OrderingPOS_Admin();
            orderAdmin.MdiParent = this;
            orderAdmin.Show();
        }

        private void userAccountPageToolStripMenuItem_Click(object sender, EventArgs e)
        {
            User_AccountFrm newMDIChild = new User_AccountFrm();
            newMDIChild.MdiParent = this;
            newMDIChild.Show();
        }

        private void payrollApplicationToolStripMenuItem_Click(object sender, EventArgs e)
        {
            PayrollFrm newMDIChild = new PayrollFrm();
            newMDIChild.MdiParent = this;
            newMDIChild.Show();
        }

        private void employeeRegistrationPageToolStripMenuItem_Click(object sender, EventArgs e)
        {
            EmployeeRegFrm newMDIChild = new EmployeeRegFrm();
            newMDIChild.MdiParent = this;
            newMDIChild.Show();
        }

        private void salesReportsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            SalesReportFrm newMDIChild = new SalesReportFrm();
            newMDIChild.MdiParent = this;
            newMDIChild.Show();
        }

        private void productReportsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ProductReportFrm newMDIChild = new ProductReportFrm();
            newMDIChild.MdiParent = this;
            newMDIChild.Show();
        }

        private void employeesReportsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            EmployeesReportFrm newMDIChild = new EmployeesReportFrm();
            newMDIChild.MdiParent = this;
            newMDIChild.Show();
        }

        private void payrollReportsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            PayrollReportFrm newMDIChild = new PayrollReportFrm();
            newMDIChild.MdiParent = this;
            newMDIChild.Show();
        }

        private void userReportsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            UserReportFrm newMDIChild = new UserReportFrm();
            newMDIChild.MdiParent = this;
            newMDIChild.Show();
        }

        private void tileVerticalToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.LayoutMdi(MdiLayout.TileVertical);
        }

        private void tileHorizontalToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.LayoutMdi(MdiLayout.TileHorizontal);
        }

        private void cascadeToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.LayoutMdi(MdiLayout.Cascade);
        }
    }
}
