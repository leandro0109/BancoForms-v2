namespace Teste_Banco.UI
{
    partial class FormConsultarContasUtilizador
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
            this.dgvContasUtilizador = new System.Windows.Forms.DataGridView();
            this.filedialog = new System.Windows.Forms.OpenFileDialog();
            ((System.ComponentModel.ISupportInitialize)(this.dgvContasUtilizador)).BeginInit();
            this.SuspendLayout();
            // 
            // dgvContasUtilizador
            // 
            this.dgvContasUtilizador.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvContasUtilizador.Location = new System.Drawing.Point(12, 12);
            this.dgvContasUtilizador.Name = "dgvContasUtilizador";
            this.dgvContasUtilizador.Size = new System.Drawing.Size(544, 339);
            this.dgvContasUtilizador.TabIndex = 0;
            this.dgvContasUtilizador.CellMouseDown += new System.Windows.Forms.DataGridViewCellMouseEventHandler(this.dgvContasUtilizador_CellMouseDown);
            // 
            // filedialog
            // 
            this.filedialog.FileName = "openFileDialog1";
            // 
            // FormConsultarContasUtilizador
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(570, 363);
            this.Controls.Add(this.dgvContasUtilizador);
            this.Name = "FormConsultarContasUtilizador";
            this.Text = "FormConsultarContasUtilizador";
            this.Load += new System.EventHandler(this.FormConsultarContasUtilizador_Load);
            this.Shown += new System.EventHandler(this.FormConsultarContasUtilizador_Shown);
            ((System.ComponentModel.ISupportInitialize)(this.dgvContasUtilizador)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.DataGridView dgvContasUtilizador;
        private System.Windows.Forms.OpenFileDialog filedialog;
    }
}