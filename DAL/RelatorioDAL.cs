using System;
using System.Data;
using System.Data.SqlClient;

namespace SistemaCursos.DAL
{
    public class RelatorioDAL
    {
        public DataTable ObterAlunosPorCurso()
        {
            DataTable dt = new DataTable();

            using (var conn = Conexao.GetConnection())
            {
                string sql = @"
                    SELECT 
                        c.nome AS Curso,
                        a.ra AS RA,
                        a.nome AS Aluno,
                        a.cidade AS Cidade,
                        a.uf AS UF,
                        m.status AS Status
                    FROM matriculas m
                    INNER JOIN alunos a ON m.ra_aluno = a.ra
                    INNER JOIN cursos c ON m.cod_curso = c.codigo
                    ORDER BY c.nome, a.nome";

                using (var cmd = new SqlCommand(sql, conn))
                using (var da = new SqlDataAdapter(cmd))
                {
                    da.Fill(dt);
                }
            }

            return dt;
        }
    }
}