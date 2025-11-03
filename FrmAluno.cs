using System;
using System.Windows.Forms;
using SistemaCursos.DAL;
using SistemaCursos.Model;

namespace SistemaCursos
{
    public partial class FrmAluno : Form
    {
        private AlunoDAL alunoDAL = new AlunoDAL();

        public FrmAluno()
        {
            InitializeComponent();
        }

        private void FrmAluno_Load(object sender, EventArgs e)
        {
            Listar();
            dgvAlunos.CellClick += new DataGridViewCellEventHandler(dgvAlunos_CellClick);
        }

        private void btnSalvar_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrEmpty(txtRa.Text) || string.IsNullOrEmpty(txtNome.Text))
                {
                    MessageBox.Show("RA e Nome são obrigatórios!");
                    return;
                }

                var aluno = new Aluno
                {
                    Ra = int.Parse(txtRa.Text),
                    Nome = txtNome.Text,
                    Endereco = txtEndereco.Text,
                    Cidade = txtCidade.Text,
                    Uf = txtUf.Text.ToUpper(),
                    Telefone = txtTelefone.Text,
                    Celular = txtCelular.Text,
                    DataNascimento = dtpNascimento.Value
                };

                alunoDAL.Inserir(aluno);
                MessageBox.Show("Aluno cadastrado com sucesso!");
                LimparCampos();
                Listar();
            }
            catch (FormatException)
            {
                MessageBox.Show("RA deve ser um número válido!");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erro ao cadastrar: {ex.Message}");
            }
        }

        private void btnListar_Click(object sender, EventArgs e)
        {
            Listar();
        }

        private void btnExcluir_Click(object sender, EventArgs e)
        {
            if (dgvAlunos.CurrentRow != null && dgvAlunos.CurrentRow.Cells["Ra"].Value != null)
            {
                var resultado = MessageBox.Show(
                    "Tem certeza que deseja excluir este aluno?",
                    "Confirmação",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                if (resultado == DialogResult.Yes)
                {
                    int ra = Convert.ToInt32(dgvAlunos.CurrentRow.Cells["Ra"].Value);
                    alunoDAL.Excluir(ra);
                    MessageBox.Show("Aluno excluído com sucesso!");
                    Listar();
                }
            }
            else
            {
                MessageBox.Show("Selecione um aluno para excluir!");
            }
        }

        private void Listar()
        {
            try
            {
                dgvAlunos.DataSource = alunoDAL.Listar();
                if (dgvAlunos.Columns.Count > 0)
                {
                    dgvAlunos.AutoResizeColumns(DataGridViewAutoSizeColumnsMode.AllCells);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erro ao carregar alunos: {ex.Message}");
            }
        }

        private void LimparCampos()
        {
            txtRa.Clear();
            txtNome.Clear();
            txtEndereco.Clear();
            txtCidade.Clear();
            txtUf.Clear();
            txtTelefone.Clear();
            txtCelular.Clear();
            dtpNascimento.Value = DateTime.Now;
            txtRa.Focus();
        }

        // **VERSÃO CORRIGIDA - sem erros de sintaxe**
        private void dgvAlunos_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvAlunos.Rows[e.RowIndex];

                // Verifica se a linha tem dados
                if (row.Cells["Ra"].Value != null)
                {
                    txtRa.Text = row.Cells["Ra"].Value.ToString();
                    txtNome.Text = row.Cells["Nome"].Value?.ToString() ?? "";
                    txtEndereco.Text = row.Cells["Endereco"].Value?.ToString() ?? "";
                    txtCidade.Text = row.Cells["Cidade"].Value?.ToString() ?? "";
                    txtUf.Text = row.Cells["Uf"].Value?.ToString() ?? "";
                    txtTelefone.Text = row.Cells["Telefone"].Value?.ToString() ?? "";
                    txtCelular.Text = row.Cells["Celular"].Value?.ToString() ?? "";

                    // CORREÇÃO: Maneira mais simples de converter a data
                    if (row.Cells["DataNascimento"].Value != null)
                    {
                        dtpNascimento.Value = Convert.ToDateTime(row.Cells["DataNascimento"].Value);
                    }
                }
            }
        }
    }
}