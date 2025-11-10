using System;
using System.Windows.Forms;
using SistemaCursos.DAL;
using System.Data;

namespace SistemaCursos
{
    public partial class FrmRelatorio : Form
    {
        private RelatorioDAL relatorioDAL = new RelatorioDAL();

        public FrmRelatorio()
        {
            InitializeComponent();
        }

        private void FrmRelatorio_Load(object sender, EventArgs e)
        {
            CarregarRelatorio();
        }

        private void btnCarregar_Click(object sender, EventArgs e)
        {
            CarregarRelatorio();
        }

        private void CarregarRelatorio()
        {
            try
            {
                DataTable dt = relatorioDAL.ObterAlunosPorCurso();
                dgvRelatorio.DataSource = dt;

                if (dgvRelatorio.Columns.Count > 0)
                {
                    dgvRelatorio.AutoResizeColumns(DataGridViewAutoSizeColumnsMode.AllCells);
                }

                MessageBox.Show($"Relatório carregado: {dt.Rows.Count} registros.");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erro ao carregar relatório: {ex.Message}");
            }
        }
    }
}