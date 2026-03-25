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
    public partial class FormAlerta : Form
    {
        public FormAlerta()
        {
            InitializeComponent();
        }

        private void BtInformacao_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Informação", "Informação", MessageBoxButtons.OK, MessageBoxIcon.Information);
            
        }

        private void btAtencao_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Atenção", "Atenção", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        private void btErro_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Erro", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        private void btPergunta_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Pergunta", "Pergunta", MessageBoxButtons.OK, MessageBoxIcon.Question);
        }

        private void brExemplo_Click(object sender, EventArgs e)
        {
            DialogResult resposta;
            resposta = MessageBox.Show("Gosta de Futebol", "ADS/Jipa", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            MessageBox.Show("Resposta: " + resposta.ToString(), "ADS/Jipa", MessageBoxButtons.OK, MessageBoxIcon.Information);
            resposta = MessageBox.Show("Deseja Fechar o Programa?", "ADS/Jipa", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if(resposta == DialogResult.Yes)
            {
                this.Close();
            }



        }
    }
}