using AppSenAgriculture.Models;
using AppSenAgriculture.Security;
using System;
using System.Linq;
using System.Windows.Forms;

namespace AppSenAgriculture.Views.Account
{
    public partial class frmClient : Form
    {
        BdSenAgricultureContext db = new BdSenAgricultureContext();
        Client clientSelectionne = null;

        public frmClient()
        {
            InitializeComponent();
        }

        private void frmClient_Load(object sender, EventArgs e)
        {
            ResetForm();
        }

        private void ResetForm()
        {
            txtNomComplet.Text = string.Empty;
            txtAdresse.Text = string.Empty;
            txtEmail.Text = string.Empty;
            txtIdentifiant.Text = string.Empty;
            txtTelephone.Text = string.Empty;
            txtProfession.Text = string.Empty;
            clientSelectionne = null;

            dgClients.DataSource = db.Clients.Select(a => new
            {
                a.IdUtilisateur,
                a.NomCompletUtilisateur,
                a.IdentifiantUtilisateur,
                a.ProfessionClient,
                a.TelUtilisateur,
                a.EmailUtilisateur
            }).ToList();

            txtNomComplet.Focus();
        }

        private void btnAjouter_Click(object sender, EventArgs e)
        {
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
            if (string.IsNullOrWhiteSpace(txtProfession.Text))
            {
                MessageBox.Show("La profession est obligatoire.", "Erreur",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtProfession.Focus();
                return;
            }

            try
            {
                string tempPassword = PasswordSecurity.GenerateTemporaryPassword();

                Client ut = new Client();
                ut.MotDePasseUtilisateur = PasswordSecurity.HashPassword(tempPassword);
                ut.NomCompletUtilisateur = txtNomComplet.Text.Trim();
                ut.AdresseUtilisateur = txtAdresse.Text.Trim();
                ut.EmailUtilisateur = txtEmail.Text.Trim();
                ut.TelUtilisateur = txtTelephone.Text.Trim();
                ut.IdentifiantUtilisateur = txtIdentifiant.Text.Trim();
                ut.ProfessionClient = txtProfession.Text.Trim();

                db.Clients.Add(ut);
                db.SaveChanges();

                MessageBox.Show($"Client ajouté avec succès !\nMot de passe temporaire : {tempPassword}",
                    "Succès", MessageBoxButtons.OK, MessageBoxIcon.Information);
                ResetForm();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erreur : " + ex.Message + "\n\n" + ex.InnerException?.Message,
                    "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnSelectionner_Click(object sender, EventArgs e)
        {
            if (dgClients.SelectedRows.Count == 0)
            {
                MessageBox.Show("Veuillez sélectionner un client dans la liste.",
                    "Attention", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int id = (int)dgClients.SelectedRows[0].Cells["IdUtilisateur"].Value;
            clientSelectionne = db.Clients.Find(id);

            if (clientSelectionne != null)
            {
                txtNomComplet.Text = clientSelectionne.NomCompletUtilisateur;
                txtAdresse.Text = clientSelectionne.AdresseUtilisateur;
                txtEmail.Text = clientSelectionne.EmailUtilisateur;
                txtIdentifiant.Text = clientSelectionne.IdentifiantUtilisateur;
                txtTelephone.Text = clientSelectionne.TelUtilisateur;
                txtProfession.Text = clientSelectionne.ProfessionClient;

                MessageBox.Show("Client sélectionné avec succès !",
                    "Sélection", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void btnModifier_Click(object sender, EventArgs e)
        {
            if (clientSelectionne == null)
            {
                MessageBox.Show("Veuillez d'abord sélectionner un client.",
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
                clientSelectionne.NomCompletUtilisateur = txtNomComplet.Text.Trim();
                clientSelectionne.AdresseUtilisateur = txtAdresse.Text.Trim();
                clientSelectionne.EmailUtilisateur = txtEmail.Text.Trim();
                clientSelectionne.IdentifiantUtilisateur = txtIdentifiant.Text.Trim();
                clientSelectionne.TelUtilisateur = txtTelephone.Text.Trim();
                clientSelectionne.ProfessionClient = txtProfession.Text.Trim();

                db.SaveChanges();
                MessageBox.Show("Client modifié avec succès !",
                    "Succès", MessageBoxButtons.OK, MessageBoxIcon.Information);
                ResetForm();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erreur : " + ex.Message + "\n\n" + ex.InnerException?.Message,
                    "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnSupprimer_Click(object sender, EventArgs e)
        {
            if (clientSelectionne == null)
            {
                MessageBox.Show("Veuillez d'abord sélectionner un client.",
                    "Attention", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (MessageBox.Show(
                $"Êtes-vous sûr de vouloir supprimer {clientSelectionne.NomCompletUtilisateur} ?\nCette action est irréversible !",
                "Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                try
                {
                    db.Clients.Remove(clientSelectionne);
                    db.SaveChanges();
                    MessageBox.Show("Client supprimé avec succès !",
                        "Succès", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    ResetForm();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Erreur : " + ex.Message + "\n\n" + ex.InnerException?.Message,
                        "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btnBloquer_Click(object sender, EventArgs e)
        {
            if (clientSelectionne == null)
            {
                MessageBox.Show("Veuillez d'abord sélectionner un client.",
                    "Attention", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            MessageBox.Show($"Le client {clientSelectionne.NomCompletUtilisateur} a été bloqué !",
                "Blocage", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnDebloquer_Click(object sender, EventArgs e)
        {
            if (clientSelectionne == null)
            {
                MessageBox.Show("Veuillez d'abord sélectionner un client.",
                    "Attention", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            MessageBox.Show($"Le client {clientSelectionne.NomCompletUtilisateur} a été débloqué !",
                "Déblocage", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnReset_Click(object sender, EventArgs e)
        {
            ResetForm();
        }
    }
}