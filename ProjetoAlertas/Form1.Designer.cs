namespace ProjetoAlertas
{
    partial class Form1
    {
        /// <summary>
        /// Variável de designer necessária.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Limpar os recursos que estão sendo usados.
        /// </summary>
        /// <param name="disposing">true se for necessário descartar os recursos gerenciados; caso contrário, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Código gerado pelo Windows Form Designer

        /// <summary>
        /// Método necessário para suporte ao Designer - não modifique 
        /// o conteúdo deste método com o editor de código.
        /// </summary>
        private void InitializeComponent()
        {
            this.label1 = new System.Windows.Forms.Label();
            this.btAlertas = new System.Windows.Forms.Button();
            this.btExemploAlerta = new System.Windows.Forms.Button();
            this.btAleracaoRotulo = new System.Windows.Forms.Button();
            this.BtComboBox = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.BackColor = System.Drawing.SystemColors.ControlLightLight;
            this.label1.Cursor = System.Windows.Forms.Cursors.Default;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.SystemColors.ControlText;
            this.label1.Location = new System.Drawing.Point(-1, -1);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(803, 72);
            this.label1.TabIndex = 0;
            this.label1.Text = "MENU DE OPÇÕES";
            this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // btAlertas
            // 
            this.btAlertas.BackColor = System.Drawing.SystemColors.ControlDark;
            this.btAlertas.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btAlertas.Location = new System.Drawing.Point(211, 106);
            this.btAlertas.Name = "btAlertas";
            this.btAlertas.Size = new System.Drawing.Size(385, 35);
            this.btAlertas.TabIndex = 1;
            this.btAlertas.Text = "ALERTAS";
            this.btAlertas.UseVisualStyleBackColor = false;
            this.btAlertas.Click += new System.EventHandler(this.btAlertas_Click);
            // 
            // btExemploAlerta
            // 
            this.btExemploAlerta.BackColor = System.Drawing.SystemColors.ControlDark;
            this.btExemploAlerta.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btExemploAlerta.Location = new System.Drawing.Point(211, 188);
            this.btExemploAlerta.Name = "btExemploAlerta";
            this.btExemploAlerta.Size = new System.Drawing.Size(385, 35);
            this.btExemploAlerta.TabIndex = 2;
            this.btExemploAlerta.Text = "EXEMPLO ALERTA";
            this.btExemploAlerta.UseVisualStyleBackColor = false;
            this.btExemploAlerta.Click += new System.EventHandler(this.btExemploAlerta_Click);
            // 
            // btAleracaoRotulo
            // 
            this.btAleracaoRotulo.BackColor = System.Drawing.SystemColors.ControlDark;
            this.btAleracaoRotulo.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btAleracaoRotulo.Location = new System.Drawing.Point(211, 269);
            this.btAleracaoRotulo.Name = "btAleracaoRotulo";
            this.btAleracaoRotulo.Size = new System.Drawing.Size(385, 35);
            this.btAleracaoRotulo.TabIndex = 3;
            this.btAleracaoRotulo.Text = "EXEMPLO ALTERAÇÃO DE ROTULO";
            this.btAleracaoRotulo.UseVisualStyleBackColor = false;
            this.btAleracaoRotulo.Click += new System.EventHandler(this.btAleracaoRotulo_Click);
            // 
            // BtComboBox
            // 
            this.BtComboBox.BackColor = System.Drawing.SystemColors.ControlDark;
            this.BtComboBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.BtComboBox.Location = new System.Drawing.Point(211, 346);
            this.BtComboBox.Name = "BtComboBox";
            this.BtComboBox.Size = new System.Drawing.Size(385, 35);
            this.BtComboBox.TabIndex = 4;
            this.BtComboBox.Text = "EXEMPLOS COM COMBOBOX";
            this.BtComboBox.UseVisualStyleBackColor = false;
            this.BtComboBox.Click += new System.EventHandler(this.BtComboBox_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.BtComboBox);
            this.Controls.Add(this.btAleracaoRotulo);
            this.Controls.Add(this.btExemploAlerta);
            this.Controls.Add(this.btAlertas);
            this.Controls.Add(this.label1);
            this.Name = "Form1";
            this.Text = "Form1";
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button btAlertas;
        private System.Windows.Forms.Button btExemploAlerta;
        private System.Windows.Forms.Button btAleracaoRotulo;
        private System.Windows.Forms.Button BtComboBox;
    }
}

