using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using SistemaCursos.Model;

namespace SistemaCursos.DAL
{
    public class CursoDAL
    {
        public void Inserir(Curso c)
        {
            using (var conn = Conexao.GetConnection())
            {
                string sql = "INSERT INTO curso (sigla, nome, area) VALUES (@sigla, @nome, @area)";
                using (var cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@sigla", c.Sigla);
                    cmd.Parameters.AddWithValue("@nome", c.Nome);
                    cmd.Parameters.AddWithValue("@area", c.Area);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public List<Curso> Listar()
        {
            var lista = new List<Curso>();
            using (var conn = Conexao.GetConnection())
            {
                string sql = "SELECT * FROM curso ORDER BY nome";
                using (var cmd = new SqlCommand(sql, conn))
                using (var dr = cmd.ExecuteReader())
                {
                    while (dr.Read())
                    {
                        lista.Add(new Curso
                        {
                            Cod = Convert.ToInt32(dr["cod"]),
                            Sigla = dr["sigla"].ToString(),
                            Nome = dr["nome"].ToString(),
                            Area = dr["area"].ToString()
                        });
                    }
                }
            }
            return lista;
        }

        public void Atualizar(Curso c)
        {
            using (var conn = Conexao.GetConnection())
            {
                string sql = "UPDATE curso SET sigla=@sigla, nome=@nome, area=@area WHERE cod=@cod";
                using (var cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@sigla", c.Sigla);
                    cmd.Parameters.AddWithValue("@nome", c.Nome);
                    cmd.Parameters.AddWithValue("@area", c.Area);
                    cmd.Parameters.AddWithValue("@cod", c.Cod);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public void Excluir(int cod)
        {
            using (var conn = Conexao.GetConnection())
            {
                string sql = "DELETE FROM curso WHERE cod=@cod";
                using (var cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@cod", cod);
                    cmd.ExecuteNonQuery();
                }
            }
        }
    }
}
