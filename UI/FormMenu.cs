using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Teste_Banco.UI;

namespace Teste_Banco
{
    public partial class FormMenu : Form
    {
        public FormMenu()
        {
            InitializeComponent();
        }

        private void FormMenu_Load(object sender, EventArgs e)
        {
            if (Sessao.Nome != null)
            {
                lblUser.Text = "Bem vindo, " + Sessao.Nivel + "\n" + Sessao.Nome + ".";
            }
            else
            {
                lblUser.Text = "Bem vindo, Utilizador.";
            }
        }

        private void contasToolStripMenuItem_Click(object sender, EventArgs e)
        {
           
        }

        private void acercaToolStripMenuItem_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Banco @2026\nContas Bancárias\nUtilizador: " + Sessao.Nivel + ", " + Sessao.Nome, "Sobre", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
        }

        private void sairToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Sessao.limpar();
            
            Form1 login = new Form1();
            this.Close();
            login.Show();
        }

        private void abrirToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FormCriarConta formCriar = new FormCriarConta(0);
            formCriar.ShowDialog();
        }

        private void consultarToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FormConsultar formConsultar = new FormConsultar(FormConsultar.Consulta.consultaContas);
            formConsultar.ShowDialog();
        }

        private void inserirToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FormCriarCliente formCriarCliente = new FormCriarCliente(0);
            formCriarCliente.ShowDialog();
        }

        private void consultarToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            FormConsultar formConsultar = new FormConsultar(FormConsultar.Consulta.consultaClientes);
            formConsultar.ShowDialog(); 
        }

        private void depositarToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FormLevantarDepositar formOperacoes = new FormLevantarDepositar(FormLevantarDepositar.op.depositar);
            formOperacoes.ShowDialog();
        }

        private void levantarToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FormLevantarDepositar formOperacoes = new FormLevantarDepositar(FormLevantarDepositar.op.levantar);
            formOperacoes.ShowDialog();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            FormConsultarContasUtilizador formConsultarContasUtilizador = new FormConsultarContasUtilizador(0 , FormLevantarDepositar.op.levantar, false);
            formConsultarContasUtilizador.ShowDialog();
        }
    }
}
