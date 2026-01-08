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
    public partial class triangulo : Form
    {
        double A, B, C;
        public triangulo()
        {
            InitializeComponent();
        }

        private void btnReset_Click(object sender, EventArgs e)
        {
            lblResp.Text = null;
            txtA.Clear();
            txtB.Clear();
            txtC.Clear();
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void tipoTriânguloToolStripMenuItem_Click(object sender, EventArgs e)
        {
            triangulo form3 = new triangulo();
            form3.Show();
            this.Hide();
        }

        private void calculadoraIMCToolStripMenuItem_Click(object sender, EventArgs e)
        {
            IMC form1 = new IMC();
            form1.Show();
            this.Hide();
        }

        private void classificaçãoNataçãoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Natacao form2 = new Natacao();
            form2.Show();
            this.Hide();
        }

        private void btnCalcu_Click(object sender, EventArgs e)
        {
            double a = Convert.ToDouble(txtA.Text);
            double b = Convert.ToDouble(txtB.Text);
            double c = Convert.ToDouble(txtC.Text);

            if (a + b > c && a + c > b && b + c > a)
            {
                if (a == b && b == c)
                {
                    lblResp.Text = "Triângulo Equilátero";
                    MessageBox.Show("Triângulo Equilátero");
                }
                else if (a != b && b != c && a != c)
                {
                    lblResp.Text = "Triângulo Escaleno";
                    MessageBox.Show("Triângulo Escaleno");
                }
                else
                {
                    lblResp.Text = "Triângulo Isósceles";
                    MessageBox.Show("Triângulo Isósceles");
                }
            }

            {

            }
        }

        private void calculoDeRaízesToolStripMenuItem_Click(object sender, EventArgs e)
        {
            raizes form4 = new raizes();
            form4.Show();
            this.Hide();
        }
    }
}
