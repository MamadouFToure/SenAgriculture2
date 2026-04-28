using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AppSenAgriculture.Models
{
    public class Agriculteur : Utilisateur
    {
        [MaxLength(20)]
        public string NineaAgriculteur { get; set; }

        [MaxLength(30)]
        public string RccmAgriculteur { get; set; }

        [MaxLength(200)]
        public string ExploitationAgriculteur { get; set; }

        [MaxLength(200)]
        public string LocalisationAgriculteur { get; set; }

        public double? SuperficieAgriculteur { get; set; }

        [MaxLength(80)]
        public string TypeAgriculteur { get; set; }

        public int? RegionId { get; set; }
        [ForeignKey("RegionId")]
        public virtual Region Region { get; set; }

        public int? DepartementId { get; set; }
        [ForeignKey("DepartementId")]
        public virtual Departement Departement { get; set; }

        public int? CommuneId { get; set; }
        [ForeignKey("CommuneId")]
        public virtual Commune Commune { get; set; }

        public virtual ICollection<Produit> Produits { get; set; }
        public virtual ICollection<Champ> Champs { get; set; }
    }
}
