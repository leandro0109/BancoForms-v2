using Microsoft.IdentityModel.Tokens;
using System;
using System.Collections.Generic;
using System.Data.Common;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Data.SqlClient;
using System.Data;

namespace Teste_Banco
{
    internal class ContaService
    {
        private readonly LigacaoDB db = new LigacaoDB();

        public void inserirConta(int numero, double saldo, string tipo, int idCliente, double taxa, double limite)
        {
            using (SqlConnection conn = db.GetConnection())
            {
                conn.Open();

                string sql = @"INSERT INTO contas_bancarias(numero_conta, saldo, tipo_conta, id_utilizador, taxa_juros, limite_credito) 
                            VALUES (@numero, @saldo, @tipo, @idCliente, @taxa, @limite)";

                using (SqlCommand cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@numero", numero);
                    cmd.Parameters.AddWithValue("@saldo", saldo);
                    cmd.Parameters.AddWithValue("@tipo", tipo);
                    cmd.Parameters.AddWithValue("@idCliente", idCliente);
                    if (tipo == "Ordem")
                    {
                        cmd.Parameters.AddWithValue("@taxa", DBNull.Value);
                        cmd.Parameters.AddWithValue("@limite", limite);
                    }
                    else
                    {
                        cmd.Parameters.AddWithValue("@taxa", taxa);
                        cmd.Parameters.AddWithValue("@limite", DBNull.Value);
                    }

                    cmd.ExecuteNonQuery();
                }
            }
        }

        public DataTable listarContas()
        {
            using (SqlConnection conn = db.GetConnection())
            {
                string sql = @"SELECT c.numero_conta, c.saldo, c.tipo_conta, c.taxa_juros, c.limite_credito, u.nome
                FROM contas_bancarias as c
                JOIN utilizadores as u
                on c.id_utilizador = u.idUtilizador";

                SqlDataAdapter data = new SqlDataAdapter(sql, conn);
                DataTable dataTable = new DataTable();
                data.Fill(dataTable);
                return dataTable;
            }
        }

        public void apagarConta(int num)
        {
            using (SqlConnection conn = db.GetConnection())
            {
                conn.Open();

                string sql = @"DELETE FROM contas_bancarias WHERE numero_conta = @num";

                using (SqlCommand cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@num", num);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public DataRow buscarConta(int num)
        {
            using (SqlConnection conn = db.GetConnection())
            {
                conn.Open();

                string sql = @"SELECT * FROM contas_bancarias WHERE numero_conta = @num";

                SqlDataAdapter data = new SqlDataAdapter(sql, conn);
                data.SelectCommand.Parameters.AddWithValue("@num", num);

                DataTable dt = new DataTable();
                data.Fill(dt);

                return dt.Rows[0];
            }
        }

        public void editarConta(int numero, double saldo, string tipo, double taxa, double limite)
        {
            using (SqlConnection conn = db.GetConnection())
            {
                conn.Open();

                string sql = @"UPDATE contas_bancarias
                        SET saldo = @saldo, tipo_conta = @tipo, taxa_juros = @taxa, limite_credito = @limite 
                        WHERE numero_conta = @numero";

                using (SqlCommand cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@numero", numero);
                    cmd.Parameters.AddWithValue("@saldo", saldo);
                    cmd.Parameters.AddWithValue("@tipo", tipo);
                    if (tipo == "Ordem")
                    {
                        cmd.Parameters.AddWithValue("@taxa", DBNull.Value);
                        cmd.Parameters.AddWithValue("@limite", limite);
                    }
                    else
                    {
                        cmd.Parameters.AddWithValue("@taxa", taxa);
                        cmd.Parameters.AddWithValue("@limite", DBNull.Value);
                    }

                    cmd.ExecuteNonQuery();
                }
            }
        }
        public void depositar(decimal valor, int num)
        {
            try
            {
                using (SqlConnection conn = db.GetConnection())
                {
                    conn.Open();

                    string sql = @"UPDATE contas_bancarias " +
                        "SET saldo += @saldo " +
                        "WHERE numero_conta = @num";

                    using (SqlCommand cmd = new SqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@saldo", valor);
                        cmd.Parameters.AddWithValue("@num", num);

                        cmd.ExecuteNonQuery();
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Erro ao depositar montante: " + ex.Message);
            }
        }

        public void levantar(decimal valor, int num)
        {
            try
            {
                using (SqlConnection conn = db.GetConnection())
                {
                    conn.Open();

                    string sql = @"UPDATE contas_bancarias " +
                        "SET saldo -= @valor " +
                        "WHERE numero_conta = @num";

                    using (SqlCommand cmd = new SqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@valor", valor);
                        cmd.Parameters.AddWithValue("@num", num);

                        cmd.ExecuteNonQuery();
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Erro ao levantar montante: " + ex.Message);
            }
          
        }

        public DataTable buscarContasUtilizador(int idUtilizador)
        {
            try
            {
                using (SqlConnection conn = db.GetConnection())
                {
                    conn.Open();

                    string sql = @"SELECT c.numero_conta, c.tipo_conta, c.saldo, c.taxa_juros, c.limite_credito, u.nome as nome_cliente, u.nivel
                            FROM contas_bancarias as c
                            JOIN utilizadores as u
                            ON c.id_utilizador = u.idUtilizador
                            WHERE c.id_utilizador = @idUtilizador";

                    SqlDataAdapter data = new SqlDataAdapter(sql, conn);
                    data.SelectCommand.Parameters.AddWithValue("@idUtilizador", idUtilizador);
                    DataTable dt = new DataTable();
                    data.Fill(dt);
                    return dt;
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Erro ao obter contas do utilizador: " + ex.Message);
            }
           
        }

    }

}

