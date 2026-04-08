using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Teste_Banco
{
    internal class Sessao
    {
        private static int idUtilizador;
        private static string nome;
        private static string nivel;

        public static int IdUtilizador { get => idUtilizador; set => idUtilizador = value; }
        public static string Nome { get => nome; set => nome = value; }
        public static string Nivel { get => nivel; set => nivel = value; }

        public static void limpar()
        {
            idUtilizador = 0;
            nome = null;
        }
    }
}
