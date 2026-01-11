using AppSenSoutenance.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ZstdSharp.Unsafe;

namespace AppSenSoutenance.Shared
{
    public class FillerList
    {

        BdSenSoutenanceContext db = new BdSenSoutenanceContext();

        //Remplir la liste des Année Académique 
        public List<ListItem> fillAnneeAcademique()
        {
            List<ListItem> laListe = new List<ListItem>();
            var liste = db.AnneeAcademiques.ToList();
            laListe.Add(new ListItem
            {
                Value = null,
                Text = "Selectionner"
            });

            foreach (var t in liste)
            {
                var item = new ListItem
                {
                    Value = t.IdAnneeAcademique.ToString(),
                    Text = t.LibelleAnneeAcademique.ToString()
                };
                laListe.Add(item);
            }
            return laListe;
        }

    }
}
