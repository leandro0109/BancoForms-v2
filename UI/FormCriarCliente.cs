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
using static Teste_Banco.Cliente;

namespace Teste_Banco.UI
{
    public partial class FormCriarCliente : Form
    {
        ClienteService clienteService = new ClienteService();
        LoginService loginService = new LoginService();
        int idCliente = 0;
        public FormCriarCliente(int id)
        {
            InitializeComponent();
            this.idCliente = id;
        }

        private void FormCriarCliente_Load(object sender, EventArgs e)
        {
            cbNivel.Items.Clear();

            cbNivel.DataSource = Enum.GetValues(typeof(Cliente.Nivel));
            cbNivel.SelectedItem = null;

            if (idCliente != 0)
            {
                DataRow dr = clienteService.buscarCliente(idCliente);

                txtNome.Text = dr["nome"].ToString();
                cbNivel.SelectedItem = Enum.Parse(typeof(Cliente.Nivel), dr["nivel"].ToString());
                btnCriar.Text = "Guardar";
            }   
        }

        private void btnCriar_Click(object sender, EventArgs e)
        {
            if (idCliente == 0)
            {
                if (string.IsNullOrWhiteSpace(txtNome.Text) || string.IsNullOrWhiteSpace(txtSenha.Text))
                {
                    MessageBox.Show("Preencha todos os campos", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtNome.Focus();
                    return;
                }

                if (cbNivel.SelectedIndex == -1)
                {
                    MessageBox.Show("Selecione o nivel", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    cbNivel.Focus();
                    return;
                }

                try
                {
                    Cliente novoCliente = new Cliente(txtNome.Text, LoginService.gerarHashExterno(txtSenha.Text), (Cliente.Nivel)cbNivel.SelectedItem);
                    clienteService.inserirClientes(novoCliente);
                    MessageBox.Show("Sucesso ao adicionar cliente", "Sucesso", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    this.Close();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Erro ao criar conta: " + ex.Message);
                    return;
                }
            }
            else
            {
                if (string.IsNullOrWhiteSpace(txtNome.Text))
                {
                    MessageBox.Show("Insira o nome", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtNome.Focus();
                    return;
                }

                if (cbNivel.SelectedIndex == -1)
                {
                    MessageBox.Show("Selecione o nivel", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    cbNivel.Focus();
                    return;
                }

                string senha = LoginService.gerarHashExterno(txtSenha.Text);
                Cliente clienteEditado = new Cliente(txtNome.Text, senha, (Cliente.Nivel)cbNivel.SelectedItem);
                clienteEditado.IdUtilizador = idCliente;
                clienteService.editarCliente(clienteEditado);
                MessageBox.Show("Conta editada com sucesso", "Sucesso", MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.Close();
            }
        }
    }
}
