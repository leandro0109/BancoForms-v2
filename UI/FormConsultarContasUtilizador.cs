using QuestPDF.Fluent;
using QuestPDF.Infrastructure;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Teste_Banco.Service;
using static Teste_Banco.Conta;
using static Teste_Banco.UI.FormLevantarDepositar;

namespace Teste_Banco.UI
{
    public partial class FormConsultarContasUtilizador : Form
    {
        ContaService contaService = new ContaService();
        ClienteService clienteService = new ClienteService();
        decimal montante = 0;
        FormLevantarDepositar.op operacao;
        private bool click;
        DataTable dt = new DataTable();
        public FormConsultarContasUtilizador(decimal montante, FormLevantarDepositar.op operacao, bool click)
        {
            InitializeComponent();
            this.montante = montante;
            this.operacao = operacao;
            this.click = click;
        }

        private void FormConsultarContasUtilizador_Load(object sender, EventArgs e)
        {
            dgvContasUtilizador.RowHeadersVisible = false;
            dgvContasUtilizador.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            dt = contaService.buscarContasUtilizador(Sessao.IdUtilizador);
            if (dt.Rows.Count == 0)
            {
                MessageBox.Show("Não existem contas bancárias associadas a este utilizador", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                this.Close();
                return;
            }
            dgvContasUtilizador.DataSource = dt;

            dgvContasUtilizador.Columns["saldo"].DefaultCellStyle.Format = "C2";
            dgvContasUtilizador.Columns["limite_credito"].DefaultCellStyle.Format = "C2";
        }

        private void FormConsultarContasUtilizador_Shown(object sender, EventArgs e)
        {
            if (click != false)
            {
                MessageBox.Show("Clique na conta em que deseja efetuar a operação", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void dgvContasUtilizador_CellMouseDown(object sender, DataGridViewCellMouseEventArgs e)
        {
            if (click != true)
            {
                return;
            }

            if (e.RowIndex >= 0)
            {
                dgvContasUtilizador.ClearSelection();
                dgvContasUtilizador.Rows[e.RowIndex].Selected = true;

                DialogResult dr = MessageBox.Show("Confirma que deseja realizar a operação para esta conta bancária?", "Confirma", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (dr == DialogResult.Yes)
                {
                    if (!int.TryParse(dgvContasUtilizador.SelectedRows[0].Cells["numero_conta"].Value.ToString(), out int numConta))
                    {
                        MessageBox.Show("Erro ao realizar a operação", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;     
                    }

                    if (operacao == FormLevantarDepositar.op.depositar)
                    {
                        contaService.depositar(montante, numConta);
                        MessageBox.Show("Depósito realizado com sucesso", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    else if (operacao == FormLevantarDepositar.op.levantar)
                    {
                        contaService.levantar(montante, numConta);
                        MessageBox.Show("Levantamento realizado com sucesso", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    gerarInvoice(numConta);
                    this.Close();
                }
            }
        }

        private void gerarInvoice(int numConta)
        {
            DataRow dataCliente = clienteService.buscarCliente(Sessao.IdUtilizador);
            DataRow dataConta = contaService.buscarConta(numConta);

            QuestPDF.Settings.License = LicenseType.Community;

            string fileName = $"Invoice_Conta_{dataCliente["nome"]}_{dataConta["id"]}_{dataConta["tipo_conta"]}_{operacao}.pdf";
            string pasta = AppDomain.CurrentDomain.BaseDirectory;
            string caminhoCompleto = Path.Combine(pasta, fileName);

            Document.Create(container =>
            {
                container.Page(page =>
                {
                    page.Margin(30);

                    page.Header()
                        .Text($"INVOICE - CONTA #{dataConta["id"]}")
                        .FontSize(20)
                        .Bold()
                        .AlignCenter()
                        .Italic();

                    page.Content()
                    .PaddingTop(25)
                    .AlignCenter()
                    .Column(col =>
                    {
                        col.Spacing(15);
                        col.Item().Text($"Tipo de operação: {operacao}");
                        col.Item().Text($"Data: {DateTime.Now:dd/MM/yyyy}");
                        col.Item().Text($"Cliente: {dataCliente["nome"]}");
                        col.Item().Text($"Tipo de Conta: {dataConta["tipo_conta"]}");
                        col.Item().Text($"Resultado da operação: Sucesso!");
                        col.Item().Text($"Saldo Atual: {dataConta["saldo"]} €")
                            .Bold();
                    });

                    page.Footer()
                        .AlignCenter()
                        .Text("Documento gerado automaticamente pelo sistema bancário.");
                });
              
            })
            .GeneratePdf(caminhoCompleto);

            if (File.Exists(caminhoCompleto))
            {
                Process.Start(new ProcessStartInfo
                {
                    FileName = caminhoCompleto,
                    UseShellExecute = true
                });
            }
            else
            {
                MessageBox.Show("Erro: PDF não foi criado. Caminho esperado:\n" + caminhoCompleto);
            }
        }

     
    }
}
