using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.ComponentModel.DataAnnotations;

namespace MetierSenAgriculture.Model
{
    public class Produit
    {
        [Key]
        public int IdProduit {  get; set; }
        [Required, MaxLength(100)]
        public string NomProduit { get; set; }
        [Required, MaxLength(100)]
        public string DescriptionProduit { get; set; }

        [Required]
        public float? PrixUnitaireProduit { get; set; }
    }
}