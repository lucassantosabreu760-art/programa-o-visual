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
    public partial class FormExemploAlteracaodeRotulo : Form
    {
        public FormExemploAlteracaodeRotulo()
        {
            InitializeComponent();
        }

        private void btCalcular_Click(object sender, EventArgs e)
        {
            Double salarioatual, percentual, salarioreajustado;
            salarioatual = Convert.ToDouble(txtSalarioAtual.Text);
            percentual = Convert.ToDouble(txtPercentualAjuste.Text);
            percentual = percentual /100;


            if(percentual < 0)
            {
                MessageBox.Show("Percentual nao pode ser menor que 0", "ADS/Jipa" , MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtPercentualAjuste.Focus();
                return;
            }

            if(salarioatual <= 0)
            {
                MessageBox.Show("Salario nao pode ser menor que 0", "ADS/Jipa", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtSalarioAtual.Focus();
                return;
            }


            salarioreajustado = salarioatual + salarioatual * percentual;
            lbResultado.Text = "SALARIO REAJUSTADO: " + salarioreajustado.ToString("f2");
            lbResultado.ForeColor = Color.Blue;
        }

        private void btLimpar_Click(object sender, EventArgs e)
        {
            txtSalarioAtual.Clear();
            txtPercentualAjuste.Clear();    
            txtSalarioAtual.Focus();
            lbResultado.Text = "SALARIO REAJUSTADO:";
            lbResultado.ForeColor = Color.Black;
        }
    }
}
