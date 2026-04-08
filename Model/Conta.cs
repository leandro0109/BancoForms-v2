using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Principal;
using System.Text;
using System.Threading.Tasks;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;

namespace Teste_Banco
{
    public class Conta
    {
        // Atributos
        private int iDConta;
        private decimal saldo;
        private bool ativa;
        private TipoConta tipo;
        private Cliente cliente;
        private TipoOperacao op;

        public int IDConta { get => iDConta; set => iDConta = value; }
        public decimal Saldo { get => saldo; set => saldo = value; }
        public bool Ativa { get => ativa; set => ativa = value; }
        public TipoConta Tipo { get => tipo; set => tipo = value; }
        public Cliente Cliente { get => cliente; set => cliente = value; }
        public TipoOperacao Op { get => op; set => op = value; }

        public enum TipoConta
        {
            Ordem, Poupanca
        }

        public enum TipoOperacao
        {
            Levantamento, Depósito
        }

        // Construtor
        public Conta(int iDConta, decimal saldo, bool ativa, TipoConta tipo, Cliente cliente)
        {
            if(iDConta <= 0){
                throw new ArgumentOutOfRangeException("Conta não pode ter ID negativo ou igual a 0");
            }

            if (saldo <= 0){
                throw new ArgumentOutOfRangeException("Saldo não pode ser negativo ou igual a 0");
            }
            IDConta = iDConta;
            Saldo = saldo;
            Ativa = ativa;
            Tipo = tipo;
            this.cliente = cliente;
        }

        // Métodos
        public virtual void mostrarDados()
        {
            Console.WriteLine("ID: " + IDConta);
            Console.WriteLine("Saldo: " + Saldo);
            if(Ativa == true)
            {
                Console.WriteLine("Conta ativa");
            }
            else
            {
                Console.WriteLine("Conta inativa");
            }
            Console.WriteLine("Tipo: " + Tipo);
            Console.WriteLine("Nome: " + cliente.Nome);
        }

        public virtual void depositar(decimal valor)
        {
            if (valor > 0)
            {
                saldo += valor;
                Console.WriteLine("Depósito realizado com sucesso: " + valor + "EUR");
            }
            else
            {
                Console.WriteLine("Valor inválido");
            }
        }

        public virtual void levantar(decimal valor)
        {
            if (valor > 0 && valor <= saldo)
            {
                saldo -= valor;
            }
            else
            {
                Console.WriteLine("Valor inválido");
            }
        }

        public virtual List<Conta> mostrarContas()
        {
            return null;
        }
    }
}
