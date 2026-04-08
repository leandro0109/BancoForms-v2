using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Teste_Banco.Service;

namespace Teste_Banco.UI
{
    public partial class FormConsultar : Form
    {
        ContaService contaService = new ContaService();
        ClienteService clienteService = new ClienteService();
        private Consulta consulta;

        public enum Consulta
        {
            consultaClientes, consultaContas
        }

        public FormConsultar(Consulta consulta)
        {
            InitializeComponent();
            this.consulta = consulta;
        }

        private void dgvContas_CellMouseDown(object sender, DataGridViewCellMouseEventArgs e)
        {
            if (e.Button == MouseButtons.Right && e.RowIndex >= 0)
            {
                dgvContas.ClearSelection();
                dgvContas.Rows[e.RowIndex].Selected = true;
                contextMenuStrip1.Show(Cursor.Position);
            }
        }

        private void FormConsultar_Load(object sender, EventArgs e)
        {
            dgvContas.RowHeadersVisible = false;
            dgvContas.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            if (consulta == Consulta.consultaContas)
            {
                dgvContas.DataSource = contaService.listarContas();
                dgvContas.Columns["saldo"].DefaultCellStyle.Format = "C2";
                dgvContas.Columns["limite_credito"].DefaultCellStyle.Format = "C2";
            }
            else if (consulta == Consulta.consultaClientes)
            {
                dgvContas.DataSource = clienteService.listarClientes();
            }
        }

        public void apagar(string item, string campo)
        {
            if (dgvContas.SelectedRows.Count == 0)
            {
                MessageBox.Show($"Selecione {item}", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!int.TryParse(dgvContas.SelectedRows[0].Cells[campo].Value.ToString(), out int num))
            {
                MessageBox.Show($"Erro ao apagar {campo}", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            DialogResult ds = MessageBox.Show("Confirma que deseja apagar?", "Confirmar", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (ds == DialogResult.Yes)
            {
                if (consulta == Consulta.consultaClientes)
                {
                    clienteService.apagarCliente(num);
                    MessageBox.Show($"{item} apagado com sucesso", "Sucesso", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    dgvContas.DataSource = clienteService.listarClientes();
                }
                else if (consulta == Consulta.consultaContas)
                {
                    contaService.apagarConta(num);
                    MessageBox.Show($"{item} apagada com sucesso", "Sucesso", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    dgvContas.DataSource = contaService.listarContas();
                }
            }
        }

        private void apagarToolStripMenuItem_Click_1(object sender, EventArgs e)
        {
            if (consulta == Consulta.consultaClientes)
            {
                apagar("Cliente", "Id");
            } else if (consulta == Consulta.consultaContas)
            {
                apagar("Conta", "numero_conta");
            }
        }

        private void editarToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (consulta == Consulta.consultaContas)
            {
                if (dgvContas.SelectedRows.Count == 0)
                {
                    MessageBox.Show("Selecione uma conta", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (!int.TryParse(dgvContas.SelectedRows[0].Cells["numero_conta"].Value.ToString(), out int num))
                {
                    MessageBox.Show("Erro ao selecionar conta", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                FormCriarConta formCriarConta = new FormCriarConta(num);
                formCriarConta.ShowDialog();
                dgvContas.DataSource = contaService.listarContas();
            } else if (consulta == Consulta.consultaClientes)
            {
                if (dgvContas.SelectedRows.Count == 0)
                {
                    MessageBox.Show("Selecione um cliente", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (!int.TryParse(dgvContas.SelectedRows[0].Cells["Id"].Value.ToString(), out int num))
                {
                    MessageBox.Show("Erro ao selecionar cliente", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                FormCriarCliente formCriarCliente = new FormCriarCliente(num);
                formCriarCliente.ShowDialog();
                dgvContas.DataSource = clienteService.listarClientes();
            }
        }

        private void dgvContas_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}
