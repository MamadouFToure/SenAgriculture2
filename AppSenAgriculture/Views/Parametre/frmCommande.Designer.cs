namespace AppSenAgriculture.Views.Parametre
{
    partial class Commande
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.txtNumeroCommande = new System.Windows.Forms.TextBox();
            this.lblNomDepartement = new System.Windows.Forms.Label();
            this.dtpDateCommande = new System.Windows.Forms.DateTimePicker();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.cbbClient = new System.Windows.Forms.ComboBox();
            this.chkIsCommande = new System.Windows.Forms.CheckBox();
            this.dgCommande = new System.Windows.Forms.DataGridView();
            this.btnSupprimer = new System.Windows.Forms.Button();
            this.btnModifier = new System.Windows.Forms.Button();
            this.btnAjouter = new System.Windows.Forms.Button();
            this.btnSelectionner = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dgCommande)).BeginInit();
            this.SuspendLayout();
            // 
            // txtNumeroCommande
            // 
            this.txtNumeroCommande.Location = new System.Drawing.Point(16, 65);
            this.txtNumeroCommande.Margin = new System.Windows.Forms.Padding(4);
            this.txtNumeroCommande.Name = "txtNumeroCommande";
            this.txtNumeroCommande.Size = new System.Drawing.Size(345, 22);
            this.txtNumeroCommande.TabIndex = 11;
            // 
            // lblNomDepartement
            // 
            this.lblNomDepartement.AutoSize = true;
            this.lblNomDepartement.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblNomDepartement.Location = new System.Drawing.Point(16, 36);
            this.lblNomDepartement.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblNomDepartement.Name = "lblNomDepartement";
            this.lblNomDepartement.Size = new System.Drawing.Size(144, 18);
            this.lblNomDepartement.TabIndex = 10;
            this.lblNomDepartement.Text = "Numéro Commande";
            // 
            // dtpDateCommande
            // 
            this.dtpDateCommande.Location = new System.Drawing.Point(16, 129);
            this.dtpDateCommande.Name = "dtpDateCommande";
            this.dtpDateCommande.Size = new System.Drawing.Size(342, 22);
            this.dtpDateCommande.TabIndex = 12;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.label1.Location = new System.Drawing.Point(16, 108);
            this.label1.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(121, 18);
            this.label1.TabIndex = 13;
            this.label1.Text = "Date Commande";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.label2.Location = new System.Drawing.Point(16, 173);
            this.label2.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(45, 18);
            this.label2.TabIndex = 14;
            this.label2.Text = "Client";
            // 
            // cbbClient
            // 
            this.cbbClient.FormattingEnabled = true;
            this.cbbClient.Location = new System.Drawing.Point(16, 195);
            this.cbbClient.Name = "cbbClient";
            this.cbbClient.Size = new System.Drawing.Size(342, 24);
            this.cbbClient.TabIndex = 15;
            // 
            // chkIsCommande
            // 
            this.chkIsCommande.AutoSize = true;
            this.chkIsCommande.Location = new System.Drawing.Point(16, 246);
            this.chkIsCommande.Name = "chkIsCommande";
            this.chkIsCommande.Size = new System.Drawing.Size(147, 20);
            this.chkIsCommande.TabIndex = 17;
            this.chkIsCommande.Text = "Commande validée";
            this.chkIsCommande.UseVisualStyleBackColor = true;
            // 
            // dgCommande
            // 
            this.dgCommande.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgCommande.Location = new System.Drawing.Point(402, 36);
            this.dgCommande.Margin = new System.Windows.Forms.Padding(4);
            this.dgCommande.Name = "dgCommande";
            this.dgCommande.RowHeadersWidth = 51;
            this.dgCommande.Size = new System.Drawing.Size(738, 524);
            this.dgCommande.TabIndex = 18;
            // 
            // btnSupprimer
            // 
            this.btnSupprimer.BackColor = System.Drawing.Color.Red;
            this.btnSupprimer.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.btnSupprimer.Location = new System.Drawing.Point(232, 455);
            this.btnSupprimer.Margin = new System.Windows.Forms.Padding(4);
            this.btnSupprimer.Name = "btnSupprimer";
            this.btnSupprimer.Size = new System.Drawing.Size(129, 36);
            this.btnSupprimer.TabIndex = 21;
            this.btnSupprimer.Tag = "";
            this.btnSupprimer.Text = "&Supprimer";
            this.btnSupprimer.UseVisualStyleBackColor = false;
            // 
            // btnModifier
            // 
            this.btnModifier.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            this.btnModifier.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.btnModifier.Location = new System.Drawing.Point(232, 390);
            this.btnModifier.Margin = new System.Windows.Forms.Padding(4);
            this.btnModifier.Name = "btnModifier";
            this.btnModifier.Size = new System.Drawing.Size(129, 36);
            this.btnModifier.TabIndex = 20;
            this.btnModifier.Text = "&Modifier";
            this.btnModifier.UseVisualStyleBackColor = false;
            // 
            // btnAjouter
            // 
            this.btnAjouter.BackColor = System.Drawing.Color.Lime;
            this.btnAjouter.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.btnAjouter.Location = new System.Drawing.Point(232, 314);
            this.btnAjouter.Margin = new System.Windows.Forms.Padding(4);
            this.btnAjouter.Name = "btnAjouter";
            this.btnAjouter.Size = new System.Drawing.Size(129, 36);
            this.btnAjouter.TabIndex = 19;
            this.btnAjouter.Text = "&Ajouter";
            this.btnAjouter.UseVisualStyleBackColor = false;
            // 
            // btnSelectionner
            // 
            this.btnSelectionner.BackColor = System.Drawing.Color.Blue;
            this.btnSelectionner.Location = new System.Drawing.Point(232, 13);
            this.btnSelectionner.Margin = new System.Windows.Forms.Padding(4);
            this.btnSelectionner.Name = "btnSelectionner";
            this.btnSelectionner.Size = new System.Drawing.Size(133, 28);
            this.btnSelectionner.TabIndex = 22;
            this.btnSelectionner.Text = "&Sélectionner";
            this.btnSelectionner.UseVisualStyleBackColor = false;
            // 
            // Commande
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1162, 524);
            this.ControlBox = false;
            this.Controls.Add(this.btnSelectionner);
            this.Controls.Add(this.btnSupprimer);
            this.Controls.Add(this.btnModifier);
            this.Controls.Add(this.btnAjouter);
            this.Controls.Add(this.dgCommande);
            this.Controls.Add(this.chkIsCommande);
            this.Controls.Add(this.cbbClient);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.dtpDateCommande);
            this.Controls.Add(this.txtNumeroCommande);
            this.Controls.Add(this.lblNomDepartement);
            this.Name = "Commande";
            this.Text = "frmCommande";
            ((System.ComponentModel.ISupportInitialize)(this.dgCommande)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox txtNumeroCommande;
        private System.Windows.Forms.Label lblNomDepartement;
        private System.Windows.Forms.DateTimePicker dtpDateCommande;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.ComboBox cbbClient;
        private System.Windows.Forms.CheckBox chkIsCommande;
        private System.Windows.Forms.DataGridView dgCommande;
        private System.Windows.Forms.Button btnSupprimer;
        private System.Windows.Forms.Button btnModifier;
        private System.Windows.Forms.Button btnAjouter;
        private System.Windows.Forms.Button btnSelectionner;
    }
}