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
    public partial class FrmCandidat : Form
    {
        public FrmCandidat()
        {
            InitializeComponent();
        }
        BdSenSoutenanceContexte db = new BdSenSoutenanceContexte();
        private void FrmCandidat_Load(object sender, EventArgs e)
        {
            dgCandidat.DataSource = db.Candidats.ToList();


        }

        private void btnAjouter_Click(object sender, EventArgs e)
        {
            Candidat candidat = new Candidat
            {
                NomUtilisateur = txtNom.Text,
                PrenomUtilisateur = txtPrenom.Text,
                TelUtisateur = txtTel.Text,
                EmailUtilisateur = txtMail.Text,
                MatriculeCandidat = txtMatricule.Text,
                MotDePasse = "defaultPassword"
            };
            db.Candidats.Add(candidat);
            db.SaveChanges();
            dgCandidat.DataSource = db.Candidats.ToList();

        }

        private void btnModifier_Click(object sender, EventArgs e)
        {
            Candidat candidat = db.Candidats.Find(int.Parse(dgCandidat.CurrentRow.Cells[0].Value.ToString()));
            candidat.NomUtilisateur = txtNom.Text;
            candidat.PrenomUtilisateur = txtPrenom.Text;
            candidat.TelUtisateur = txtTel.Text;
            candidat.EmailUtilisateur = txtMail.Text;
            candidat.MatriculeCandidat = txtMatricule.Text;
            db.SaveChanges();
            dgCandidat.DataSource = db.Candidats.ToList();

        }

        private void btnSupprimer_Click(object sender, EventArgs e)
        {
            Candidat candidat = db.Candidats.Find(int.Parse(dgCandidat.CurrentRow.Cells[0].Value.ToString()));
            db.Candidats.Remove(candidat);
            db.SaveChanges();
            dgCandidat.DataSource = db.Candidats.ToList();

        }
    }
}
