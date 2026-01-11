using AppSenSoutenance1.models;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;


namespace AppSenSoutenance1.Views.Parametres
{
    public partial class FrmMemoire : Form
    {
        public FrmMemoire()
        {
            InitializeComponent();
        }
        BdSenSoutenanceContexte db = new BdSenSoutenanceContexte();
        private void Memoire_Load(object sender, EventArgs e)
        {
            dgMemoire.DataSource = db.Memoires.ToList();
            cbbAnneeAcademique.DataSource = db.AnneeAcademiques.ToList();
            cbbAnneeAcademique.DisplayMember = "LibelleAnneeAcademique";
            cbbAnneeAcademique.ValueMember = "AnneeAcademiqueId";
            cbbSession.DataSource = db.sessions.ToList();
            cbbSession.DisplayMember = "LibelleSession";
            cbbSession.ValueMember = "IdSession";


        }

        private void btnAjouter_Click(object sender, EventArgs e)
        {
            // Correction : Utiliser le type complet pour éviter le conflit de nom avec la classe du formulaire
            AppSenSoutenance1.models.Memoire memoire = new AppSenSoutenance1.models.Memoire
            {
                SujetMemoire = txtSujet.Text,
                DocumentMemoire = txtDocument.Text != "" ? Encoding.ASCII.GetBytes(txtDocument.Text) : null,
                AnneeAcademiqueId = (int)cbbAnneeAcademique.SelectedValue,
                IdSession = (int)cbbSession.SelectedValue

            };
            db.Memoires.Add(memoire);
            db.SaveChanges();
            dgMemoire.DataSource = db.Memoires.ToList();

        }

        private void btnModifier_Click(object sender, EventArgs e)
        {
            // Correction : Utiliser le type complet pour éviter le conflit de nom avec la classe du formulaire
            AppSenSoutenance1.models.Memoire memoire = db.Memoires.Find(int.Parse(dgMemoire.CurrentRow.Cells[0].Value.ToString()));
            memoire.SujetMemoire = txtSujet.Text;
            memoire.AnneeAcademiqueId = (int)cbbAnneeAcademique.SelectedValue;
            memoire.IdSession = (int)cbbSession.SelectedValue;
            db.SaveChanges();
            dgMemoire.DataSource = db.Memoires.ToList();
        }

        private void btnSupprimer_Click(object sender, EventArgs e)
        {
            // Correction : Utiliser le type complet pour éviter le conflit de nom avec la classe du formulaire
            AppSenSoutenance1.models.Memoire memoire = db.Memoires.Find(int.Parse(dgMemoire.CurrentRow.Cells[0].Value.ToString()));
            db.Memoires.Remove(memoire);
            db.SaveChanges();
            dgMemoire.DataSource = db.Memoires.ToList();
        }

        private void btnParcourir_Click(object sender, EventArgs e)
        {
            Memoire memoire = new Memoire();
            OpenFileDialog openFileDialog = new OpenFileDialog();
            if (openFileDialog.ShowDialog() == DialogResult.OK)
            {
                string filePath = openFileDialog.FileName;
                txtDocument.Text = filePath;
            }

    }
}
}

