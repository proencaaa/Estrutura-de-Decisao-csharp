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
    public partial class IMC : Form
    {
        double peso, altu, imc;
        public IMC()
        {
            InitializeComponent();
        }

        private void lblIdade_Click(object sender, EventArgs e)
        {

        }

        private void btnCalcu_Click(object sender, EventArgs e)
        {
            double altura = Convert.ToDouble(txtAltu.Text);
            double peso = Convert.ToDouble(txtPeso.Text);
            double imc = peso / (altura * altura);

            if (imc <= 18.5)
            {
                lblResp.Text = "MUITO MAGRO! '\n seu IMC é de: " + imc.ToString();
                MessageBox.Show("MUITO MAGRO! \n seu IMC é de: " + imc.ToString());
            }
            else if ((imc > 18.5) && (imc < 25))
            {
                lblResp.Text = "NORMAL! \n seu IMC é de: " + imc.ToString();
                MessageBox.Show("NORMAL! \n seu IMC é de: " + imc.ToString());
            }
            else if ((imc > 25) && (imc < 30))
            {
                lblResp.Text = "SOBRE PESO! \n seu IMC é de: " + imc.ToString();
                MessageBox.Show("SOBRE PESO! \n seu IMC é de: " + imc.ToString());
            }
            else if ((imc > 30) && (imc < 35))
            {
                lblResp.Text = "OBESIDADE GRAU 1! \n seu IMC é de: " + imc.ToString();
                MessageBox.Show("OBESIDADE GRAU 1 \n seu IMC é de: " + imc.ToString());
            }
            else if ((imc > 35) && (imc < 40))
            {
                lblResp.Text = "OBESIDADE SEVERA! \n seu IMC é de: " + imc.ToString();
                MessageBox.Show("OBESIDADE SEVERA! \n seu IMC é de: " + imc.ToString());
            }
            else
            {
                lblResp.Text = "OBESIDADE MORBIDA! \n seu IMC é de: " + imc.ToString();
                MessageBox.Show("OBESIDADE MORBIDA! \n seu IMC é de: " + imc.ToString());
            }

        }

        private void btnReset_Click(object sender, EventArgs e)
        {
            txtAltu.Clear();
            txtPeso.Clear();
            lblResp.Text = null;
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            Application.Exit();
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
    }
}
