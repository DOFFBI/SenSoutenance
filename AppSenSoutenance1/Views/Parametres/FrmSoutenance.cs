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
    public partial class FrmSoutenance : Form
    {
        public FrmSoutenance()
        {
            InitializeComponent();
        }
        BdSenSoutenanceContexte bd = new BdSenSoutenanceContexte();
        private void FrmSoutenance_Load(object sender, EventArgs e)
        {
            dgSoutenance.DataSource = bd.Soutenances.ToList();
            cbbMemoire.DataSource = bd.Memoires.ToList();
            cbbMemoire.DisplayMember = "SujetMemoire";
            cbbMemoire.ValueMember = "IdMemoire";
            


        }

        private void btnAjouter_Click(object sender, EventArgs e)
        {
            Soutenance soutenance = new Soutenance
            {
                DateSoutenance = dtpDateSoutenance.Value,
                ResultatSoutenance = txtResultat.Text,
                MentionSoutenance = txtMention.Text,
                Observations = txtObservation.Text,



                LieuSoutenance = txtLieu.Text,
                IdMemoire = int.Parse(cbbMemoire.SelectedValue.ToString())
            };
            bd.Soutenances.Add(soutenance);
            bd.SaveChanges();
            dgSoutenance.DataSource = bd.Soutenances.ToList();
        }

        private void btnModifier_Click(object sender, EventArgs e)
        {
            Soutenance soutenance = bd.Soutenances.Find(int.Parse(dgSoutenance.CurrentRow.Cells[0].Value.ToString()));
            soutenance.DateSoutenance = dtpDateSoutenance.Value;
            soutenance.LieuSoutenance = txtLieu.Text;
            soutenance.ResultatSoutenance = txtResultat.Text;
            soutenance.MentionSoutenance = txtMention.Text;
            soutenance.Observations = txtObservation.Text;
            soutenance.IdMemoire = (int)cbbMemoire.SelectedValue;
            bd.SaveChanges();
            dgSoutenance.DataSource = bd.Soutenances.ToList();

        }

        private void btnSupprimer_Click(object sender, EventArgs e)
        {
            Soutenance soutenance = bd.Soutenances.Find(int.Parse(dgSoutenance.CurrentRow.Cells[0].Value.ToString()));
            bd.Soutenances.Remove(soutenance);
            bd.SaveChanges();
            dgSoutenance.DataSource = bd.Soutenances.ToList();

        }
    }
}
