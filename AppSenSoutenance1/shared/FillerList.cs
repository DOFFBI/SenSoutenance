using AppSenSoutenance1.models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AppSenSoutenance1.shared
{
    public class FillerList
    {
        BdSenSoutenanceContexte db = new BdSenSoutenanceContexte();
        public List<ListItem> FillAnneeAcademique()
            {
            List<ListItem> laliste = new List<ListItem>();
            var liste = db.AnneeAcademiques.ToList();
            laliste.Add(new ListItem
            { 
                Value = null,
                Text = "Sélectionner"
            });
            foreach (var t in liste)
            {
                var item = new ListItem
                {
                    Value = t.AnneeAcademiqueId.ToString(),
                    Text = t.LibelleAnneeAcademique.ToString()
                };
                laliste.Add(item);
            }
            return laliste;


        }
    }
}
