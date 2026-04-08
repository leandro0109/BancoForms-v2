namespace Teste_Banco
{
    partial class FormCriarConta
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormCriarConta));
            this.lblCliente = new System.Windows.Forms.Label();
            this.lblTaxa = new System.Windows.Forms.Label();
            this.lblLimite = new System.Windows.Forms.Label();
            this.lblSaldo = new System.Windows.Forms.Label();
            this.lblTipoConta = new System.Windows.Forms.Label();
            this.lblNumeroConta = new System.Windows.Forms.Label();
            this.txtNumConta = new System.Windows.Forms.TextBox();
            this.txtSaldo = new System.Windows.Forms.TextBox();
            this.txtLimite = new System.Windows.Forms.TextBox();
            this.txtTaxa = new System.Windows.Forms.TextBox();
            this.cbTipoConta = new System.Windows.Forms.ComboBox();
            this.cbCliente = new System.Windows.Forms.ComboBox();
            this.btnGuardar = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // lblCliente
            // 
            this.lblCliente.AutoSize = true;
            this.lblCliente.BackColor = System.Drawing.Color.Transparent;
            this.lblCliente.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.lblCliente.Location = new System.Drawing.Point(236, 53);
            this.lblCliente.Name = "lblCliente";
            this.lblCliente.Size = new System.Drawing.Size(58, 20);
            this.lblCliente.TabIndex = 0;
            this.lblCliente.Text = "Cliente";
            // 
            // lblTaxa
            // 
            this.lblTaxa.AutoSize = true;
            this.lblTaxa.BackColor = System.Drawing.Color.Transparent;
            this.lblTaxa.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.lblTaxa.Location = new System.Drawing.Point(236, 313);
            this.lblTaxa.Name = "lblTaxa";
            this.lblTaxa.Size = new System.Drawing.Size(43, 20);
            this.lblTaxa.TabIndex = 1;
            this.lblTaxa.Text = "Taxa";
            // 
            // lblLimite
            // 
            this.lblLimite.AutoSize = true;
            this.lblLimite.BackColor = System.Drawing.Color.Transparent;
            this.lblLimite.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.lblLimite.Location = new System.Drawing.Point(236, 261);
            this.lblLimite.Name = "lblLimite";
            this.lblLimite.Size = new System.Drawing.Size(51, 20);
            this.lblLimite.TabIndex = 2;
            this.lblLimite.Text = "Limite";
            // 
            // lblSaldo
            // 
            this.lblSaldo.AutoSize = true;
            this.lblSaldo.BackColor = System.Drawing.Color.Transparent;
            this.lblSaldo.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.lblSaldo.Location = new System.Drawing.Point(236, 152);
            this.lblSaldo.Name = "lblSaldo";
            this.lblSaldo.Size = new System.Drawing.Size(50, 20);
            this.lblSaldo.TabIndex = 3;
            this.lblSaldo.Text = "Saldo";
            // 
            // lblTipoConta
            // 
            this.lblTipoConta.AutoSize = true;
            this.lblTipoConta.BackColor = System.Drawing.Color.Transparent;
            this.lblTipoConta.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.lblTipoConta.Location = new System.Drawing.Point(236, 208);
            this.lblTipoConta.Name = "lblTipoConta";
            this.lblTipoConta.Size = new System.Drawing.Size(108, 20);
            this.lblTipoConta.TabIndex = 4;
            this.lblTipoConta.Text = "Tipo de Conta";
            // 
            // lblNumeroConta
            // 
            this.lblNumeroConta.AutoSize = true;
            this.lblNumeroConta.BackColor = System.Drawing.Color.Transparent;
            this.lblNumeroConta.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.lblNumeroConta.Location = new System.Drawing.Point(236, 102);
            this.lblNumeroConta.Name = "lblNumeroConta";
            this.lblNumeroConta.Size = new System.Drawing.Size(134, 20);
            this.lblNumeroConta.TabIndex = 5;
            this.lblNumeroConta.Text = "Número da Conta";
            // 
            // txtNumConta
            // 
            this.txtNumConta.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.txtNumConta.Location = new System.Drawing.Point(411, 96);
            this.txtNumConta.Name = "txtNumConta";
            this.txtNumConta.Size = new System.Drawing.Size(141, 26);
            this.txtNumConta.TabIndex = 6;
            // 
            // txtSaldo
            // 
            this.txtSaldo.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.txtSaldo.Location = new System.Drawing.Point(411, 146);
            this.txtSaldo.Name = "txtSaldo";
            this.txtSaldo.Size = new System.Drawing.Size(141, 26);
            this.txtSaldo.TabIndex = 7;
            // 
            // txtLimite
            // 
            this.txtLimite.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.txtLimite.Location = new System.Drawing.Point(411, 255);
            this.txtLimite.Name = "txtLimite";
            this.txtLimite.Size = new System.Drawing.Size(141, 26);
            this.txtLimite.TabIndex = 8;
            // 
            // txtTaxa
            // 
            this.txtTaxa.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.txtTaxa.Location = new System.Drawing.Point(411, 307);
            this.txtTaxa.Name = "txtTaxa";
            this.txtTaxa.Size = new System.Drawing.Size(141, 26);
            this.txtTaxa.TabIndex = 9;
            // 
            // cbTipoConta
            // 
            this.cbTipoConta.Cursor = System.Windows.Forms.Cursors.Hand;
            this.cbTipoConta.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbTipoConta.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.cbTipoConta.FormattingEnabled = true;
            this.cbTipoConta.Location = new System.Drawing.Point(411, 200);
            this.cbTipoConta.Name = "cbTipoConta";
            this.cbTipoConta.Size = new System.Drawing.Size(141, 28);
            this.cbTipoConta.TabIndex = 10;
            this.cbTipoConta.SelectedIndexChanged += new System.EventHandler(this.cbTipoConta_SelectedIndexChanged);
            // 
            // cbCliente
            // 
            this.cbCliente.Cursor = System.Windows.Forms.Cursors.Hand;
            this.cbCliente.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbCliente.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.cbCliente.FormattingEnabled = true;
            this.cbCliente.Location = new System.Drawing.Point(413, 45);
            this.cbCliente.Name = "cbCliente";
            this.cbCliente.Size = new System.Drawing.Size(139, 28);
            this.cbCliente.TabIndex = 11;
            // 
            // btnGuardar
            // 
            this.btnGuardar.BackColor = System.Drawing.Color.Gainsboro;
            this.btnGuardar.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnGuardar.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.btnGuardar.Location = new System.Drawing.Point(453, 363);
            this.btnGuardar.Name = "btnGuardar";
            this.btnGuardar.Size = new System.Drawing.Size(99, 32);
            this.btnGuardar.TabIndex = 12;
            this.btnGuardar.Text = "Guardar";
            this.btnGuardar.UseVisualStyleBackColor = false;
            this.btnGuardar.Click += new System.EventHandler(this.btnGuardar_Click);
            // 
            // FormCriarConta
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.LightGray;
            this.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("$this.BackgroundImage")));
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ClientSize = new System.Drawing.Size(564, 406);
            this.Controls.Add(this.btnGuardar);
            this.Controls.Add(this.cbCliente);
            this.Controls.Add(this.cbTipoConta);
            this.Controls.Add(this.txtTaxa);
            this.Controls.Add(this.txtLimite);
            this.Controls.Add(this.txtSaldo);
            this.Controls.Add(this.txtNumConta);
            this.Controls.Add(this.lblNumeroConta);
            this.Controls.Add(this.lblTipoConta);
            this.Controls.Add(this.lblSaldo);
            this.Controls.Add(this.lblLimite);
            this.Controls.Add(this.lblTaxa);
            this.Controls.Add(this.lblCliente);
            this.DoubleBuffered = true;
            this.Name = "FormCriarConta";
            this.Text = "FormCriarConta";
            this.Load += new System.EventHandler(this.FormCriarConta_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblCliente;
        private System.Windows.Forms.Label lblTaxa;
        private System.Windows.Forms.Label lblLimite;
        private System.Windows.Forms.Label lblSaldo;
        private System.Windows.Forms.Label lblTipoConta;
        private System.Windows.Forms.Label lblNumeroConta;
        private System.Windows.Forms.TextBox txtNumConta;
        private System.Windows.Forms.TextBox txtSaldo;
        private System.Windows.Forms.TextBox txtLimite;
        private System.Windows.Forms.TextBox txtTaxa;
        private System.Windows.Forms.ComboBox cbTipoConta;
        private System.Windows.Forms.ComboBox cbCliente;
        private System.Windows.Forms.Button btnGuardar;
    }
}