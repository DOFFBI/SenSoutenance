using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AppSenSoutenance.Models
{
    public class Utilisateur
    {
        [Key]
        public int IdUtilisateur { get; set; }


        [Required , MaxLength(80)]
        public string Nom { get; set; }


        [Required, MaxLength(80)]
        public string Prenom { get; set; }


        [Required, MaxLength(15)]
        public string Telephone { get; set; }

        [Required, MaxLength(80), DataType(DataType.EmailAddress)]
        public string Email { get; set; }

        [Required, MaxLength(300)]
        public string MotDePasse { get; set; }

        [NotMapped]
        public string Role
        {
            get
            {
                if (this is Admin) return "Admin";
                if (this is Professeur) return "Professeur";
                if (this is ChefDepartement) return "ChefDepartement";
                if (this is Candidat) return "Candidat";
                return "Utilisateur";
            }
        }
    }
}
