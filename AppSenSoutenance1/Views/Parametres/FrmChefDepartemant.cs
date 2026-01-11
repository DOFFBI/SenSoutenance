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
    public partial class FrmChefDepartemant : Form
    {
        public FrmChefDepartemant()
        {
            InitializeComponent();
        }
        BdSenSoutenanceContexte db = new BdSenSoutenanceContexte();
       

       

        private void FrmChefDepartemant_Load_1(object sender, EventArgs e)
        {
            dgChefDepartement.DataSource = db.ChefDepartements.ToList();
            cbbDepartement.DataSource = db.Departements.ToList();
            cbbDepartement.DisplayMember = "LibelleDepartement";
            cbbDepartement.ValueMember = "IdDepartement";
        }

        private void btnAjouter_Click(object sender, EventArgs e)
        {
            ChefDepartement chefDepartement = new ChefDepartement
            {
                NomUtilisateur = txtNom.Text,
                PrenomUtilisateur = txtPrenom.Text,
                TelUtisateur = txtTel.Text,
                EmailUtilisateur = txtMail.Text,
                MotDePasse = "defaultPassword", 
                IdDepartement = int.Parse(cbbDepartement.SelectedValue.ToString())
            };

            db.ChefDepartements.Add(chefDepartement);
            db.SaveChanges();
            dgChefDepartement.DataSource = db.ChefDepartements.ToList();
        }

        private void btnModifier_Click(object sender, EventArgs e)
        {
            ChefDepartement chefDepartement = db.ChefDepartements.Find(int.Parse(dgChefDepartement.CurrentRow.Cells[0].Value.ToString()));
            chefDepartement.NomUtilisateur = txtNom.Text;
            chefDepartement.PrenomUtilisateur = txtPrenom.Text;
            chefDepartement.TelUtisateur = txtTel.Text;
            chefDepartement.EmailUtilisateur = txtMail.Text;
            chefDepartement.IdUtilisateur = int.Parse(cbbDepartement.SelectedValue.ToString());
            db.SaveChanges();
            dgChefDepartement.DataSource = db.ChefDepartements.ToList();

        }

        private void btnSupprimer_Click(object sender, EventArgs e)
        {
            ChefDepartement chefDepartement = db.ChefDepartements.Find(int.Parse(dgChefDepartement.CurrentRow.Cells[0].Value.ToString()));
            db.ChefDepartements.Remove(chefDepartement);
            db.SaveChanges();
            dgChefDepartement.DataSource = db.ChefDepartements.ToList();

        }
    }
}
