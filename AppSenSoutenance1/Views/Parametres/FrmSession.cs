using AppSenSoutenance1.models;
using AppSenSoutenance1.shared;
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
    public partial class FrmSession : Form
    {
        public FrmSession()
        {
            InitializeComponent();
        }
        BdSenSoutenanceContexte db = new BdSenSoutenanceContexte();
        FillerList filler = new FillerList();
        private void FrmSession_Load(object sender, EventArgs e)
        {
            Effacer();



        }

        private void btnAjouter_Click(object sender, EventArgs e)
        {
            Session session = new Session();
            session.LibelleSession = txtSession.Text;
            session.AnneeAcademiqueId = int.Parse(cbbAnneeAcademique.SelectedValue.ToString());

            
            db.sessions.Add(session);
            db.SaveChanges();
            Effacer();

        }

        private void Effacer()
        {
            txtSession.Clear();
            cbbAnneeAcademique.SelectedValue = "";
            dgSession.DataSource = db.sessions.ToList();
            cbbAnneeAcademique.DataSource = filler.FillAnneeAcademique();
            cbbAnneeAcademique.DisplayMember = "Text";

            cbbAnneeAcademique.ValueMember = "Value";
            txtSession.Focus();

        }

        private void btnSelectionner_Click(object sender, EventArgs e)
        {
            int? id = int.Parse(dgSession.CurrentRow.Cells[0].Value.ToString());
            Session session = db.sessions.Find(id);
            txtSession.Text = session.LibelleSession;
            cbbAnneeAcademique.SelectedValue = session.AnneeAcademiqueId;

        }

        private void btnModifier_Click(object sender, EventArgs e)
        {
            int? id = int.Parse(dgSession.CurrentRow.Cells[0].Value.ToString());
            Session session = db.sessions.Find(id);
            session.LibelleSession = txtSession.Text;
            session.AnneeAcademiqueId = int.Parse(cbbAnneeAcademique.SelectedValue.ToString());
            db.SaveChanges();
            Effacer();

        }

        private void btnSupprimer_Click(object sender, EventArgs e)
        {
            int? id = int.Parse(dgSession.CurrentRow.Cells[0].Value.ToString());
            Session session = db.sessions.Find(id);
            db.sessions.Remove(session);
            db.SaveChanges();
            Effacer();
        }

        private void btbSearch_Click(object sender, EventArgs e)
        {
            var Liste = db.sessions.ToList();

            if (!string.IsNullOrEmpty(txtRsession.Text))
            {
                Liste = Liste.Where(s => s.LibelleSession.Contains(txtRsession.Text)).ToList();
            }

           if(txtRanneeAcademique.Text!="")
            {
                Liste = Liste.Where(s => s.AnneeAcademique.LibelleAnneeAcademique.Contains(txtRanneeAcademique.Text)).ToList();
            }




            dgSession.DataSource = Liste;
        }
    }
}
