using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using SistemaCursos.Model;

namespace SistemaCursos.DAL
{
    public class AlunoDAL
    {
        public void Inserir(Aluno a)
        {
            using (var conn = Conexao.GetConnection())
            {
                string sql = @"INSERT INTO aluno 
                    (ra, nome, endereco, cidade, uf, telefone, celular, data_nasc)
                    VALUES (@ra, @nome, @endereco, @cidade, @uf, @telefone, @celular, @data_nasc)";

                using (var cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@ra", a.Ra);
                    cmd.Parameters.AddWithValue("@nome", a.Nome);
                    cmd.Parameters.AddWithValue("@endereco", a.Endereco);
                    cmd.Parameters.AddWithValue("@cidade", a.Cidade);
                    cmd.Parameters.AddWithValue("@uf", a.Uf);
                    cmd.Parameters.AddWithValue("@telefone", (object)a.Telefone ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@celular", a.Celular);
                    cmd.Parameters.AddWithValue("@data_nasc", a.DataNascimento);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public List<Aluno> Listar()
        {
            var lista = new List<Aluno>();
            using (var conn = Conexao.GetConnection())
            {
                string sql = "SELECT * FROM aluno ORDER BY nome";
                using (var cmd = new SqlCommand(sql, conn))
                using (var dr = cmd.ExecuteReader())
                {
                    while (dr.Read())
                    {
                        lista.Add(new Aluno
                        {
                            Ra = Convert.ToInt32(dr["ra"]),
                            Nome = dr["nome"].ToString(),
                            Endereco = dr["endereco"].ToString(),
                            Cidade = dr["cidade"].ToString(),
                            Uf = dr["uf"].ToString(),
                            Telefone = dr["telefone"]?.ToString() ?? "",
                            Celular = dr["celular"]?.ToString() ?? "",
                            DataNascimento = Convert.ToDateTime(dr["data_nasc"])
                        });
                    }
                }
            }
            return lista;
        }

        public void Excluir(int ra)
        {
            using (var conn = Conexao.GetConnection())
            {
                string sql = "DELETE FROM aluno WHERE ra = @ra";
                using (var cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@ra", ra);
                    cmd.ExecuteNonQuery();
                }
            }
        }
    }
}