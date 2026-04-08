using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Teste_Banco.Service;
using Teste_Banco.UI;

namespace Teste_Banco
{
    public partial class FormCriarConta : Form
    {
        ClienteService clienteService = new ClienteService();
        ContaService contaService = new ContaService();
        int numeroConta = 0;
        int idCliente;

        public FormCriarConta(int numConta)
        {
            InitializeComponent();
            numeroConta = numConta;
        }

        private void FormCriarConta_Load(object sender, EventArgs e)
        {
            cbTipoConta.Items.Clear();
            cbTipoConta.Items.Add("Ordem");
            cbTipoConta.Items.Add("Prazo");

            DataTable dtClientes = clienteService.listarClientes();
            cbCliente.DataSource = dtClientes;
            cbCliente.DisplayMember = "Nome";
            cbCliente.ValueMember = "Id";

            if (numeroConta != 0)
            {
                DataRow conta = contaService.buscarConta(numeroConta);

                if (conta != null)
                {
                    cbCliente.SelectedValue = conta["ID_utilizador"];
                    txtNumConta.Text = conta["numero_conta"].ToString();
                    txtSaldo.Text = conta["saldo"].ToString();
                    cbTipoConta.Text = conta["tipo_conta"].ToString();
                    txtLimite.Text = conta["limite_credito"].ToString();
                    txtTaxa.Text = conta["taxa_juros"].ToString();

                    cbCliente.Enabled = false;
                    txtNumConta.Enabled = false;
                }
            }
        }

        private void cbTipoConta_SelectedIndexChanged(object sender, EventArgs e)
        {
            string tipo = cbTipoConta.SelectedItem.ToString();
            if(tipo == "Ordem")
            {
                txtLimite.Visible = true;
                lblLimite.Visible = true;

                txtTaxa.Visible = false;
                lblTaxa.Visible = false;

                txtTaxa.Clear();
            }
            else
            {
                txtLimite.Visible = false;
                lblLimite.Visible = false;

                txtTaxa.Visible = true;
                lblTaxa.Visible = true;

                txtLimite.Clear();
            }
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtNumConta.Text) || string.IsNullOrWhiteSpace(txtSaldo.Text) || cbTipoConta.SelectedIndex == -1 || cbCliente.SelectedIndex == -1)
            {
                MessageBox.Show("Preencha todos os campos", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!int.TryParse(txtNumConta.Text, out int num))
            {
                MessageBox.Show("Número de conta inválido", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
 
            if (!double.TryParse(txtSaldo.Text, out double saldo))
            {
                MessageBox.Show("Saldo inválido", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            idCliente = (int)cbCliente.SelectedValue;
            string tipo = cbTipoConta.SelectedItem.ToString();
            double limite = 0, taxa = 0;
            if (tipo == "Ordem")
            {
                if (string.IsNullOrWhiteSpace(txtLimite.Text))
                {
                    MessageBox.Show("Insira o limite", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (!double.TryParse(txtLimite.Text, out limite))
                {
                    MessageBox.Show("Limite Inválido", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
            }
            else
            {
                if (string.IsNullOrWhiteSpace(txtTaxa.Text))
                {
                    MessageBox.Show("Insira a taxa", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (!double.TryParse(txtTaxa.Text, out taxa))
                {
                    MessageBox.Show("Taxa Inválida", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
            }

            try
            {
                if (numeroConta == 0)
                {
                    contaService.inserirConta(num, saldo, tipo, idCliente, taxa, limite);
                    MessageBox.Show("Conta criada com sucesso", "Sucesso", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    this.Close();
                }
                else
                {
                    contaService.editarConta(numeroConta, saldo, tipo, taxa, limite);
                    MessageBox.Show("Conta editada com sucesso", "Sucesso", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    this.Close();
                } 
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro na criação/edição de conta: " + ex.Message, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
