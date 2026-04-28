using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AppSenAgriculture.Models
{
    public class Stock
    {
        [Key]
        public int IdStock { get; set; }  
    
        public DateTime Date { get; set; }

        public DateTime DatePaiment { get; set; }

        public DateTime DateSortieStock { get; set; }

        public double Qte { get; set; }
        public double PU { get; set; }
        public int IdProduit { get; set; }
        [ForeignKey("IdProduit")]
        public virtual Produit Produit { get; set; }
    }
}
