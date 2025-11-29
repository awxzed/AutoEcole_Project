namespace ConduiteNivernaise
{
    partial class frmLeconEleve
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
            this.cboEleve = new System.Windows.Forms.ComboBox();
            this.dgvLecon = new System.Windows.Forms.DataGridView();
            this.heure = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.duree = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.effectuee = new System.Windows.Forms.DataGridViewCheckBoxColumn();
            this.btnSauvegarder = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dgvLecon)).BeginInit();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(386, 33);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(100, 32);
            this.label1.TabIndex = 0;
            this.label1.Text = "Elèves";
            // 
            // cboEleve
            // 
            this.cboEleve.FormattingEnabled = true;
            this.cboEleve.Location = new System.Drawing.Point(392, 109);
            this.cboEleve.Name = "cboEleve";
            this.cboEleve.Size = new System.Drawing.Size(423, 39);
            this.cboEleve.TabIndex = 1;
            this.cboEleve.ValueMember = "code";
            // 
            // dgvLecon
            // 
            this.dgvLecon.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvLecon.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.heure,
            this.duree,
            this.effectuee});
            this.dgvLecon.Location = new System.Drawing.Point(56, 217);
            this.dgvLecon.Name = "dgvLecon";
            this.dgvLecon.RowHeadersWidth = 102;
            this.dgvLecon.RowTemplate.Height = 40;
            this.dgvLecon.Size = new System.Drawing.Size(1152, 516);
            this.dgvLecon.TabIndex = 2;
            // 
            // heure
            // 
            this.heure.DataPropertyName = "heure";
            this.heure.HeaderText = "Heure";
            this.heure.MinimumWidth = 12;
            this.heure.Name = "heure";
            this.heure.Width = 250;
            // 
            // duree
            // 
            this.duree.DataPropertyName = "duree";
            this.duree.HeaderText = "Durée";
            this.duree.MinimumWidth = 12;
            this.duree.Name = "duree";
            this.duree.Width = 250;
            // 
            // effectuee
            // 
            this.effectuee.DataPropertyName = "effectuee";
            this.effectuee.HeaderText = "Effectuée";
            this.effectuee.MinimumWidth = 12;
            this.effectuee.Name = "effectuee";
            this.effectuee.Width = 140;
            // 
            // btnSauvegarder
            // 
            this.btnSauvegarder.Location = new System.Drawing.Point(509, 779);
            this.btnSauvegarder.Name = "btnSauvegarder";
            this.btnSauvegarder.Size = new System.Drawing.Size(211, 68);
            this.btnSauvegarder.TabIndex = 3;
            this.btnSauvegarder.Text = "&Sauvegarder";
            this.btnSauvegarder.UseVisualStyleBackColor = true;
            this.btnSauvegarder.Click += new System.EventHandler(this.btnSauvegarder_Click);
            // 
            // frmLeconEleve
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(16F, 31F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1250, 913);
            this.Controls.Add(this.btnSauvegarder);
            this.Controls.Add(this.dgvLecon);
            this.Controls.Add(this.cboEleve);
            this.Controls.Add(this.label1);
            this.Name = "frmLeconEleve";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Leçons d\'un élève";
            ((System.ComponentModel.ISupportInitialize)(this.dgvLecon)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.ComboBox cboEleve;
        private System.Windows.Forms.DataGridView dgvLecon;
        private System.Windows.Forms.DataGridViewTextBoxColumn heureDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn dureeDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewCheckBoxColumn effectueeDataGridViewCheckBoxColumn;
        private System.Windows.Forms.Button btnSauvegarder;
        private System.Windows.Forms.DataGridViewTextBoxColumn heure;
        private System.Windows.Forms.DataGridViewTextBoxColumn duree;
        private System.Windows.Forms.DataGridViewCheckBoxColumn effectuee;
    }
}