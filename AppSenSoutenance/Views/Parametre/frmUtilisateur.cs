using AppSenSoutenance.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace AppSenSoutenance.Views.Parametre
{
    public partial class frmUtilisateur : Form
    {
        public frmUtilisateur()
        {
            InitializeComponent();
        }
        BdSenSoutenanceContext db = new BdSenSoutenanceContext();

        private void frmUtilisateur_Load(object sender, EventArgs e)
        {
            dgUtilisateur.AutoGenerateColumns = true;
            dgUtilisateur.DataSource = null;
            dgUtilisateur.DataSource = db.utilisateurs.ToList();

            cbbRole.Items.AddRange(new string[]
   {
        "Admin", "Professeur", "ChefDepartement", "Candidat"
   });
            // Configurer DataGridView
            dgUtilisateur.AutoGenerateColumns = false;
            dgUtilisateur.Columns.Clear();

            dgUtilisateur.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "IdUtilisateur",
                HeaderText = "ID",
                Name = "IdUtilisateur",
                Visible = false
            });
            dgUtilisateur.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "Nom",
                HeaderText = "Nom"
            });
            dgUtilisateur.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "Prenom",
                HeaderText = "Prénom"
            });
            dgUtilisateur.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "Telephone",
                HeaderText = "Téléphone"
            });
            dgUtilisateur.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "Email",
                HeaderText = "Email"
            });
            dgUtilisateur.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "MotDePasse",
                HeaderText = "Mot de passe",
                Visible = false // masquer mot de passe
            });
            dgUtilisateur.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "Role",
                HeaderText = "Rôle"
            });

        }


        public void effacer()
        {
            txtNom.Clear();
            txtPrenom.Clear();
            txtTelephone.Clear();
            txtEmail.Clear();
            txtMdp.Clear();
            dgUtilisateur.DataSource = db.utilisateurs.ToList();
            txtNom.Focus();
            txtPrenom.Focus();

        }
       

        private void btnAdd_Click(object sender, EventArgs e)
        {

            // 🔒 Validation Email
            if (!txtEmail.Text.EndsWith("@gmail.com"))
            {
                MessageBox.Show(
                    "L'adresse email doit être de type @gmail.com",
                    "Erreur de validation",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
                txtEmail.Focus();
                return;
            }

            // 🔒 Validation Mot de passe
            if (txtMdp.Text.Length > 8)
            {
                MessageBox.Show(
                    "Le mot de passe ne doit pas dépasser 8 caractères",
                    "Erreur de validation",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
                txtMdp.Focus();
                return;
            }

           

            Utilisateur utilisateur = null;

            if (cbbRole.Text == "Admin")
            {
                utilisateur = new Admin
                {
                    Nom = txtNom.Text,
                    Prenom = txtPrenom.Text,
                    Telephone = txtTelephone.Text,
                    Email = txtEmail.Text,
                    MotDePasse = txtMdp.Text
                };
            }
            else if (cbbRole.Text == "Professeur")
            {
                utilisateur = new Professeur
                {

                    Nom = txtNom.Text,
                    Prenom = txtPrenom.Text,
                    Telephone = txtTelephone.Text,
                    Email = txtEmail.Text,
                    MotDePasse = txtMdp.Text
                };
            }
            else if (cbbRole.Text == "ChefDepartement")
            {
                utilisateur = new ChefDepartement
                {

                    Nom = txtNom.Text,
                    Prenom = txtPrenom.Text,
                    Telephone = txtTelephone.Text,
                    Email = txtEmail.Text,
                    MotDePasse = txtMdp.Text
                };
            }
            else if (cbbRole.Text == "Candidat")
            {
                utilisateur = new Candidat
                {

                    Nom = txtNom.Text,
                    Prenom = txtPrenom.Text,
                    Telephone = txtTelephone.Text,
                    Email = txtEmail.Text,
                    MotDePasse = txtMdp.Text
                   
                };
            }

            // Ajouter en base
            if (utilisateur != null)
            {
                db.utilisateurs.Add(utilisateur);
                db.SaveChanges();
                effacer();
               
            }

        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            int? id = int.Parse(dgUtilisateur.CurrentRow.Cells[0].Value.ToString());

            Utilisateur utilisateur = db.utilisateurs.Find(id);

            if (utilisateur != null)
            {
                // 🔒 Validation Email
                if (!txtEmail.Text.EndsWith("@gmail.com"))
                {
                    MessageBox.Show("L'email doit être de type @gmail.com");
                    return;
                }

                // 🔒 Validation Mot de passe
                if (txtMdp.Text.Length > 8)
                {
                    MessageBox.Show("Le mot de passe ne doit pas dépasser 8 caractères");
                    return;
                }

                utilisateur.Nom = txtNom.Text;
                utilisateur.Prenom = txtPrenom.Text;
                utilisateur.Telephone = txtTelephone.Text;
                utilisateur.Email = txtEmail.Text;
                utilisateur.MotDePasse = txtMdp.Text;

                db.SaveChanges();
                effacer();

                MessageBox.Show("Utilisateur modifié avec succès");
            }
        }

        private void btnRemove_Click(object sender, EventArgs e)
        {
            int? id = int.Parse(dgUtilisateur.CurrentRow.Cells[0].Value.ToString());

            Utilisateur utilisateur = db.utilisateurs.Find(id);

            if (utilisateur != null)
            {
                db.utilisateurs.Remove(utilisateur);
                db.SaveChanges();
                effacer();
            }
        }

        private void btnSelect_Click(object sender, EventArgs e)
        {
            
                txtNom.Text = dgUtilisateur.CurrentRow.Cells[1].Value.ToString();
                txtPrenom.Text = dgUtilisateur.CurrentRow.Cells[2].Value.ToString();
                txtTelephone.Text = dgUtilisateur.CurrentRow.Cells[3].Value.ToString();
                txtEmail.Text = dgUtilisateur.CurrentRow.Cells[4].Value.ToString();
                txtMdp.Text = "";
               

        }
    }
}
