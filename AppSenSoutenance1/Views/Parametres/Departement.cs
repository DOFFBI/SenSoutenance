using AppSenSoutenance1.models;
using System;
using System.Linq;
using System.Windows.Forms;

namespace AppSenSoutenance1.Views.Parametres
{
    public partial class FrmDepartement : Form
    {
        BdSenSoutenanceContexte db = new BdSenSoutenanceContexte();

        public FrmDepartement()
        {
            InitializeComponent();
        }

        private void FrmDepartement_Load(object sender, EventArgs e)
        {
           dgDepartement.DataSource = db.Departements.ToList();

        }

       

        private void btnAjouter_Click(object sender, EventArgs e)
        {
            

            Departement departement = new Departement
            {
                LibelleDepartement = txtDepartement.Text

            };

            db.Departements.Add(departement);
            db.SaveChanges();
            dgDepartement.DataSource = db.Departements.ToList();

             
        }

        private void btnModifier_Click(object sender, EventArgs e)
        {
           
          Departement departement = db.Departements.Find(int.Parse(dgDepartement.CurrentRow.Cells[0].Value.ToString()));
            departement.LibelleDepartement = txtDepartement.Text;
            db.SaveChanges();
            dgDepartement.DataSource = db.Departements.ToList();
            

        }

        private void btnSupprimer_Click(object sender, EventArgs e)
        {
         Departement departement = db.Departements.Find(int.Parse(dgDepartement.CurrentRow.Cells[0].Value.ToString()));
            db.Departements.Remove(departement);
            db.SaveChanges();
            dgDepartement.DataSource = db.Departements.ToList();


            
        }

      
    }
}