using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace FrontSenAgriculture
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        ServiceSenAgriculture.Service1Client service = new ServiceSenAgriculture.Service1Client();
        private void Form1_Load(object sender, EventArgs e)
        {
            Effacer();

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void Effacer()
        {
            txtPU.Text = string.Empty;
            txtNom.Text = string.Empty;
            txtDescription.Text = string.Empty;
            dgProduit.DataSource = service.GetProduits();
            txtNom.Focus();
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            ServiceSenAgriculture.Produit p = new ServiceSenAgriculture.Produit();
            p.NomProduit = txtNom.Text;
            p.DescriptionProduit = txtDescription.Text;
            p.PrixUnitaireProduit = float.Parse(txtPU.Text);
            service.AddProduit(p);
            Effacer();
        }
    }
}
