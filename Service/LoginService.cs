using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace Teste_Banco
{
    internal class LoginService
    {
        LigacaoDB db = new LigacaoDB();

        public bool login(string username, string password, out string nome, out int id, out string nivel)
        {
            nome = "";
            id = 0;
            nivel = "";

            using (SqlConnection conn = db.GetConnection())
            {
                conn.Open();

                string sql = "SELECT idUtilizador, nome, senha, nivel FROM utilizadores WHERE nome=@u";
                SqlCommand cmd = new SqlCommand(sql, conn);

                cmd.Parameters.Add("@u", SqlDbType.VarChar).Value = username;

                SqlDataReader reader = cmd.ExecuteReader();

                if (reader.Read())
                {
                    string hashDB = reader["senha"].ToString();
                    string hashInput = gerarHash(password);

                    if (hashDB == hashInput)
                    {
                        nome = reader["nome"].ToString();
                        id = (int)reader["idUtilizador"];
                        nivel = reader["nivel"].ToString();
                        return true;
                    }
                }

                return false;
            }
        }

        private static string gerarHash(string texto)
        {
            using (SHA256 sha = SHA256.Create())
            {
                byte[] bytes = Encoding.UTF8.GetBytes(texto);
                byte[] hash = sha.ComputeHash(bytes);

                StringBuilder sb = new StringBuilder();

                foreach (byte b in hash)
                {
                    sb.Append(b.ToString("x2"));
                }

                return sb.ToString();
            }
        }

        public static string gerarHashExterno(string texto)
        {
            return gerarHash(texto);
        }
    }
}
