using System;
using System.Windows.Forms;
using SistemaCursos.DAL;
using SistemaCursos.Model;

namespace SistemaCursos
{
    public partial class FrmCurso : Form
    {
        private CursoDAL cursoDAL = new CursoDAL();

        public FrmCurso()
        {
            InitializeComponent();
        }

        private void FrmCurso_Load(object sender, EventArgs e)
        {
            Listar();
        }

        private void btnSalvar_Click(object sender, EventArgs e)
        {
            var c = new Curso
            {
                Sigla = txtSigla.Text,
                Nome = txtNome.Text,
                Area = txtArea.Text
            };

            cursoDAL.Inserir(c);
            MessageBox.Show("Curso cadastrado com sucesso!");
            Listar();
        }

        private void btnAtualizar_Click(object sender, EventArgs e)
        {
            if (dgvCursos.CurrentRow != null)
            {
                var c = new Curso
                {
                    Cod = Convert.ToInt32(dgvCursos.CurrentRow.Cells["Cod"].Value),
                    Sigla = txtSigla.Text,
                    Nome = txtNome.Text,
                    Area = txtArea.Text
                };
                cursoDAL.Atualizar(c);
                MessageBox.Show("Curso atualizado com sucesso!");
                Listar();
            }
        }

        private void btnExcluir_Click(object sender, EventArgs e)
        {
            if (dgvCursos.CurrentRow != null)
            {
                int cod = Convert.ToInt32(dgvCursos.CurrentRow.Cells["Cod"].Value);
                cursoDAL.Excluir(cod);
                MessageBox.Show("Curso excluído com sucesso!");
                Listar();
            }
        }

        private void btnListar_Click(object sender, EventArgs e)
        {
            Listar();
        }

        private void Listar()
        {
            dgvCursos.DataSource = cursoDAL.Listar();
        }
    }
}
