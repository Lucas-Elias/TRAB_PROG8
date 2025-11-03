using System;
using System.Windows.Forms;

namespace SistemaCursos
{
    static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new FrmAluno()); // ← Deve ser FrmAluno()
        }
    }
}