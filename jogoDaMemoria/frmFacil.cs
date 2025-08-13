using System;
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
    public partial class frmFacil : Form
    {
        int movimentos, cliques, cartasEncontradas, tagIndex;
        Image[] img = new Image[5];
        List<String> lista = new List<String>();
        int[] tags = new int[2];

        public frmFacil()
        {
            InitializeComponent();
            inicio();
        }

        private void inicio()
        {
            //está percorrendo todas as pictersBox
            foreach (PictureBox item in Controls.OfType<PictureBox>())
            {
                // Deixa as cartas inicializadas para trás, e armazena a tag de cada imagem para
                //conseguir identificar quais eram.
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
                // Deixa as cartas em posicões aleatorias 
                Random rdn = new Random();

                int[] xP = {7, 137, 267, 397, 527};
                int[] yP = {7, 214};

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

            if(cliques == 1)
            {
                tags[0] = int.Parse(String.Format("{0}", pic.Tag));
            }
            else if(cliques == 2)
            {
                movimentos++;
                lblMovimentos.Text ="Movimentos: " + movimentos.ToString();
                tags[1] = int.Parse(String.Format("{0}", pic.Tag));
                parEncontrado = checagemPares();
                desvirar(parEncontrado);
                
            }

            if(cartasEncontradas == 10)
            {
               var resultado = MessageBox.Show("Parabéns! Você achou todos os pares com apenas " + movimentos.ToString() + " movimentos. Deseja jogar novamente?",
                                "Informação", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (resultado == DialogResult.Yes)
                {
                    frmFacil frmFacil = new frmFacil();
                    frmFacil.Show();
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
            if(check == false)
            {
                Task.Delay(500).Wait();
            }

            foreach (PictureBox item in Controls.OfType<PictureBox>().Where(p => p.Enabled).ToArray())
            {
                if (int.Parse(String.Format("{0}", item.Tag)) == tags[0] &&
                    int.Parse(String.Format("{0}", item.Tag)) == tags[1])
                {
                    if(check == true)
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
