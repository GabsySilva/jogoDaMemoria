using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace jogoDaMemoria
{
    public partial class frmMedio : Form
    {
        int movimentos, cliques, cartasEncontradas, tagIndex;
        Image[] img = new Image[9];
        List<String> lista = new List<String>();
        int[] tags = new int[2];

        public frmMedio()
        {
            InitializeComponent();
            inicio();
        }

        private void inicio()
        {
            // Deixa as cartas inicializadas para trás, e armazena a tag de cada imagem para
            //conseguir identificar quais eram.
            foreach (PictureBox item in Controls.OfType<PictureBox>())
            {
                int tagIndex = int.Parse(String.Format("{0}", item.Tag));
                img[tagIndex] = item.Image;
                item.Image = Properties.Resources.verso;
                Enabled = true;
            }
            Posicoes();
        }

        private void Posicoes()
        {
            foreach (PictureBox item in Controls.OfType<PictureBox>())
            {
                Random rdn = new Random();

                int[] xP = {12, 149, 286, 423, 560, 697};
                int[] yP = {12, 191, 370};

                Repete:
                var x = xP[rdn.Next(0, xP.Length)];
                var y = yP[rdn.Next(0, yP.Length)];

                string verificacao = x.ToString() + y.ToString();

                if (lista.Contains(verificacao))
                {
                    goto Repete;
                }
                else
                {
                    item.Location = new Point(x, y);
                    lista.Add(verificacao);
                }
            }
        }

        private void imagensClick_Click(object sender, EventArgs e)
        {
            bool parEncontrado = false;

            PictureBox pic = (PictureBox)sender;

            cliques++;

            tagIndex = int.Parse(String.Format("{0}", pic.Tag));
            pic.Image = img[tagIndex];
            pic.Refresh();

            if (cliques == 1)
            {
                tags[0] = int.Parse(String.Format("{0}", pic.Tag));
            }
            else if (cliques == 2)
            {
                movimentos++;
                lblMovimentos.Text = "Movimentos: " + movimentos.ToString();
                tags[1] = int.Parse(String.Format("{0}", pic.Tag));
                parEncontrado = checagemPares();
                desvirar(parEncontrado);
            }

            if (cartasEncontradas == 18)
            {
                var resultado = MessageBox.Show("Parabéns você achou todos os pares com apenas " + movimentos.ToString() + " movimentos deseja jogar novamente?",
                                "Informação", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (resultado == DialogResult.Yes)
                {
                    frmMedio frmMedio = new frmMedio();
                    frmMedio.Show();
                    this.Dispose(false);
                }
                else
                {
                    this.Close();
                }
            }
        }
        private bool checagemPares()
        {
            cliques = 0;
            if (tags[0] == tags[1])
            {
                return true;
            }
            else
            {
                return false;
            }

        }
        private void desvirar(bool check)
        {
            if (check == false)
            {
                Task.Delay(500).Wait();
            }

            foreach (PictureBox item in Controls.OfType<PictureBox>().Where(p => p.Enabled).ToArray())
            {
                if (int.Parse(String.Format("{0}", item.Tag)) == tags[0] &&
                    int.Parse(String.Format("{0}", item.Tag)) == tags[1])
                {
                    if (check == true)
                    {
                        item.Enabled = false;
                        cartasEncontradas++;
                    }
                }
                else
                {
                    item.Image = Properties.Resources.verso;
                }
                item.Refresh();
            }
        }

        private void btnSair_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
