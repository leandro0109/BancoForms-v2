using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Teste_Banco.UI
{
    public partial class FormLevantarDepositar : Form
    {
        private op operacao;
        ContaService contaService = new ContaService();
        public enum op
        {
            levantar, depositar
        }

        public FormLevantarDepositar(op operacao)
        {
            InitializeComponent();
            this.operacao = operacao;
        }

        private void FormLevantarDepositar_Load(object sender, EventArgs e)
        {
            if (operacao == op.levantar)
            {
                btnOperacao.Text = "Levantar";
            }
            else if (operacao == op.depositar)
            {
                btnOperacao.Text = "Depositar";
            }
        }

        private void btnOperacao_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtValor.Text))
            {
                MessageBox.Show("Insira o montante", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtValor.Clear();
                txtValor.Focus();
                return;
            }

            if (!decimal.TryParse(txtValor.Text, out decimal valor))
            {
                MessageBox.Show("Insira um montante válido", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtValor.Clear();
                txtValor.Focus();
                return;
            }

            FormConsultarContasUtilizador formConsultarContasUtilizador = new FormConsultarContasUtilizador(valor, operacao, true);
            this.Close();
            formConsultarContasUtilizador.ShowDialog();
        }
    }
}
