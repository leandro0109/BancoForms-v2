using System;
using System.Collections.Generic;
using System.Data;
using Microsoft.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Teste_Banco.Service
{
    internal class ClienteService
    {
        LigacaoDB db = new LigacaoDB();

        public DataTable listarClientes()
        {
            try
            {
                using (SqlConnection conn = db.GetConnection())
                {
                    conn.Open();

                    string sql = "SELECT idUtilizador as Id, nome as Nome, nivel as Nivel FROM utilizadores";

                    DataTable dt = new DataTable();
                    SqlDataAdapter da = new SqlDataAdapter(sql, conn);
                    da.Fill(dt);
                    return dt;
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Erro ao listar os clientes" + ex.Message);
            }
        }

        public void inserirClientes(Cliente cliente)
        {
            try
            {
                using (SqlConnection conn = db.GetConnection())
                {
                    conn.Open();

                    string sql = @"INSERT INTO utilizadores (nome, senha, nivel)" +
                        "VALUES(@nome, @senha, @nivel)";

                    using (SqlCommand cmd = new SqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@nome", cliente.Nome);
                        cmd.Parameters.AddWithValue("@senha", cliente.Senha);
                        cmd.Parameters.AddWithValue("@nivel", cliente.nivelUtilizador.ToString());

                        cmd.ExecuteNonQuery();
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Erro ao adicionar cliente" + ex.Message);
            }
        }

        public void apagarCliente(int id)
        {
            try
            {
                using (SqlConnection conn = db.GetConnection())
                {
                    conn.Open();

                    string sql = @"DELETE FROM utilizadores WHERE idUtilizador = @id";

                    using (SqlCommand cmd = new SqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@id", id);
                        cmd.ExecuteNonQuery();
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Erro ao apagar cliente: " + ex.Message);
            }
        }

        public void editarCliente(Cliente cliente)
        {
            try
            {
                using (SqlConnection conn = db.GetConnection())
                {
                    conn.Open();

                    string sql;
                    if (!string.IsNullOrWhiteSpace(cliente.Senha))
                    {
                        sql = @"UPDATE utilizadores " +
                        "SET nome = @nome, senha = @senha, nivel = @nivel " +
                        "WHERE idUtilizador = @id";
                    }
                    else
                    {
                        sql = @"UPDATE utilizadores " +
                       "SET nome = @nome, nivel = @nivel " +
                       "WHERE idUtilizador = @id";
                    }

                    using (SqlCommand cmd = new SqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@nome", cliente.Nome);
                        if (!string.IsNullOrWhiteSpace(cliente.Senha))
                        {
                            cmd.Parameters.AddWithValue("@senha", cliente.Senha);
                        }
                        cmd.Parameters.AddWithValue("@nivel", cliente.nivelUtilizador.ToString());
                        cmd.Parameters.AddWithValue("@id", cliente.IdUtilizador);

                        cmd.ExecuteNonQuery();
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Erro ao editar utilizador: " + ex.Message);
            }

        }

        public DataRow buscarCliente(int id)
        {
            try
            {
                using (SqlConnection conn = db.GetConnection())
                {
                    conn.Open();

                    string sql = @"SELECT nome as Nome, nivel as Nivel FROM utilizadores WHERE idUtilizador = @id";

                    SqlDataAdapter data = new SqlDataAdapter(sql, conn);
                    data.SelectCommand.Parameters.AddWithValue("@id", id);

                    DataTable dt = new DataTable();
                    data.Fill(dt);

                    return dt.Rows[0];
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Erro ao buscar cliente: " + ex.Message);
            }
        }
    }
}
