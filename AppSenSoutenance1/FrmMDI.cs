using AppSenSoutenance1.Views.Parametres;
using Microsoft.VisualBasic.Devices;
using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace AppSenSoutenance1
{
    public partial class FrmMDI : Form
    {
        public FrmMDI()
        {
            InitializeComponent();
        }
        // Méthode pour fermer tous les formulaires enfants ouverts
        private void fermer()
        {
            Form[] charr = this.MdiChildren;

            //For each child form set the window state to Maximized 
            foreach (Form chform in charr)
            {
                //chform.WindowState = FormWindowState.Maximized;
                chform.Close();
            }
        }


        private void seDeconnecterToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FrmConnexion f = new FrmConnexion();
            f.Show();
            this.Close();
        }

        private void quitterToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void anneeAcademiqueToolStripMenuItem_Click(object sender, EventArgs e)
        {
            fermer();
            FrmAnneeAcademique f = new FrmAnneeAcademique();
            f.MdiParent = this;
            f.Show();
            f.WindowState = FormWindowState.Maximized;

        }

        private void sessionToolStripMenuItem_Click(object sender, EventArgs e)
        {
            fermer();
            FrmSession f = new FrmSession();
            f.MdiParent = this;
            f.Show();
            f.WindowState = FormWindowState.Maximized;

        }

        private void professeurToolStripMenuItem_Click(object sender, EventArgs e)
        {
            fermer();
            FrmProfesseur f = new FrmProfesseur();
            f.MdiParent = this;
            f.Show();
            f.WindowState = FormWindowState.Maximized;

        }

        private void FrmMDI_Load(object sender, EventArgs e)
        {
            Computer myComputer = new Computer();
            this.Width = myComputer.Screen.Bounds.Width;
            this.Height = myComputer.Screen.Bounds.Height;
            this.Location = new Point(0, 0);
        }

        private void departementToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FrmDepartement f = new FrmDepartement();
            f.MdiParent = this;
            f.Show();

        }

        private void chefDepartementToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FrmChefDepartemant f = new FrmChefDepartemant();
            f.MdiParent = this;
            f.Show();
        }

        private void memoireToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FrmMemoire frm = new FrmMemoire();
            frm.MdiParent = this;
            frm.Show();
        }

        private void soutenanceToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FrmSoutenance frm = new FrmSoutenance();
            frm.MdiParent = this;
            frm.Show();

        }

        private void candidatToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FrmCandidat frm = new FrmCandidat();
            frm.MdiParent = this;
            frm.Show();

        }
    }
}
