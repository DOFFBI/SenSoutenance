using MySql.Data.EntityFramework;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AppSenSoutenance1.models
{
    [DbConfigurationType(typeof(MySqlEFConfiguration))]
    public class BdSenSoutenanceContexte:DbContext
    {
        public BdSenSoutenanceContexte() : base("name=connBdSenSoutenanceContexte")
        {
        }
        public DbSet<AnneeAcademique> AnneeAcademiques { get; set; }
        public DbSet<Memoire> Memoires { get; set; }
        public DbSet<Session> sessions { get; set; }
        public DbSet<Soutenance> Soutenances { get; set; }
        public DbSet<Utilisateur> Utilisateurs { get; set; }
        public DbSet<Candidat> Candidats { get; set; }
        public DbSet<Professeur> Professeurs { get; set; }
        public DbSet<ChefDepartement> ChefDepartements { get; set; }
        public DbSet<Departement> Departements { get; set; }

        public DbSet<Admin> Admins { get; set; }
        public object Departement { get; internal set; }
    }
}
