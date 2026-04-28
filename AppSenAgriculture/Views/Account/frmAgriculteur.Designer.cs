namespace AppSenAgriculture.Views.Account
{
    partial class frmAgriculteur
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.lblNom = new System.Windows.Forms.Label();
            this.txtNomComplet = new System.Windows.Forms.TextBox();
            this.lblAdresse = new System.Windows.Forms.Label();
            this.txtAdresse = new System.Windows.Forms.TextBox();
            this.lblEmail = new System.Windows.Forms.Label();
            this.txtEmail = new System.Windows.Forms.TextBox();
            this.lblTelephone = new System.Windows.Forms.Label();
            this.txtTelephone = new System.Windows.Forms.TextBox();
            this.lblIdentifiant = new System.Windows.Forms.Label();
            this.txtIdentifiant = new System.Windows.Forms.TextBox();
            this.lblExploitation = new System.Windows.Forms.Label();
            this.txtExploitation = new System.Windows.Forms.TextBox();
            this.lblLocalisation = new System.Windows.Forms.Label();
            this.txtLocalisation = new System.Windows.Forms.TextBox();
            this.lblSuperficie = new System.Windows.Forms.Label();
            this.txtSuperficie = new System.Windows.Forms.TextBox();
            this.lblType = new System.Windows.Forms.Label();
            this.txtType = new System.Windows.Forms.TextBox();
            this.lblNinea = new System.Windows.Forms.Label();
            this.txtNinea = new System.Windows.Forms.TextBox();
            this.lblRCCM = new System.Windows.Forms.Label();
            this.txtRccm = new System.Windows.Forms.TextBox();
            this.lblCommune = new System.Windows.Forms.Label();
            this.dgAgriculteurs = new System.Windows.Forms.DataGridView();
            this.btnSelectionner = new System.Windows.Forms.Button();
            this.btnAjouter = new System.Windows.Forms.Button();
            this.btnModifier = new System.Windows.Forms.Button();
            this.btnSupprimer = new System.Windows.Forms.Button();
            this.btnReset = new System.Windows.Forms.Button();
            this.cbbCommune = new System.Windows.Forms.ComboBox();
            this.cbbDepartement = new System.Windows.Forms.ComboBox();
            this.label1 = new System.Windows.Forms.Label();
            this.cbbRegion = new System.Windows.Forms.ComboBox();
            this.label2 = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dgAgriculteurs)).BeginInit();
            this.SuspendLayout();
            // 
            // lblNom
            // 
            this.lblNom.AutoSize = true;
            this.lblNom.Location = new System.Drawing.Point(16, 15);
            this.lblNom.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblNom.Name = "lblNom";
            this.lblNom.Size = new System.Drawing.Size(101, 16);
            this.lblNom.TabIndex = 0;
            this.lblNom.Text = "Nom complet   *";
            // 
            // txtNomComplet
            // 
            this.txtNomComplet.Location = new System.Drawing.Point(16, 34);
            this.txtNomComplet.Margin = new System.Windows.Forms.Padding(4);
            this.txtNomComplet.MaxLength = 100;
            this.txtNomComplet.Name = "txtNomComplet";
            this.txtNomComplet.Size = new System.Drawing.Size(319, 22);
            this.txtNomComplet.TabIndex = 1;
            // 
            // lblAdresse
            // 
            this.lblAdresse.AutoSize = true;
            this.lblAdresse.Location = new System.Drawing.Point(16, 66);
            this.lblAdresse.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblAdresse.Name = "lblAdresse";
            this.lblAdresse.Size = new System.Drawing.Size(58, 16);
            this.lblAdresse.TabIndex = 2;
            this.lblAdresse.Text = "Adresse";
            // 
            // txtAdresse
            // 
            this.txtAdresse.Location = new System.Drawing.Point(16, 86);
            this.txtAdresse.Margin = new System.Windows.Forms.Padding(4);
            this.txtAdresse.MaxLength = 300;
            this.txtAdresse.Name = "txtAdresse";
            this.txtAdresse.Size = new System.Drawing.Size(319, 22);
            this.txtAdresse.TabIndex = 3;
            // 
            // lblEmail
            // 
            this.lblEmail.AutoSize = true;
            this.lblEmail.Location = new System.Drawing.Point(16, 118);
            this.lblEmail.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblEmail.Name = "lblEmail";
            this.lblEmail.Size = new System.Drawing.Size(55, 16);
            this.lblEmail.TabIndex = 4;
            this.lblEmail.Text = "Email   *";
            // 
            // txtEmail
            // 
            this.txtEmail.Location = new System.Drawing.Point(16, 138);
            this.txtEmail.Margin = new System.Windows.Forms.Padding(4);
            this.txtEmail.MaxLength = 80;
            this.txtEmail.Name = "txtEmail";
            this.txtEmail.Size = new System.Drawing.Size(319, 22);
            this.txtEmail.TabIndex = 5;
            // 
            // lblTelephone
            // 
            this.lblTelephone.AutoSize = true;
            this.lblTelephone.Location = new System.Drawing.Point(16, 170);
            this.lblTelephone.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblTelephone.Name = "lblTelephone";
            this.lblTelephone.Size = new System.Drawing.Size(87, 16);
            this.lblTelephone.TabIndex = 6;
            this.lblTelephone.Text = "Téléphone   *";
            // 
            // txtTelephone
            // 
            this.txtTelephone.Location = new System.Drawing.Point(16, 190);
            this.txtTelephone.Margin = new System.Windows.Forms.Padding(4);
            this.txtTelephone.MaxLength = 20;
            this.txtTelephone.Name = "txtTelephone";
            this.txtTelephone.Size = new System.Drawing.Size(319, 22);
            this.txtTelephone.TabIndex = 7;
            // 
            // lblIdentifiant
            // 
            this.lblIdentifiant.AutoSize = true;
            this.lblIdentifiant.Location = new System.Drawing.Point(16, 222);
            this.lblIdentifiant.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblIdentifiant.Name = "lblIdentifiant";
            this.lblIdentifiant.Size = new System.Drawing.Size(77, 16);
            this.lblIdentifiant.TabIndex = 8;
            this.lblIdentifiant.Text = "Identifiant   *";
            // 
            // txtIdentifiant
            // 
            this.txtIdentifiant.Location = new System.Drawing.Point(16, 241);
            this.txtIdentifiant.Margin = new System.Windows.Forms.Padding(4);
            this.txtIdentifiant.MaxLength = 100;
            this.txtIdentifiant.Name = "txtIdentifiant";
            this.txtIdentifiant.Size = new System.Drawing.Size(319, 22);
            this.txtIdentifiant.TabIndex = 9;
            // 
            // lblExploitation
            // 
            this.lblExploitation.AutoSize = true;
            this.lblExploitation.Location = new System.Drawing.Point(16, 273);
            this.lblExploitation.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblExploitation.Name = "lblExploitation";
            this.lblExploitation.Size = new System.Drawing.Size(76, 16);
            this.lblExploitation.TabIndex = 10;
            this.lblExploitation.Text = "Exploitation";
            // 
            // txtExploitation
            // 
            this.txtExploitation.Location = new System.Drawing.Point(16, 293);
            this.txtExploitation.Margin = new System.Windows.Forms.Padding(4);
            this.txtExploitation.MaxLength = 200;
            this.txtExploitation.Name = "txtExploitation";
            this.txtExploitation.Size = new System.Drawing.Size(319, 22);
            this.txtExploitation.TabIndex = 11;
            // 
            // lblLocalisation
            // 
            this.lblLocalisation.AutoSize = true;
            this.lblLocalisation.Location = new System.Drawing.Point(16, 325);
            this.lblLocalisation.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblLocalisation.Name = "lblLocalisation";
            this.lblLocalisation.Size = new System.Drawing.Size(79, 16);
            this.lblLocalisation.TabIndex = 12;
            this.lblLocalisation.Text = "Localisation";
            // 
            // txtLocalisation
            // 
            this.txtLocalisation.Location = new System.Drawing.Point(16, 345);
            this.txtLocalisation.Margin = new System.Windows.Forms.Padding(4);
            this.txtLocalisation.MaxLength = 200;
            this.txtLocalisation.Name = "txtLocalisation";
            this.txtLocalisation.Size = new System.Drawing.Size(319, 22);
            this.txtLocalisation.TabIndex = 13;
            // 
            // lblSuperficie
            // 
            this.lblSuperficie.AutoSize = true;
            this.lblSuperficie.Location = new System.Drawing.Point(16, 377);
            this.lblSuperficie.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblSuperficie.Name = "lblSuperficie";
            this.lblSuperficie.Size = new System.Drawing.Size(67, 16);
            this.lblSuperficie.TabIndex = 14;
            this.lblSuperficie.Text = "Superficie";
            // 
            // txtSuperficie
            // 
            this.txtSuperficie.Location = new System.Drawing.Point(16, 396);
            this.txtSuperficie.Margin = new System.Windows.Forms.Padding(4);
            this.txtSuperficie.Name = "txtSuperficie";
            this.txtSuperficie.Size = new System.Drawing.Size(319, 22);
            this.txtSuperficie.TabIndex = 15;
            // 
            // lblType
            // 
            this.lblType.AutoSize = true;
            this.lblType.Location = new System.Drawing.Point(357, 15);
            this.lblType.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblType.Name = "lblType";
            this.lblType.Size = new System.Drawing.Size(39, 16);
            this.lblType.TabIndex = 16;
            this.lblType.Text = "Type";
            // 
            // txtType
            // 
            this.txtType.Location = new System.Drawing.Point(357, 34);
            this.txtType.Margin = new System.Windows.Forms.Padding(4);
            this.txtType.MaxLength = 80;
            this.txtType.Name = "txtType";
            this.txtType.Size = new System.Drawing.Size(265, 22);
            this.txtType.TabIndex = 17;
            // 
            // lblNinea
            // 
            this.lblNinea.AutoSize = true;
            this.lblNinea.Location = new System.Drawing.Point(357, 66);
            this.lblNinea.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblNinea.Name = "lblNinea";
            this.lblNinea.Size = new System.Drawing.Size(43, 16);
            this.lblNinea.TabIndex = 18;
            this.lblNinea.Text = "Ninea";
            // 
            // txtNinea
            // 
            this.txtNinea.Location = new System.Drawing.Point(357, 86);
            this.txtNinea.Margin = new System.Windows.Forms.Padding(4);
            this.txtNinea.MaxLength = 80;
            this.txtNinea.Name = "txtNinea";
            this.txtNinea.Size = new System.Drawing.Size(265, 22);
            this.txtNinea.TabIndex = 19;
            // 
            // lblRCCM
            // 
            this.lblRCCM.AutoSize = true;
            this.lblRCCM.Location = new System.Drawing.Point(357, 118);
            this.lblRCCM.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblRCCM.Name = "lblRCCM";
            this.lblRCCM.Size = new System.Drawing.Size(46, 16);
            this.lblRCCM.TabIndex = 20;
            this.lblRCCM.Text = "RCCM";
            // 
            // txtRccm
            // 
            this.txtRccm.Location = new System.Drawing.Point(357, 138);
            this.txtRccm.Margin = new System.Windows.Forms.Padding(4);
            this.txtRccm.MaxLength = 80;
            this.txtRccm.Name = "txtRccm";
            this.txtRccm.Size = new System.Drawing.Size(265, 22);
            this.txtRccm.TabIndex = 21;
            // 
            // lblCommune
            // 
            this.lblCommune.AutoSize = true;
            this.lblCommune.Location = new System.Drawing.Point(357, 170);
            this.lblCommune.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblCommune.Name = "lblCommune";
            this.lblCommune.Size = new System.Drawing.Size(68, 16);
            this.lblCommune.TabIndex = 22;
            this.lblCommune.Text = "Commune";
            // 
            // dgAgriculteurs
            // 
            this.dgAgriculteurs.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgAgriculteurs.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgAgriculteurs.Location = new System.Drawing.Point(645, 34);
            this.dgAgriculteurs.Margin = new System.Windows.Forms.Padding(4);
            this.dgAgriculteurs.MultiSelect = false;
            this.dgAgriculteurs.Name = "dgAgriculteurs";
            this.dgAgriculteurs.ReadOnly = true;
            this.dgAgriculteurs.RowHeadersWidth = 62;
            this.dgAgriculteurs.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgAgriculteurs.Size = new System.Drawing.Size(560, 468);
            this.dgAgriculteurs.TabIndex = 26;
            // 
            // btnSelectionner
            // 
            this.btnSelectionner.BackColor = System.Drawing.Color.Blue;
            this.btnSelectionner.Location = new System.Drawing.Point(645, 2);
            this.btnSelectionner.Margin = new System.Windows.Forms.Padding(4);
            this.btnSelectionner.Name = "btnSelectionner";
            this.btnSelectionner.Size = new System.Drawing.Size(120, 30);
            this.btnSelectionner.TabIndex = 27;
            this.btnSelectionner.Text = "&Sélectionner";
            this.btnSelectionner.UseVisualStyleBackColor = false;
            this.btnSelectionner.Click += new System.EventHandler(this.btnSelectionner_Click);
            // 
            // btnAjouter
            // 
            this.btnAjouter.BackColor = System.Drawing.Color.Lime;
            this.btnAjouter.Location = new System.Drawing.Point(16, 441);
            this.btnAjouter.Margin = new System.Windows.Forms.Padding(4);
            this.btnAjouter.Name = "btnAjouter";
            this.btnAjouter.Size = new System.Drawing.Size(100, 34);
            this.btnAjouter.TabIndex = 28;
            this.btnAjouter.Text = "&Ajouter";
            this.btnAjouter.UseVisualStyleBackColor = false;
            this.btnAjouter.Click += new System.EventHandler(this.btnAjouter_Click);
            // 
            // btnModifier
            // 
            this.btnModifier.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            this.btnModifier.Location = new System.Drawing.Point(124, 441);
            this.btnModifier.Margin = new System.Windows.Forms.Padding(4);
            this.btnModifier.Name = "btnModifier";
            this.btnModifier.Size = new System.Drawing.Size(100, 34);
            this.btnModifier.TabIndex = 29;
            this.btnModifier.Text = "&Modifier";
            this.btnModifier.UseVisualStyleBackColor = false;
            this.btnModifier.Click += new System.EventHandler(this.btnModifier_Click);
            // 
            // btnSupprimer
            // 
            this.btnSupprimer.BackColor = System.Drawing.Color.Red;
            this.btnSupprimer.Location = new System.Drawing.Point(232, 441);
            this.btnSupprimer.Margin = new System.Windows.Forms.Padding(4);
            this.btnSupprimer.Name = "btnSupprimer";
            this.btnSupprimer.Size = new System.Drawing.Size(100, 34);
            this.btnSupprimer.TabIndex = 30;
            this.btnSupprimer.Text = "&Supprimer";
            this.btnSupprimer.UseVisualStyleBackColor = false;
            this.btnSupprimer.Click += new System.EventHandler(this.btnSupprimer_Click);
            // 
            // btnReset
            // 
            this.btnReset.Location = new System.Drawing.Point(357, 441);
            this.btnReset.Margin = new System.Windows.Forms.Padding(4);
            this.btnReset.Name = "btnReset";
            this.btnReset.Size = new System.Drawing.Size(267, 34);
            this.btnReset.TabIndex = 31;
            this.btnReset.Text = "&Réinitialiser";
            this.btnReset.UseVisualStyleBackColor = true;
            this.btnReset.Click += new System.EventHandler(this.btnReset_Click);
            // 
            // cbbCommune
            // 
            this.cbbCommune.FormattingEnabled = true;
            this.cbbCommune.Location = new System.Drawing.Point(357, 190);
            this.cbbCommune.Name = "cbbCommune";
            this.cbbCommune.Size = new System.Drawing.Size(265, 24);
            this.cbbCommune.TabIndex = 32;
            // 
            // cbbDepartement
            // 
            this.cbbDepartement.FormattingEnabled = true;
            this.cbbDepartement.Location = new System.Drawing.Point(357, 241);
            this.cbbDepartement.Name = "cbbDepartement";
            this.cbbDepartement.Size = new System.Drawing.Size(265, 24);
            this.cbbDepartement.TabIndex = 34;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(357, 221);
            this.label1.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(85, 16);
            this.label1.TabIndex = 33;
            this.label1.Text = "Département";
            // 
            // cbbRegion
            // 
            this.cbbRegion.FormattingEnabled = true;
            this.cbbRegion.Location = new System.Drawing.Point(357, 302);
            this.cbbRegion.Name = "cbbRegion";
            this.cbbRegion.Size = new System.Drawing.Size(265, 24);
            this.cbbRegion.TabIndex = 36;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(357, 282);
            this.label2.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(51, 16);
            this.label2.TabIndex = 35;
            this.label2.Text = "Région";
            // 
            // frmAgriculteur
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1221, 517);
            this.ControlBox = false;
            this.Controls.Add(this.cbbRegion);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.cbbDepartement);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.cbbCommune);
            this.Controls.Add(this.btnReset);
            this.Controls.Add(this.btnSupprimer);
            this.Controls.Add(this.btnModifier);
            this.Controls.Add(this.btnAjouter);
            this.Controls.Add(this.btnSelectionner);
            this.Controls.Add(this.dgAgriculteurs);
            this.Controls.Add(this.lblCommune);
            this.Controls.Add(this.txtRccm);
            this.Controls.Add(this.lblRCCM);
            this.Controls.Add(this.txtNinea);
            this.Controls.Add(this.lblNinea);
            this.Controls.Add(this.txtType);
            this.Controls.Add(this.lblType);
            this.Controls.Add(this.txtSuperficie);
            this.Controls.Add(this.lblSuperficie);
            this.Controls.Add(this.txtLocalisation);
            this.Controls.Add(this.lblLocalisation);
            this.Controls.Add(this.txtExploitation);
            this.Controls.Add(this.lblExploitation);
            this.Controls.Add(this.txtIdentifiant);
            this.Controls.Add(this.lblIdentifiant);
            this.Controls.Add(this.txtTelephone);
            this.Controls.Add(this.lblTelephone);
            this.Controls.Add(this.txtEmail);
            this.Controls.Add(this.lblEmail);
            this.Controls.Add(this.txtAdresse);
            this.Controls.Add(this.lblAdresse);
            this.Controls.Add(this.txtNomComplet);
            this.Controls.Add(this.lblNom);
            this.Margin = new System.Windows.Forms.Padding(4);
            this.Name = "frmAgriculteur";
            this.Text = "Agriculteur";
            this.Load += new System.EventHandler(this.frmAgriculteur_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgAgriculteurs)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblNom;
        private System.Windows.Forms.TextBox txtNomComplet;
        private System.Windows.Forms.Label lblAdresse;
        private System.Windows.Forms.TextBox txtAdresse;
        private System.Windows.Forms.Label lblEmail;
        private System.Windows.Forms.TextBox txtEmail;
        private System.Windows.Forms.Label lblTelephone;
        private System.Windows.Forms.TextBox txtTelephone;
        private System.Windows.Forms.Label lblIdentifiant;
        private System.Windows.Forms.TextBox txtIdentifiant;
        private System.Windows.Forms.Label lblExploitation;
        private System.Windows.Forms.TextBox txtExploitation;
        private System.Windows.Forms.Label lblLocalisation;
        private System.Windows.Forms.TextBox txtLocalisation;
        private System.Windows.Forms.Label lblSuperficie;
        private System.Windows.Forms.TextBox txtSuperficie;
        private System.Windows.Forms.Label lblType;
        private System.Windows.Forms.TextBox txtType;
        private System.Windows.Forms.Label lblNinea;
        private System.Windows.Forms.TextBox txtNinea;
        private System.Windows.Forms.Label lblRCCM;
        private System.Windows.Forms.TextBox txtRccm;
        private System.Windows.Forms.Label lblCommune;
        private System.Windows.Forms.DataGridView dgAgriculteurs;
        private System.Windows.Forms.Button btnSelectionner;
        private System.Windows.Forms.Button btnAjouter;
        private System.Windows.Forms.Button btnModifier;
        private System.Windows.Forms.Button btnSupprimer;
        private System.Windows.Forms.Button btnReset;
        private System.Windows.Forms.ComboBox cbbCommune;
        private System.Windows.Forms.ComboBox cbbDepartement;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.ComboBox cbbRegion;
        private System.Windows.Forms.Label label2;
    }
}
