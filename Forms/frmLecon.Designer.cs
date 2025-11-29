namespace ConduiteNivernaise
{
    partial class frmLecon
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
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.cboEleve = new System.Windows.Forms.ComboBox();
            this.txtCreditHoraire = new System.Windows.Forms.TextBox();
            this.cboHeure = new System.Windows.Forms.ComboBox();
            this.calDate = new System.Windows.Forms.MonthCalendar();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.optDeux = new System.Windows.Forms.RadioButton();
            this.optUne = new System.Windows.Forms.RadioButton();
            this.cboVehicule = new System.Windows.Forms.ComboBox();
            this.btnVehiculeDispo = new System.Windows.Forms.Button();
            this.btnSauvegarder = new System.Windows.Forms.Button();
            this.btnFermer = new System.Windows.Forms.Button();
            this.groupBox1.SuspendLayout();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(70, 87);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(86, 32);
            this.label1.TabIndex = 0;
            this.label1.Text = "Eleve";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(673, 88);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(186, 32);
            this.label2.TabIndex = 1;
            this.label2.Text = "Crédit horaire";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(679, 256);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(246, 32);
            this.label3.TabIndex = 2;
            this.label3.Text = "Heure début leçon";
            // 
            // cboEleve
            // 
            this.cboEleve.FormattingEnabled = true;
            this.cboEleve.Location = new System.Drawing.Point(298, 80);
            this.cboEleve.Name = "cboEleve";
            this.cboEleve.Size = new System.Drawing.Size(257, 39);
            this.cboEleve.TabIndex = 3;
            this.cboEleve.ValueMember = "code";
            // 
            // txtCreditHoraire
            // 
            this.txtCreditHoraire.Location = new System.Drawing.Point(956, 81);
            this.txtCreditHoraire.Name = "txtCreditHoraire";
            this.txtCreditHoraire.Size = new System.Drawing.Size(231, 38);
            this.txtCreditHoraire.TabIndex = 4;
            // 
            // cboHeure
            // 
            this.cboHeure.FormattingEnabled = true;
            this.cboHeure.Location = new System.Drawing.Point(956, 247);
            this.cboHeure.Name = "cboHeure";
            this.cboHeure.Size = new System.Drawing.Size(231, 39);
            this.cboHeure.TabIndex = 5;
            // 
            // calDate
            // 
            this.calDate.Location = new System.Drawing.Point(76, 193);
            this.calDate.MaxSelectionCount = 1;
            this.calDate.Name = "calDate";
            this.calDate.TabIndex = 6;
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.optDeux);
            this.groupBox1.Controls.Add(this.optUne);
            this.groupBox1.Location = new System.Drawing.Point(91, 625);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(479, 105);
            this.groupBox1.TabIndex = 7;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Durée";
            // 
            // optDeux
            // 
            this.optDeux.AutoSize = true;
            this.optDeux.Location = new System.Drawing.Point(290, 47);
            this.optDeux.Name = "optDeux";
            this.optDeux.Size = new System.Drawing.Size(83, 36);
            this.optDeux.TabIndex = 1;
            this.optDeux.TabStop = true;
            this.optDeux.Text = "2h";
            this.optDeux.UseVisualStyleBackColor = true;
            // 
            // optUne
            // 
            this.optUne.AutoSize = true;
            this.optUne.Location = new System.Drawing.Point(56, 48);
            this.optUne.Name = "optUne";
            this.optUne.Size = new System.Drawing.Size(83, 36);
            this.optUne.TabIndex = 0;
            this.optUne.TabStop = true;
            this.optUne.Text = "1h";
            this.optUne.UseVisualStyleBackColor = true;
            // 
            // cboVehicule
            // 
            this.cboVehicule.FormattingEnabled = true;
            this.cboVehicule.Location = new System.Drawing.Point(91, 810);
            this.cboVehicule.Name = "cboVehicule";
            this.cboVehicule.Size = new System.Drawing.Size(479, 39);
            this.cboVehicule.TabIndex = 8;
            // 
            // btnVehiculeDispo
            // 
            this.btnVehiculeDispo.Location = new System.Drawing.Point(661, 810);
            this.btnVehiculeDispo.Name = "btnVehiculeDispo";
            this.btnVehiculeDispo.Size = new System.Drawing.Size(468, 48);
            this.btnVehiculeDispo.TabIndex = 9;
            this.btnVehiculeDispo.Text = "&Véhicules disponibles";
            this.btnVehiculeDispo.UseVisualStyleBackColor = true;
            this.btnVehiculeDispo.Click += new System.EventHandler(this.btnVehiculeDispo_Click);
            // 
            // btnSauvegarder
            // 
            this.btnSauvegarder.Location = new System.Drawing.Point(281, 936);
            this.btnSauvegarder.Name = "btnSauvegarder";
            this.btnSauvegarder.Size = new System.Drawing.Size(245, 52);
            this.btnSauvegarder.TabIndex = 10;
            this.btnSauvegarder.Text = "&Sauvegarder";
            this.btnSauvegarder.UseVisualStyleBackColor = true;
            this.btnSauvegarder.Click += new System.EventHandler(this.btnSauvegarder_Click);
            // 
            // btnFermer
            // 
            this.btnFermer.Location = new System.Drawing.Point(763, 936);
            this.btnFermer.Name = "btnFermer";
            this.btnFermer.Size = new System.Drawing.Size(163, 52);
            this.btnFermer.TabIndex = 11;
            this.btnFermer.Text = "&Fermer";
            this.btnFermer.UseVisualStyleBackColor = true;
            this.btnFermer.Click += new System.EventHandler(this.btnFermer_Click);
            // 
            // frmLecon
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(16F, 31F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1236, 1054);
            this.Controls.Add(this.btnFermer);
            this.Controls.Add(this.btnSauvegarder);
            this.Controls.Add(this.btnVehiculeDispo);
            this.Controls.Add(this.cboVehicule);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.calDate);
            this.Controls.Add(this.cboHeure);
            this.Controls.Add(this.txtCreditHoraire);
            this.Controls.Add(this.cboEleve);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Name = "frmLecon";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Nouvelle leçon";
            this.Load += new System.EventHandler(this.frmLecon_Load);
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.ComboBox cboEleve;
        private System.Windows.Forms.TextBox txtCreditHoraire;
        private System.Windows.Forms.ComboBox cboHeure;
        private System.Windows.Forms.MonthCalendar calDate;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.RadioButton optDeux;
        private System.Windows.Forms.RadioButton optUne;
        private System.Windows.Forms.ComboBox cboVehicule;
        private System.Windows.Forms.Button btnVehiculeDispo;
        private System.Windows.Forms.Button btnSauvegarder;
        private System.Windows.Forms.Button btnFermer;

    }
}