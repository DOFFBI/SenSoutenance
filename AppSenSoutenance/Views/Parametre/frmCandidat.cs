using AppSenSoutenance.Models;
using System;
using System.Linq;
using System.Windows.Forms;

namespace AppSenSoutenance.Views.Parametre
{
    public partial class frmCandidat : Form
    {
        BdSenSoutenanceContext db = new BdSenSoutenanceContext();

        public frmCandidat()
        {
            InitializeComponent();
        }

        private void frmCandidat_Load(object sender, EventArgs e)
        {
            ChargerCandidats();
        }

        private void ChargerCandidats()
        {
            var listeCandidats = db.utilisateurs.OfType<Candidat>().ToList();

            dgCandidat.AutoGenerateColumns = false;
            dgCandidat.Columns.Clear();

            dgCandidat.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "IdUtilisateur",
                HeaderText = "ID",
                Name = "IdUtilisateur",
                Visible = false
            });
            dgCandidat.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "Nom",
                HeaderText = "Nom"
            });
            dgCandidat.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "Prenom",
                HeaderText = "Prénom"
            });
            dgCandidat.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "Telephone",
                HeaderText = "Téléphone"
            });
            dgCandidat.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "Email",
                HeaderText = "Email"
            });
            dgCandidat.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "MotDePasse",
                HeaderText = "Mot de passe",
                Visible = false
            });
            dgCandidat.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "MatriculeCandidat",
                HeaderText = "Matricule",
                Name = "MatriculeCandidat"
            });

            dgCandidat.DataSource = listeCandidats;
        }

        private void effacer()
        {
            txtNom.Clear();
            txtPrenom.Clear();
            txtTelephone.Clear();
            txtEmail.Clear();
            txtMdp.Clear();
            txtMatricule.Clear();
            ChargerCandidats();
            txtNom.Focus();
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (!txtEmail.Text.EndsWith("@gmail.com"))
            {
                MessageBox.Show("L'adresse email doit être de type @gmail.com");
                txtEmail.Focus();
                return;
            }
            if (txtMdp.Text.Length > 8)
            {
                MessageBox.Show("Le mot de passe ne doit pas dépasser 8 caractères");
                txtMdp.Focus();
                return;
            }
            if (string.IsNullOrWhiteSpace(txtMatricule.Text))
            {
                MessageBox.Show("Le matricule est obligatoire");
                txtMatricule.Focus();
                return;
            }

            Candidat candidat = new Candidat
            {
                Nom = txtNom.Text,
                Prenom = txtPrenom.Text,
                Telephone = txtTelephone.Text,
                Email = txtEmail.Text,
                MotDePasse = txtMdp.Text,
                MatriculeCandidat = txtMatricule.Text
            };

            db.utilisateurs.Add(candidat);
            db.SaveChanges();
            effacer();
        }

        private void btnSelect_Click(object sender, EventArgs e)
        {
            if (dgCandidat.CurrentRow != null)
            {
                txtNom.Text = dgCandidat.CurrentRow.Cells["NomUtilisateur"].Value.ToString();
                txtPrenom.Text = dgCandidat.CurrentRow.Cells["PrenomUtilisateur"].Value.ToString();
                txtTelephone.Text = dgCandidat.CurrentRow.Cells["TelUtilisateur"].Value.ToString();
                txtEmail.Text = dgCandidat.CurrentRow.Cells["EmailUtilisateur"].Value.ToString();
                txtMdp.Text = "";
                txtMatricule.Text = dgCandidat.CurrentRow.Cells["MatriculeCandidat"].Value.ToString();
            }
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (dgCandidat.CurrentRow != null)
            {
                int id = int.Parse(dgCandidat.CurrentRow.Cells["IdUtilisateur"].Value.ToString());
                Candidat candidat = db.utilisateurs.OfType<Candidat>().FirstOrDefault(c => c.IdUtilisateur == id);

                if (candidat != null)
                {
                    if (!txtEmail.Text.EndsWith("@gmail.com"))
                    {
                        MessageBox.Show("L'adresse email doit être de type @gmail.com");
                        return;
                    }
                    if (txtMdp.Text.Length > 8)
                    {
                        MessageBox.Show("Le mot de passe ne doit pas dépasser 8 caractères");
                        return;
                    }
                    if (string.IsNullOrWhiteSpace(txtMatricule.Text))
                    {
                        MessageBox.Show("Le matricule est obligatoire");
                        return;
                    }

                    candidat.Nom = txtNom.Text;
                    candidat.Prenom = txtPrenom.Text;
                    candidat.Telephone = txtTelephone.Text;
                    candidat.Email = txtEmail.Text;
                    candidat.MotDePasse = txtMdp.Text;
                    candidat.MatriculeCandidat = txtMatricule.Text;

                    db.SaveChanges();
                    effacer();
                }
            }
        }

        private void btnRemove_Click(object sender, EventArgs e)
        {
            if (dgCandidat.CurrentRow != null)
            {
                int id = int.Parse(dgCandidat.CurrentRow.Cells["IdUtilisateur"].Value.ToString());
                Candidat candidat = db.utilisateurs.OfType<Candidat>().FirstOrDefault(c => c.IdUtilisateur == id);

                if (candidat != null)
                {
                    db.utilisateurs.Remove(candidat);
                    db.SaveChanges();
                    effacer();
                }
            }
        }
    }
}
