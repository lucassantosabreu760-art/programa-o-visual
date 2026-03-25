using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using ProjetoAlertas.Formularios;

namespace ProjetoAlertas
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
           
        }

        private void btAlertas_Click(object sender, EventArgs e)
        {
            FormAlerta formAlerta = new FormAlerta();
            formAlerta.ShowDialog();
            
        }

        private void btExemploAlerta_Click(object sender, EventArgs e)
        {
            FormExemploAlerta formExemploAlerta = new FormExemploAlerta();
            formExemploAlerta.ShowDialog();
        }

        private void btAleracaoRotulo_Click(object sender, EventArgs e)
        {
            FormExemploAlteracaodeRotulo formExemploAlteracaodeRotulo = new FormExemploAlteracaodeRotulo();
            formExemploAlteracaodeRotulo.ShowDialog();
        }

        private void BtComboBox_Click(object sender, EventArgs e)
        {
            FormExemploComboBox formExemploComboBox = new FormExemploComboBox();
            formExemploComboBox.ShowDialog();
        }
    }
}
