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
    public partial class raizes : Form
    {
        double num1, num2, num3, raiz, raiz2, delta;
        public raizes()
        {
            InitializeComponent();
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void btnReset_Click(object sender, EventArgs e)
        {
            lblResul.Text = null;
            lblResul2.Text = null;
            txtNum1.Clear();
            txtNum2.Clear();
            txtNum3.Clear();
        }

        private void btnCalcu_Click(object sender, EventArgs e)
        {
            double num1 = Convert.ToDouble(txtNum1.Text);
            double num2 = Convert.ToDouble(txtNum2.Text);
            double num3 = Convert.ToDouble(txtNum3.Text);

            double delta = (num2 * num2) - 4 * num1 * num3;

            if (delta >= 0)
            {
                double raiz = (num2 + Math.Sqrt(delta)) / (2 * num1);
                double raiz2 = (num2 - Math.Sqrt(delta)) / (2 * num1);

                lblResul.Text = "A raiz deste numero é: " + " " + raiz.ToString();
                lblResul2.Text = "A raiz deste numero é: " + " " + raiz2.ToString();
            } 
            else
            {
                lblResul.Text = "Delta = " + delta + "\n Não existe raiz"; 
            }

           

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

        private void lblResul2_Click(object sender, EventArgs e)
        {

        }
    }
}
