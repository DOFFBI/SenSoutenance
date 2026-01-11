using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AppSenSoutenance1.models
{
    public class AnneeAcademique
    {
        [Key]
        public int AnneeAcademiqueId { get; set; }
        [Required, MaxLength(10)]
        public string LibelleAnneeAcademique { get; set; }
        [Required]
        public int AnneeAcademiqueVal { get; set; }
    }
}
