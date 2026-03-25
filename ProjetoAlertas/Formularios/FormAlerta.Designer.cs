namespace ProjetoAlertas.Formularios
{
    partial class FormAlerta
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.btPergunta = new System.Windows.Forms.Button();
            this.btErro = new System.Windows.Forms.Button();
            this.btAtencao = new System.Windows.Forms.Button();
            this.BtInformacao = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.brExemplo = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // btPergunta
            // 
            this.btPergunta.BackColor = System.Drawing.SystemColors.ControlDark;
            this.btPergunta.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btPergunta.Location = new System.Drawing.Point(211, 321);
            this.btPergunta.Name = "btPergunta";
            this.btPergunta.Size = new System.Drawing.Size(385, 35);
            this.btPergunta.TabIndex = 9;
            this.btPergunta.Text = "PERGUNTA";
            this.btPergunta.UseVisualStyleBackColor = false;
            this.btPergunta.Click += new System.EventHandler(this.btPergunta_Click);
            // 
            // btErro
            // 
            this.btErro.BackColor = System.Drawing.SystemColors.ControlDark;
            this.btErro.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btErro.Location = new System.Drawing.Point(211, 250);
            this.btErro.Name = "btErro";
            this.btErro.Size = new System.Drawing.Size(385, 35);
            this.btErro.TabIndex = 8;
            this.btErro.Text = "ERRO";
            this.btErro.UseVisualStyleBackColor = false;
            this.btErro.Click += new System.EventHandler(this.btErro_Click);
            // 
            // btAtencao
            // 
            this.btAtencao.BackColor = System.Drawing.SystemColors.ControlDark;
            this.btAtencao.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btAtencao.Location = new System.Drawing.Point(211, 176);
            this.btAtencao.Name = "btAtencao";
            this.btAtencao.Size = new System.Drawing.Size(385, 35);
            this.btAtencao.TabIndex = 7;
            this.btAtencao.Text = "ATENÇÃO";
            this.btAtencao.UseVisualStyleBackColor = false;
            this.btAtencao.Click += new System.EventHandler(this.btAtencao_Click);
            // 
            // BtInformacao
            // 
            this.BtInformacao.BackColor = System.Drawing.SystemColors.ControlDark;
            this.BtInformacao.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.BtInformacao.Location = new System.Drawing.Point(211, 106);
            this.BtInformacao.Name = "BtInformacao";
            this.BtInformacao.Size = new System.Drawing.Size(385, 35);
            this.BtInformacao.TabIndex = 6;
            this.BtInformacao.Text = "INFORMAÇÃO";
            this.BtInformacao.UseVisualStyleBackColor = false;
            this.BtInformacao.Click += new System.EventHandler(this.BtInformacao_Click);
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
            this.label1.TabIndex = 5;
            this.label1.Text = "ALERTAS DE INTERAÇÃO COM USUARIO";
            this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // brExemplo
            // 
            this.brExemplo.BackColor = System.Drawing.SystemColors.ControlDark;
            this.brExemplo.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.brExemplo.Location = new System.Drawing.Point(211, 389);
            this.brExemplo.Name = "brExemplo";
            this.brExemplo.Size = new System.Drawing.Size(385, 35);
            this.brExemplo.TabIndex = 10;
            this.brExemplo.Text = "EXEMPLO";
            this.brExemplo.UseVisualStyleBackColor = false;
            this.brExemplo.Click += new System.EventHandler(this.brExemplo_Click);
            // 
            // FormAlerta
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.brExemplo);
            this.Controls.Add(this.btPergunta);
            this.Controls.Add(this.btErro);
            this.Controls.Add(this.btAtencao);
            this.Controls.Add(this.BtInformacao);
            this.Controls.Add(this.label1);
            this.Name = "FormAlerta";
            this.Text = "FormAlerta";
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button btPergunta;
        private System.Windows.Forms.Button btErro;
        private System.Windows.Forms.Button btAtencao;
        private System.Windows.Forms.Button BtInformacao;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button brExemplo;
    }
}