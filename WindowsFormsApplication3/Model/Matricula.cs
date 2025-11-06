using System;

namespace SistemaCursos.Model
{
    public class Matricula
    {
        public int Id { get; set; }
        public int Ra { get; set; }
        public int Cod { get; set; }
        public DateTime DataMatricula { get; set; }
        public string Status { get; set; }

        
        public string NomeAluno { get; set; }
        public string NomeCurso { get; set; }
    }
}
