using MySql.Data.EntityFramework;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Web;

namespace MetierSenAgriculture.Model
{
    [DbConfigurationType(typeof(MySqlEFConfiguration))]
    public class BdSenAgricultureContext : DbContext
    {
        public BdSenAgricultureContext() : base("conn") { }
        public DbSet<Produit> produits { get; set; }
    }
}