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
    public partial class MDIConduite : Form
    {
        public MDIConduite()
        {
            InitializeComponent();
        }

        private void mnuMajVehicule_Click(object sender, EventArgs e)
        {
            frmVehicule fv = new frmVehicule();
            fv.MdiParent = this;
            fv.Show();
        }

        private void mnuListeVehicules_Click(object sender, EventArgs e)
        {
            frmListeVehicules flv = new frmListeVehicules();
            flv.MdiParent = this;
            flv.Show();
        }

        private void mnuNouvelEleve_Click(object sender, EventArgs e)
        {
            frmEleve fe = new frmEleve();
            fe.MdiParent = this;
            fe.Show();
        }

        private void mnuLeconEleve_Click(object sender, EventArgs e)
        {
            frmLeconEleve fle = new frmLeconEleve();
            fle.MdiParent = this;
            fle.Show();
        }

        private void mnuNouvelleLecon_Click(object sender, EventArgs e)
        {
            frmLecon fl = new frmLecon();
            fl.MdiParent = this;
            fl.Show();
        }

        private void mnuQuitter_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void MDIConduite_Load(object sender, EventArgs e)
        {

        }
    }
}
