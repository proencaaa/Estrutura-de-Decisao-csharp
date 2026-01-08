using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace EstruturaDeDecisao
{
    public partial class Natacao : Form
    {
        double y;
        public Natacao()
        {
            InitializeComponent();
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void btnReset_Click(object sender, EventArgs e)
        {
            lblResp.Text = null;
            txtIdade.Clear();
        }

        private void btnCalcu_Click(object sender, EventArgs e)
        {
            double y = Convert.ToDouble(txtIdade.Text);

            if ((y >= 5) && (y <= 7))
            {
                lblResp.Text = "INFANTIL A";
                MessageBox.Show("INFANTIL A");
            }
            else if ((y >= 8) && (y <= 10))
            {
                lblResp.Text = "INFANTIL B";
                MessageBox.Show("INFANTIL B");
            }
            else if ((y >= 11) && (y <= 13))
            {
                lblResp.Text = "JUVENIL A";
                MessageBox.Show("JUVENIL A");
            }
            else if ((y >= 14) && (y <= 17))
            {
                lblResp.Text = "JUVENIL B";
                MessageBox.Show("JUVENIL B");
            }
            else if ((y >= 18) && (y <= 25))
            {
                lblResp.Text = "SÊNIOR";
                MessageBox.Show("SÊNIOR");
            }
            else
            {
                lblResp.Text = "idade fora da faixa etária";
                MessageBox.Show("idade fora da faixa etária");
            }
        }

        private void classificaçãoNatacãoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Natacao form2 = new Natacao();
            form2.Show();
            this.Hide();
        }

        private void calculadoraDeIMCToolStripMenuItem_Click(object sender, EventArgs e)
        {
            IMC form1 = new IMC();
            form1.Show();
            this.Hide();
        }

        private void tipoTriânguloToolStripMenuItem_Click(object sender, EventArgs e)
        {
            triangulo form3 = new triangulo();
            form3.Show();
            this.Hide();
        }

        private void calculoDeRaízesToolStripMenuItem_Click(object sender, EventArgs e)
        {
            raizes form4 = new raizes();
            form4.Show();
            this.Hide();
        }
    }
}
