using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Teste_Banco
{
    public class Cliente
    {
        // Atributos
        private string nome;
        private string senha;
        private int idUtilizador;
        private Nivel nivel;
        public enum Nivel
        {
            Admin, User
        }

        public string Nome { get => nome; set => nome = value; }
        public string Senha { get => senha; set => senha = value; }
        public Nivel nivelUtilizador { get => nivel; set => nivel = value; }
        public int IdUtilizador { get => idUtilizador; set => idUtilizador = value; }

        // Construtor
        public Cliente(string nome, string senha, Nivel nivel)
        {
            this.nome = nome;
            this.senha = senha;
            this.nivel = nivel;
        }
    }
}
