using System;
using System.Windows.Forms;
using SistemaCursos.DAL;
using SistemaCursos.Model;

namespace SistemaCursos
{
    public partial class FrmMatricula : Form
    {
        private MatriculaDAL matriculaDAL = new MatriculaDAL();
        private AlunoDAL alunoDAL = new AlunoDAL();
        private CursoDAL cursoDAL = new CursoDAL();

        public FrmMatricula()
        {
            InitializeComponent();
        }

        private void FrmMatricula_Load(object sender, EventArgs e)
        {
            cmbAluno.DataSource = alunoDAL.Listar();
            cmbAluno.DisplayMember = "Nome";
            cmbAluno.ValueMember = "Ra";

            cmbCurso.DataSource = cursoDAL.Listar();
            cmbCurso.DisplayMember = "Nome";
            cmbCurso.ValueMember = "Cod";

            Listar();
        }

        private void btnSalvar_Click(object sender, EventArgs e)
        {
            var m = new Matricula
            {
                Ra = Convert.ToInt32(cmbAluno.SelectedValue),
                Cod = Convert.ToInt32(cmbCurso.SelectedValue),
                DataMatricula = dtpData.Value,
                Status = cmbStatus.Text
            };

            matriculaDAL.Inserir(m);
            MessageBox.Show("Matrícula cadastrada com sucesso!");
            Listar();
        }

        private void btnExcluir_Click(object sender, EventArgs e)
        {
            if (dgvMatriculas.CurrentRow != null)
            {
                int id = Convert.ToInt32(dgvMatriculas.CurrentRow.Cells["Id"].Value);
                matriculaDAL.Excluir(id);
                MessageBox.Show("Matrícula removida!");
                Listar();
            }
        }

        private void Listar()
        {
            dgvMatriculas.DataSource = matriculaDAL.Listar();
        }
    }
}
