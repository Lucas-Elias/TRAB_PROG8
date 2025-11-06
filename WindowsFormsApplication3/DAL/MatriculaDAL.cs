using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using SistemaCursos.Model;

namespace SistemaCursos.DAL
{
    public class MatriculaDAL
    {
        public void Inserir(Matricula m)
        {
            using (var conn = Conexao.GetConnection())
            {
                string sql = @"INSERT INTO matricula (ra, cod, data_matricula, status)
                               VALUES (@ra, @cod, @data, @status)";
                using (var cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@ra", m.Ra);
                    cmd.Parameters.AddWithValue("@cod", m.Cod);
                    cmd.Parameters.AddWithValue("@data", m.DataMatricula);
                    cmd.Parameters.AddWithValue("@status", m.Status);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public List<Matricula> Listar()
        {
            var lista = new List<Matricula>();
            using (var conn = Conexao.GetConnection())
            {
                string sql = @"SELECT m.id, m.data_matricula, m.status,
                                      a.ra, a.nome AS aluno,
                                      c.cod, c.nome AS curso
                               FROM matricula m
                               JOIN aluno a ON m.ra = a.ra
                               JOIN curso c ON m.cod = c.cod
                               ORDER BY m.data_matricula DESC";

                using (var cmd = new SqlCommand(sql, conn))
                using (var dr = cmd.ExecuteReader())
                {
                    while (dr.Read())
                    {
                        lista.Add(new Matricula
                        {
                            Id = Convert.ToInt32(dr["id"]),
                            Ra = Convert.ToInt32(dr["ra"]),
                            Cod = Convert.ToInt32(dr["cod"]),
                            NomeAluno = dr["aluno"].ToString(),
                            NomeCurso = dr["curso"].ToString(),
                            DataMatricula = Convert.ToDateTime(dr["data_matricula"]),
                            Status = dr["status"].ToString()
                        });
                    }
                }
            }
            return lista;
        }

        public void Excluir(int id)
        {
            using (var conn = Conexao.GetConnection())
            {
                string sql = "DELETE FROM matricula WHERE id=@id";
                using (var cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@id", id);
                    cmd.ExecuteNonQuery();
                }
            }
        }
    }
}