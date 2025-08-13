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
    public partial class frmDificil : Form
    {
        int movimentos, cliques, cartasEncontradas;
        Dictionary<string, Image> imgs = new Dictionary<string, Image>();
        List<String> lista = new List<String>();
        int[] tags = new int[2];
        public frmDificil()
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
                if (!imgs.Any(i => i.Key == item.Name)) imgs.Add(item.Name, item.Image);
                item.Image = Properties.Resources.verso;
                Enabled = true;
            }
            posicoes();
        }

        private void posicoes()
        {
            foreach (PictureBox item in Controls.OfType<PictureBox>())
            {
                Random rdn = new Random();

                int[] xP = { 4, 128, 252, 376, 500, 624, 748, 872, 994, 1118 };
                int[] yP = { 3, 187, 371 };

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

            pic.Image = imgs.First(i => i.Key == pic.Name).Value;
            pic.Refresh();

            if (cliques == 1)
            {
                tags[0] = int.Parse(String.Format("{0}", pic.Tag));
            }
            else if(cliques == 2)
            {
                movimentos++;
                lblMovimentos.Text = "Movimentos: " + movimentos.ToString();
                tags[1] = int.Parse(String.Format("{0}", pic.Tag));
                parEncontrado = checagemPares();
                desvirar(parEncontrado);
            }

            if(cartasEncontradas == 30)
            {
                var resultado = MessageBox.Show("Parabéns! Você encontrou todos os pares com apenas " 
                    + movimentos.ToString() + " movimentos. Deseja jogar novamente?", "Informação",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if(resultado == DialogResult.Yes)
                {
                    frmDificil frmDificil = new frmDificil();
                    frmDificil.Show();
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
                if(int.Parse(String.Format("{0}", item.Tag)) == tags[0] || 
                   int.Parse(String.Format("{0}", item.Tag)) == tags[1])
                {
                    if (check == true)
                    {
                        item.Enabled = false;
                        cartasEncontradas++;
                    }
                    else
                    {
                        item.Image = Properties.Resources.verso;
                    }
                    item.Refresh();
                }
            }
        }

        private void btnSair_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
