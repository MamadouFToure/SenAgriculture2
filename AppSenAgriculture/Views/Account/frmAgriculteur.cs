using AppSenAgriculture.Models;
using AppSenAgriculture.Security;
using System;
using System.Linq;
using System.Windows.Forms;

namespace AppSenAgriculture.Views.Account
{
    public partial class frmAgriculteur : Form
    {
        BdSenAgricultureContext db = new BdSenAgricultureContext();
        private Agriculteur agriculteurSelectionne = null;

        public frmAgriculteur()
        {
            InitializeComponent();
        }

        private void frmAgriculteur_Load(object sender, EventArgs e)
        {
            ChargerComboBox();
            ChargerAgriculteurs();
        }

       

        private void ChargerComboBox()
        {
            cbbRegion.DataSource = db.Regions.ToList();
            cbbRegion.DisplayMember = "NomRegion";
            cbbRegion.ValueMember = "IdRegion";
            cbbRegion.SelectedIndex = -1;

            cbbDepartement.DataSource = db.Departements.ToList();
            cbbDepartement.DisplayMember = "Nom";
            cbbDepartement.ValueMember = "IdDepartement";
            cbbDepartement.SelectedIndex = -1;

            cbbCommune.DataSource = db.Communes.ToList();
            cbbCommune.DisplayMember = "NomCommune";
            cbbCommune.ValueMember = "IdCommune";
            cbbCommune.SelectedIndex = -1;
        }

        private void ChargerAgriculteurs()
        {
            dgAgriculteurs.DataSource = db.Agriculteurs.Select(a => new
            {
                a.IdUtilisateur,
                a.NomCompletUtilisateur,
                a.IdentifiantUtilisateur,
                a.TypeAgriculteur,
                a.TelUtilisateur,
                a.EmailUtilisateur,
                Region = a.Region != null ? a.Region.NomRegion : "",
                Departement = a.Departement != null ? a.Departement.Nom : "",
                Commune = a.Commune != null ? a.Commune.NomCommune : ""
            }).ToList();
        }

        /// <summary>
        /// effacer champ
        /// </summary>
        private void EffacerChamps()
        {
            txtNomComplet.Clear();
            txtAdresse.Clear();
            txtEmail.Clear();
            txtTelephone.Clear();
            txtIdentifiant.Clear();
            txtNinea.Clear();
            txtRccm.Clear();
            txtExploitation.Clear();
            txtLocalisation.Clear();
            txtSuperficie.Clear();
            txtType.Clear();
            cbbRegion.SelectedIndex = -1;
            cbbDepartement.SelectedIndex = -1;
            cbbCommune.SelectedIndex = -1;
            agriculteurSelectionne = null;
            ChargerAgriculteurs();
            txtNomComplet.Focus();
        }

