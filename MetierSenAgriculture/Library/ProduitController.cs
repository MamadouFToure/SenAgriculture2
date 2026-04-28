using MetierSenAgriculture.Model;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Web;

namespace MetierSenAgriculture.Library
{
    public class ProduitController
    {
        BdSenAgricultureContext db = new BdSenAgricultureContext();

        /// <summary>
        /// Methode pour l'ajout de produit
        /// </summary>
        /// <param name="p"></param>
        /// <returns></returns>
        public bool AddProduit(Produit p)
        {
            try
            {
                db.produits.Add(p);
                db.SaveChanges();
                return true;
            }
            catch (Exception ex)
            {
            }
            return false;
        }

        /// <summary>
        /// Methode pour la modification d'un produit
        /// </summary>
        /// <param name="p"></param>
        /// <returns></returns>
        public bool EditProduit(Produit p)
        {
            try
            {
                db.Entry(p).State = EntityState.Modified;
                db.SaveChanges();
                return true;
            }
            catch (Exception ex)
            {
            }
            return false;
        }

        /// <summary>
        /// Suppression d'un produit
        /// </summary>
        /// <param name="p"></param>
        /// <returns></returns>
        public bool DeleteProduit(Produit p)
        {
            try
            {
                db.Entry(p).State = EntityState.Deleted;
                db.SaveChanges();
                return true;
            }
            catch (Exception ex)
            {
            }
            return false;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public List<Produit> GetProduits()
        {
            return db.produits.ToList();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public Produit GetProduit(int? id)
        {
            return db.produits.Find(id);
        }
    }
}