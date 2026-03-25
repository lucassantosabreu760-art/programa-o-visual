using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ProjetoAlertas.Formularios
{
    public partial class FormExemploComboBox : Form
    {
        public FormExemploComboBox()
        {
            InitializeComponent();
        }

        private void cbTipoCliente_SelectedIndexChanged(object sender, EventArgs e)
        {
            double desconto;

            switch (cbTipoCliente.SelectedIndex)
            {
                case 0:
                    desconto = 25;
                    txtPercentual.Text = desconto.ToString(); 
                        break;

                    case 1:
                    desconto = 20;
                    txtPercentual.Text = desconto.ToString();
                    break;

                case 2:
                    desconto = 15;
                    txtPercentual.Text = desconto.ToString();
                    break;

                case 3:
                    desconto = 10;
                    txtPercentual.Text = desconto.ToString();
                    break;

                    case 4:
                    txtPercentual.Focus();
                    break;

            }


        }

        private void btCalcular_Click(object sender, EventArgs e)
        {
            double valor1, valorcomdesconto, percentual;
            valor1 = Convert.ToDouble(txtValorCompra.Text);
            percentual = Convert.ToDouble(txtPercentual.Text);
            percentual = percentual / 100;
            valorcomdesconto = valor1 - valor1 * percentual;

            if (valor1 <= 0)
            {
                MessageBox.Show("O Valor da COmpra não pode ser Zero ou negativo", "ADS/Jipa", MessageBoxButtons.OK, MessageBoxIcon.Information);
                txtValorCompra.Focus();
                return;
            }

            txtValocomDesconto.Text = valorcomdesconto.ToString("f2");
            txtValocomDesconto.ForeColor = Color.Green;


        }

        private void btLimpar_Click(object sender, EventArgs e)
        {
            txtValocomDesconto.Clear();
            txtPercentual.Clear();
            txtValocomDesconto.Clear();
            txtValorCompra.Clear();
            cbTipoCliente.Focus();
        }
    }
}