        /// <summary>
        /// permet d'ajouter
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void btnAjouter_Click(object sender, EventArgs e)
        {
            //  Validation des champs obligatoires
            if (string.IsNullOrWhiteSpace(txtNomComplet.Text))
            {
                MessageBox.Show("Le nom complet est obligatoire.", "Erreur",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtNomComplet.Focus();
                return;
            }
            if (string.IsNullOrWhiteSpace(txtIdentifiant.Text))
            {
                MessageBox.Show("L'identifiant est obligatoire.", "Erreur",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtIdentifiant.Focus();
                return;
            }
            if (string.IsNullOrWhiteSpace(txtEmail.Text))
            {
                MessageBox.Show("L'email est obligatoire.", "Erreur",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtEmail.Focus();
                return;
            }
            if (string.IsNullOrWhiteSpace(txtTelephone.Text))
            {
                MessageBox.Show("Le téléphone est obligatoire.", "Erreur",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtTelephone.Focus();
                return;
            }

            try
            {
                string tempPassword = PasswordSecurity.GenerateTemporaryPassword();

                Agriculteur a = new Agriculteur();
                a.MotDePasseUtilisateur = PasswordSecurity.HashPassword(tempPassword);
                a.NomCompletUtilisateur = txtNomComplet.Text.Trim();
                a.AdresseUtilisateur = txtAdresse.Text.Trim();
                a.EmailUtilisateur = txtEmail.Text.Trim();
                a.TelUtilisateur = txtTelephone.Text.Trim();
                a.IdentifiantUtilisateur = txtIdentifiant.Text.Trim();
                a.NineaAgriculteur = txtNinea.Text.Trim();
                a.RccmAgriculteur = txtRccm.Text.Trim();
                a.ExploitationAgriculteur = txtExploitation.Text.Trim();
                a.LocalisationAgriculteur = txtLocalisation.Text.Trim();
                double.TryParse(txtSuperficie.Text, out double sup);
                a.SuperficieAgriculteur = sup;
                a.TypeAgriculteur = txtType.Text.Trim();

                if (cbbRegion.SelectedValue != null)
                    a.RegionId = (int)cbbRegion.SelectedValue;
                if (cbbDepartement.SelectedValue != null)
                    a.DepartementId = (int)cbbDepartement.SelectedValue;
                if (cbbCommune.SelectedValue != null)
                    a.CommuneId = (int)cbbCommune.SelectedValue;

                db.Agriculteurs.Add(a);
                db.SaveChanges();

                MessageBox.Show("Agriculteur ajouté avec succès.\nMot de passe temporaire : " + tempPassword,
                    "Succès", MessageBoxButtons.OK, MessageBoxIcon.Information);
                EffacerChamps();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erreur : " + ex.Message + "\n\n" + ex.InnerException?.Message,
                    "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// permet de selectionner
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void btnSelectionner_Click(object sender, EventArgs e)
        {
            if (dgAgriculteurs.SelectedRows.Count == 0)
            {
                MessageBox.Show("Veuillez sélectionner un agriculteur dans la liste.",
                    "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            int id = (int)dgAgriculteurs.SelectedRows[0].Cells["IdUtilisateur"].Value;
            agriculteurSelectionne = db.Agriculteurs.Find(id);

            if (agriculteurSelectionne != null)
            {
                txtNomComplet.Text = agriculteurSelectionne.NomCompletUtilisateur;
                txtAdresse.Text = agriculteurSelectionne.AdresseUtilisateur;
                txtEmail.Text = agriculteurSelectionne.EmailUtilisateur;
                txtTelephone.Text = agriculteurSelectionne.TelUtilisateur;
                txtIdentifiant.Text = agriculteurSelectionne.IdentifiantUtilisateur;
                txtNinea.Text = agriculteurSelectionne.NineaAgriculteur;
                txtRccm.Text = agriculteurSelectionne.RccmAgriculteur;
                txtExploitation.Text = agriculteurSelectionne.ExploitationAgriculteur;
                txtLocalisation.Text = agriculteurSelectionne.LocalisationAgriculteur;
                txtSuperficie.Text = agriculteurSelectionne.SuperficieAgriculteur.ToString();
                txtType.Text = agriculteurSelectionne.TypeAgriculteur;

                cbbRegion.SelectedValue = agriculteurSelectionne.RegionId ?? 0;
                cbbDepartement.SelectedValue = agriculteurSelectionne.DepartementId ?? 0;
                cbbCommune.SelectedValue = agriculteurSelectionne.CommuneId ?? 0;

                MessageBox.Show("Agriculteur sélectionné avec succès !",
                    "Sélection", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void btnModifier_Click(object sender, EventArgs e)
        {
            if (agriculteurSelectionne == null)
            {
                MessageBox.Show("Veuillez d'abord sélectionner un agriculteur.",
                    "Attention", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (string.IsNullOrWhiteSpace(txtNomComplet.Text))
            {
                MessageBox.Show("Le nom complet est obligatoire.", "Erreur",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtNomComplet.Focus();
                return;
            }
            if (string.IsNullOrWhiteSpace(txtIdentifiant.Text))
            {
                MessageBox.Show("L'identifiant est obligatoire.", "Erreur",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtIdentifiant.Focus();
                return;
            }
            if (string.IsNullOrWhiteSpace(txtEmail.Text))
            {
                MessageBox.Show("L'email est obligatoire.", "Erreur",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtEmail.Focus();
                return;
            }
            if (string.IsNullOrWhiteSpace(txtTelephone.Text))
            {
                MessageBox.Show("Le téléphone est obligatoire.", "Erreur",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtTelephone.Focus();
                return;
            }

            try
            {
                agriculteurSelectionne.NomCompletUtilisateur = txtNomComplet.Text.Trim();
                agriculteurSelectionne.AdresseUtilisateur = txtAdresse.Text.Trim();
                agriculteurSelectionne.EmailUtilisateur = txtEmail.Text.Trim();
                agriculteurSelectionne.TelUtilisateur = txtTelephone.Text.Trim();
                agriculteurSelectionne.IdentifiantUtilisateur = txtIdentifiant.Text.Trim();
                agriculteurSelectionne.NineaAgriculteur = txtNinea.Text.Trim();
                agriculteurSelectionne.RccmAgriculteur = txtRccm.Text.Trim();
                agriculteurSelectionne.ExploitationAgriculteur = txtExploitation.Text.Trim();
                agriculteurSelectionne.LocalisationAgriculteur = txtLocalisation.Text.Trim();
                double.TryParse(txtSuperficie.Text, out double sup);
                agriculteurSelectionne.SuperficieAgriculteur = sup;
                agriculteurSelectionne.TypeAgriculteur = txtType.Text.Trim();

                if (cbbRegion.SelectedValue != null)
                    agriculteurSelectionne.RegionId = (int)cbbRegion.SelectedValue;
                if (cbbDepartement.SelectedValue != null)
                    agriculteurSelectionne.DepartementId = (int)cbbDepartement.SelectedValue;
                if (cbbCommune.SelectedValue != null)
                    agriculteurSelectionne.CommuneId = (int)cbbCommune.SelectedValue;

                db.SaveChanges();
                MessageBox.Show("Agriculteur modifié avec succès.",
                    "Succès", MessageBoxButtons.OK, MessageBoxIcon.Information);
                EffacerChamps();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erreur : " + ex.Message + "\n\n" + ex.InnerException?.Message,
                    "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnSupprimer_Click(object sender, EventArgs e)
        {
            if (agriculteurSelectionne == null)
            {
                MessageBox.Show("Veuillez d'abord sélectionner un agriculteur.",
                    "Attention", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (MessageBox.Show(
                $"Êtes-vous sûr de vouloir supprimer {agriculteurSelectionne.NomCompletUtilisateur} ?\nCette action est irréversible !",
                "Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                try
                {
                    db.Agriculteurs.Remove(agriculteurSelectionne);
                    db.SaveChanges();
                    MessageBox.Show("Agriculteur supprimé avec succès.",
                        "Succès", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    EffacerChamps();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Erreur : " + ex.Message + "\n\n" + ex.InnerException?.Message,
                        "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btnReset_Click(object sender, EventArgs e)
        {
            EffacerChamps();
        }

        // Filtrer départements selon région sélectionnée
        private void cbbRegion_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cbbRegion.SelectedValue != null && cbbRegion.SelectedValue is int regionId)
            {
                cbbDepartement.DataSource = db.Departements
                    .Where(d => d.IdRegion == regionId).ToList();
                cbbDepartement.DisplayMember = "Nom";
                cbbDepartement.ValueMember = "IdDepartement";
                cbbDepartement.SelectedIndex = -1;
            }
        }

        // Filtrer communes selon département sélectionné
        private void cbbDepartement_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cbbDepartement.SelectedValue != null && cbbDepartement.SelectedValue is int deptId)
            {
                cbbCommune.DataSource = db.Communes
                    .Where(c => c.DepartementId == deptId).ToList();
                cbbCommune.DisplayMember = "NomCommune";
                cbbCommune.ValueMember = "IdCommune";
                cbbCommune.SelectedIndex = -1;
            }
        }
    }
}