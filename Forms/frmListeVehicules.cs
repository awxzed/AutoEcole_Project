using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ConduiteNivernaise
{
    public partial class frmListeVehicules : Form
    {
        public frmListeVehicules()
        {
            InitializeComponent();
        }

        private void frmListeVehicules_Load(object sender, EventArgs e)
        {
            // TODO: cette ligne de code charge les données dans la table 'dsConduiteNivernaise.VEHICULE'. Vous pouvez la déplacer ou la supprimer selon les besoins.
            

        }

        private void btnFermer_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void dgvVehicule_Click(object sender, EventArgs e)
        {

        }

        private void btnSauvegarder_Click(object sender, EventArgs e)
        {
 
        }

        private void btnAnnuler_Click(object sender, EventArgs e)
        {

        }
    }
}
