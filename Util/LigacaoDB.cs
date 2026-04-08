using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Data.SqlClient;

namespace Teste_Banco
{
    internal class LigacaoDB
    {
        private readonly string url = @"Data Source = . ; Initial Catalog = Banco; Integrated Security = True; TrustServerCertificate = True";

        public SqlConnection GetConnection()
        {
            return new SqlConnection(url);
        }

        public SqlConnection abrirLigacao()
        {
            SqlConnection conn = new SqlConnection(url);
            conn.Open();
            return conn;
        }
    }
}
