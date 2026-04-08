using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Teste_Banco
{
    public partial class Form1 : Form
    {
        LoginService loginService = new LoginService();
        private int tentativas = 0;

        public Form1()
        {
            InitializeComponent();
            this.AcceptButton = btnLogin;
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtUsername.Text) || string.IsNullOrWhiteSpace(txtPassword.Text))
            {
                MessageBox.Show("Preencha todos os campos", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                tentativas++;
                return;
            }

            try
            {
                bool ok = loginService.login(txtUsername.Text, txtPassword.Text, out string nome, out int id, out string nivel);

                if (ok)
                {
                    Sessao.Nome = nome;
                    Sessao.IdUtilizador = id;
                    Sessao.Nivel = nivel;

                    MessageBox.Show("Bem vindo, " + Sessao.Nivel + "\n" + nome, "Sucesso", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    FormMenu menu = new FormMenu();
                    menu.Show();
                    this.Hide();
                }
                else
                {
                    tentativas++;
                    MessageBox.Show("Dados Inválidos", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtUsername.Clear();
                    txtPassword.Clear();
                    txtUsername.Focus();

                    if (tentativas >= 3)
                    {
                        MessageBox.Show("Demasiadas Tentativas");
                        Application.Exit();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro: " + ex.Message, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void Form1_FormClosed(object sender, FormClosedEventArgs e)
        {
        }
    }
}
