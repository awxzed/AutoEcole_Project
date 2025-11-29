namespace ConduiteNivernaise
{
    partial class frmVehicule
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
            System.Windows.Forms.Label numImmaLabel;
            System.Windows.Forms.Label modeleLabel;
            System.Windows.Forms.Label couleurLabel;
            this.numImmaTextBox = new System.Windows.Forms.TextBox();
            this.modeleTextBox = new System.Windows.Forms.TextBox();
            this.couleurTextBox = new System.Windows.Forms.TextBox();
            numImmaLabel = new System.Windows.Forms.Label();
            modeleLabel = new System.Windows.Forms.Label();
            couleurLabel = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // numImmaLabel
            // 
            numImmaLabel.AutoSize = true;
            numImmaLabel.Location = new System.Drawing.Point(167, 194);
            numImmaLabel.Name = "numImmaLabel";
            numImmaLabel.Size = new System.Drawing.Size(207, 32);
            numImmaLabel.TabIndex = 1;
            numImmaLabel.Text = "Immatriculation";
            // 
            // modeleLabel
            // 
            modeleLabel.AutoSize = true;
            modeleLabel.Location = new System.Drawing.Point(167, 356);
            modeleLabel.Name = "modeleLabel";
            modeleLabel.Size = new System.Drawing.Size(108, 32);
            modeleLabel.TabIndex = 3;
            modeleLabel.Text = "Modèle";
            // 
            // couleurLabel
            // 
            couleurLabel.AutoSize = true;
            couleurLabel.Location = new System.Drawing.Point(180, 544);
            couleurLabel.Name = "couleurLabel";
            couleurLabel.Size = new System.Drawing.Size(114, 32);
            couleurLabel.TabIndex = 5;
            couleurLabel.Text = "Couleur";
            // 
            // numImmaTextBox
            // 
            this.numImmaTextBox.Location = new System.Drawing.Point(493, 194);
            this.numImmaTextBox.Name = "numImmaTextBox";
            this.numImmaTextBox.Size = new System.Drawing.Size(338, 38);
            this.numImmaTextBox.TabIndex = 2;
            // 
            // modeleTextBox
            // 
            this.modeleTextBox.Location = new System.Drawing.Point(493, 375);
            this.modeleTextBox.Name = "modeleTextBox";
            this.modeleTextBox.Size = new System.Drawing.Size(338, 38);
            this.modeleTextBox.TabIndex = 4;
            // 
            // couleurTextBox
            // 
            this.couleurTextBox.Location = new System.Drawing.Point(493, 538);
            this.couleurTextBox.Name = "couleurTextBox";
            this.couleurTextBox.Size = new System.Drawing.Size(338, 38);
            this.couleurTextBox.TabIndex = 6;
            // 
            // frmVehicule
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(16F, 31F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1087, 676);
            this.Controls.Add(couleurLabel);
            this.Controls.Add(this.couleurTextBox);
            this.Controls.Add(modeleLabel);
            this.Controls.Add(this.modeleTextBox);
            this.Controls.Add(numImmaLabel);
            this.Controls.Add(this.numImmaTextBox);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.Name = "frmVehicule";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Gestion des véhicules";
            this.Load += new System.EventHandler(this.frmVehicule_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.TextBox numImmaTextBox;
        private System.Windows.Forms.TextBox modeleTextBox;
        private System.Windows.Forms.TextBox couleurTextBox;
    }
}