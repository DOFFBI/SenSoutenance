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
    public partial class FrmProfesseur : Form
    {
        public FrmProfesseur()
        {
            InitializeComponent();
        }
        BdSenSoutenanceContexte db = new BdSenSoutenanceContexte();

        private void FrmProfesseur_Load(object sender, EventArgs e)
        {
            dgProfesseur.DataSource = db.Professeurs.ToList();


        }

        private void btnAjouter_Click(object sender, EventArgs e)
        {
            Professeur professeur = new Professeur
            {
                NomUtilisateur = txtNom.Text,
                PrenomUtilisateur = txtPrenom.Text,
                TelUtisateur = txtTel.Text,
                EmailUtilisateur = txtMail.Text,
                SpecialiteProfesseur = txtSpecialite.Text,
                MotDePasse = "defaultPassword"
            };
            db.Professeurs.Add(professeur);
            db.SaveChanges();
            dgProfesseur.DataSource = db.Professeurs.ToList();

        }

        private void btnModifier_Click(object sender, EventArgs e)
        {
            Professeur professeur = db.Professeurs.Find(int.Parse(dgProfesseur.CurrentRow.Cells[0].Value.ToString()));
            professeur.NomUtilisateur = txtNom.Text;
            professeur.PrenomUtilisateur = txtPrenom.Text;
            professeur.TelUtisateur = txtTel.Text;
            professeur.EmailUtilisateur = txtMail.Text;
            professeur.SpecialiteProfesseur = txtSpecialite.Text;
            db.SaveChanges();
            dgProfesseur.DataSource = db.Professeurs.ToList();

        }

        private void btnSupprimer_Click(object sender, EventArgs e)
        {
            Professeur professeur = db.Professeurs.Find(int.Parse(dgProfesseur.CurrentRow.Cells[0].Value.ToString()));
            db.Professeurs.Remove(professeur);
            db.SaveChanges();
            dgProfesseur.DataSource = db.Professeurs.ToList();

        }
    }
}
