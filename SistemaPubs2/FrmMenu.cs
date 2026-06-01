using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SistemaPubs2
{
    public partial class FrmMenu : Form
    {
        public FrmMenu()
        {
            InitializeComponent();
        }

        private void authorsToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void authorsToolStripMenuItem_Click_1(object sender, EventArgs e)
        {
            FrmAuthors frm = new FrmAuthors();
            frm.MdiParent = this;
            frm.Show();
        }

        private void toolStripMenuItem1_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void toolStripMenuItem2_Click(object sender, EventArgs e)
        {
            FrmPublishers frm = new FrmPublishers();
            frm.MdiParent = this;
            frm.Show();
        }

        private void toolStripMenuItem3_Click(object sender, EventArgs e)
        {
            FrmTitles frm = new FrmTitles();
            frm.MdiParent = this;
            frm.Show();
        }

        private void toolStripMenuItem4_Click(object sender, EventArgs e)
        {
            FrmStores frm = new FrmStores();
            frm.MdiParent = this;
            frm.Show();
        }

        private void toolStripMenuItem5_Click(object sender, EventArgs e)
        {
            FrmSales frm = new FrmSales();
            frm.MdiParent = this;
            frm.Show();
        }

        private void toolStripMenuItem6_Click(object sender, EventArgs e)
        {
            FrmEmpleoyee frm = new FrmEmpleoyee();
            frm.MdiParent = this;
            frm.Show();
        }

        private void toolStripMenuItem7_Click(object sender, EventArgs e)
        {
            FrmJobs frm = new FrmJobs();
            frm.MdiParent = this;
            frm.Show();
        }

        private void toolStripMenuItem8_Click(object sender, EventArgs e)
        {
            FrmsDiscounts frm = new FrmsDiscounts();
            frm.MdiParent = this;
            frm.Show();
        }

        private void toolStripMenuItem9_Click(object sender, EventArgs e)
        {
            FrmRoysched frm = new FrmRoysched();
            frm.MdiParent = this;
            frm.Show();
        }

        private void toolStripMenuItem10_Click(object sender, EventArgs e)
        {
            FrmPubinfo frm = new FrmPubinfo();
            frm.MdiParent = this;
            frm.Show();
        }

        private void toolStripMenuItem11_Click(object sender, EventArgs e)
        {
            FrmTitleauthor frm = new FrmTitleauthor();
            frm.MdiParent = this;
            frm.Show();
        }
    }
}

