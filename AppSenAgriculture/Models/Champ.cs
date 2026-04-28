using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AppSenAgriculture.Models
{
    public class Champ
    {
        [Key]
        public int IdChamp { get; set; }
        [Required, MaxLength(200)]
        public string NomChamp { get; set; }
        public double Superficie { get; set; }
        public double Latitude { get; set; }
        public double Longitude { get; set; }

        public int AgriculteurId { get; set; }
        [ForeignKey("AgriculteurId")]
        public virtual Agriculteur Agriculteur { get; set; }


    }
}
