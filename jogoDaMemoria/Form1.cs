namespace jogoDaMemoria
{
    public partial class frmJogoDaMemoria : Form
    {
        public frmJogoDaMemoria()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnFacil_Click(object sender, EventArgs e)
        {
            frmFacil frmEasy = new frmFacil();
            frmEasy.ShowDialog();
        }

        private void btnMedio_Click(object sender, EventArgs e)
        {
            frmMedio frmMeio = new frmMedio();
            frmMeio.ShowDialog();
        }

        private void btnDificil_Click(object sender, EventArgs e)
        {
            frmDificil frmHard = new frmDificil();
            frmHard.ShowDialog();
        }
    }
}
