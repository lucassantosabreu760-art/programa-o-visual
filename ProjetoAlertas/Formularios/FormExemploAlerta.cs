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
    public partial class FormExemploAlerta : Form
    {
        public FormExemploAlerta()
        {
            InitializeComponent();
        }

        private void BtComboBox_Click(object sender, EventArgs e)
        {
            txtValor1.Clear();
            txtValor2.Clear();
            txtResultado.Clear();
            txtValor1.Focus();
        }

        private void btCalcular_Click(object sender, EventArgs e)
        {
            double valor1, valor2, resultado;
            valor1 = Convert.ToDouble(txtValor1.Text);
            valor2 = Convert.ToDouble(txtValor2.Text);
            

            if(valor1 <= 0)
            {
                MessageBox.Show("Valor 1 esta invalido", "ADS/Jipa", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtValor1.Clear();
                txtValor1.Focus();
                return;
            }

            if (valor2 <= 0)
            {
                MessageBox.Show("Valor 2 esta invalido", "ADS/Jipa", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtValor2.Clear();
                txtValor2.Focus();
                return;

            }

            resultado = valor1 / valor2;

            txtResultado.Text = resultado.ToString("F2");
            txtResultado.ForeColor = Color.Green;



        }
    }
}
