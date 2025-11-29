namespace ConduiteNivernaise
{
    partial class MDIConduite
    {
        /// <summary>
        /// Variable nécessaire au concepteur.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Nettoyage des ressources utilisées.
        /// </summary>
        /// <param name="disposing">true si les ressources managées doivent être supprimées ; sinon, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Code généré par le Concepteur Windows Form

        /// <summary>
        /// Méthode requise pour la prise en charge du concepteur - ne modifiez pas
        /// le contenu de cette méthode avec l'éditeur de code.
        /// </summary>
        private void InitializeComponent()
        {
            this.menuConduite = new System.Windows.Forms.MenuStrip();
            this.mnuEleve = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuNouvelEleve = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuVehicule = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuMajVehicule = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuLecon = new System.Windows.Forms.ToolStripMenuItem();
            this.menuConduite.SuspendLayout();
            this.SuspendLayout();
            // 
            // menuConduite
            // 
            this.menuConduite.ImageScalingSize = new System.Drawing.Size(40, 40);
            this.menuConduite.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.mnuEleve,
            this.mnuVehicule,
            this.mnuLecon});
            this.menuConduite.Location = new System.Drawing.Point(0, 0);
            this.menuConduite.Name = "menuConduite";
            this.menuConduite.Size = new System.Drawing.Size(484, 24);
            this.menuConduite.TabIndex = 3;
            this.menuConduite.Text = "ConduiteNivernaise";
            // 
            // mnuEleve
            // 
            this.mnuEleve.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.mnuNouvelEleve});
            this.mnuEleve.Name = "mnuEleve";
            this.mnuEleve.Size = new System.Drawing.Size(47, 20);
            this.mnuEleve.Text = "&Profil";
            // 
            // mnuNouvelEleve
            // 
            this.mnuNouvelEleve.Name = "mnuNouvelEleve";
            this.mnuNouvelEleve.ShortcutKeys = ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.E)));
            this.mnuNouvelEleve.Size = new System.Drawing.Size(211, 22);
            this.mnuNouvelEleve.Text = "Confidentialité";
            this.mnuNouvelEleve.Click += new System.EventHandler(this.mnuNouvelEleve_Click);
            // 
            // mnuVehicule
            // 
            this.mnuVehicule.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.mnuMajVehicule});
            this.mnuVehicule.Name = "mnuVehicule";
            this.mnuVehicule.Size = new System.Drawing.Size(78, 20);
            this.mnuVehicule.Text = "&Paramètres";
            // 
            // mnuMajVehicule
            // 
            this.mnuMajVehicule.Name = "mnuMajVehicule";
            this.mnuMajVehicule.ShortcutKeys = ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.V)));
            this.mnuMajVehicule.Size = new System.Drawing.Size(246, 22);
            this.mnuMajVehicule.Text = "Mise à jour des véhicules";
            this.mnuMajVehicule.Click += new System.EventHandler(this.mnuMajVehicule_Click);
            // 
            // mnuLecon
            // 
            this.mnuLecon.Name = "mnuLecon";
            this.mnuLecon.Size = new System.Drawing.Size(76, 20);
            this.mnuLecon.Text = "&Apparence";
            // 
            // MDIConduite
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.ClientSize = new System.Drawing.Size(484, 332);
            this.Controls.Add(this.menuConduite);
            this.ForeColor = System.Drawing.SystemColors.ControlText;
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.IsMdiContainer = true;
            this.Margin = new System.Windows.Forms.Padding(1, 1, 1, 1);
            this.Name = "MDIConduite";
            this.Text = "AUTHENTIFICATION";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.Load += new System.EventHandler(this.MDIConduite_Load);
            this.menuConduite.ResumeLayout(false);
            this.menuConduite.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.MenuStrip menuConduite;
        private System.Windows.Forms.ToolStripMenuItem mnuEleve;
        private System.Windows.Forms.ToolStripMenuItem mnuNouvelEleve;
        private System.Windows.Forms.ToolStripMenuItem mnuVehicule;
        private System.Windows.Forms.ToolStripMenuItem mnuMajVehicule;
        private System.Windows.Forms.ToolStripMenuItem mnuLecon;
    }
}

