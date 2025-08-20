using Ana_MonsterHunterWorld.Properties;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics.Eventing.Reader;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Ana_MonsterHunterWorld
{
    public partial class Form2 : Form
    {
        public Form2()
        {
            InitializeComponent();
            this.DoubleBuffered = true;
        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void Form2_Load(object sender, EventArgs e)
        {

        }

        private void radioButton4_CheckedChanged(object sender, EventArgs e)
        {
        
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            listBox1.Items.Clear();
            if (comboBox1.Text == "Serpes Aladas")
            {
                listBox1.Items.Add("Paolumu");
                listBox1.Items.Add("Rathian");
                listBox1.Items.Add("Rathalos");
                listBox1.Items.Add("Bazelgeuse");
                listBox1.Items.Add("Diablos");
                listBox1.Items.Add("Legiana");
            }
            else if (comboBox1.Text == "Serpássaros")
            {
                listBox1.Items.Add("Pukei Pukei");
                listBox1.Items.Add("Kulu Ya Ku");
                listBox1.Items.Add("Tzi Tzi Ya Ku");
            }
            else if (comboBox1.Text == "Serpes de Presas")
            {
                listBox1.Items.Add("Grande Jagras");
                listBox1.Items.Add("Tobi Kadachi");
                listBox1.Items.Add("Grande Girros");
                listBox1.Items.Add("Odogaron");
            }
            else if (comboBox1.Text == "Serpes Brutas")
            {
                listBox1.Items.Add("Barroth");
                listBox1.Items.Add("Anjanath");
                listBox1.Items.Add("Radobaan");
                listBox1.Items.Add("Uragaan");
            }
            else if (comboBox1.Text == "Hidrosserpes")
            {
                listBox1.Items.Add("Jyuratodus");
                listBox1.Items.Add("Lavasioth");
            }
            else if (comboBox1.Text == "Dragões Anciões")
            {
                listBox1.Items.Add("Zorah Magdaros");
                listBox1.Items.Add("Nergigante");
                listBox1.Items.Add("Kirin");
                listBox1.Items.Add("Kushala Daora");
                listBox1.Items.Add("Teostra");
                listBox1.Items.Add("Lunastra");
                listBox1.Items.Add("Vaal Hazak");
                listBox1.Items.Add("Kulve Taroth");
                listBox1.Items.Add("Xeno'Jiiva");
                listBox1.Items.Add("Behemoth");
            }
        }

        private void listBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (listBox1.Text == "Paolumu")
            {
                pictureBox1.Image = Resources.paolumu_icone_removebg_preview;
                label1.Text = "Paolumu";
                checkBox1.Visible = true;
                checkBox2.Visible = true;
            }
            else if (listBox1.Text == "Rathalos")
            {
                pictureBox1.Image = Resources.rathalos_icone_removebg_preview;
                label1.Text = "Rathalos";
            }
            else if (listBox1.Text == "Rathian")
            {
                pictureBox1.Image = Resources.rathian_icone_removebg_preview;
                label1.Text = "Rathian";
            }
            else if (listBox1.Text == "Bazelgeuse")
            {
                pictureBox1.Image = Resources.bazelgeuse_icon;
                label1.Text = "Bazelgeuse";
            }
            else if (listBox1.Text == "Legiana")
            {
                pictureBox1.Image = Resources.legiana_icon_removebg_preview;
                label1.Text = "Legiana";
            }
            else if (listBox1.Text == "Diablos")
            {
                pictureBox1.Image = Resources.diablos_icon_removebg_preview;
                label1.Text = "Diablos";
            }
            else if (listBox1.Text == "Pukei Pukei")
            {
                pictureBox1.Image = Resources.pukei_pukei_icon_removebg_preview;
                label1.Text = "Pukei Pukei";
            }
            else if (listBox1.Text == "Kulu Ya Ku")
            {
                pictureBox1.Image = Resources.kuluyaku_icon_removebg_preview__1_;
                label1.Text = "Kulu Ya Ku";
            }
            else if (listBox1.Text == "Tzi Tzi Ya Ku")
            {
                pictureBox1.Image = Resources.tzi_tzi_ya_ku_icon_removebg_preview;
                label1.Text = "Tzi Tzi Ya Ku";
            }
            else if (listBox1.Text == "Grande Jagras")
            {
                pictureBox1.Image = Resources.grandejagras_icon_removebg_preview;
                label1.Text = "Grande Jagras";
            }
            else if (listBox1.Text == "Tobi Kadachi")
            {
                pictureBox1.Image = Resources.tobikadachi_icon_removebg_preview;
                label1.Text = "Tobi Kadachi";
            }
            else if (listBox1.Text == "Grande Girros")
            {
                pictureBox1.Image = Resources.grandegirros_icon_removebg_preview;
                label1.Text = "Grande Girros";
            }
            else if (listBox1.Text == "Odogaron")
            {
                pictureBox1.Image = Resources.odogaron_icon_removebg_preview;
                label1.Text = "Odogaron";
            }
            else if (listBox1.Text == "Barroth")
            {
                pictureBox1.Image = Resources.barroth_icon_removebg_preview;
                label1.Text = "Barroth";
            }
            else if (listBox1.Text == "Anjanath")
            {
                pictureBox1.Image = Resources.anjanath_icon_removebg_preview__1_;
                label1.Text = "Anjanath";
            }
            else if (listBox1.Text == "Radobaan")
            {
                pictureBox1.Image = Resources.radobaan_icon_removebg_preview;
                label1.Text = "Radobaan";
            }
            else if (listBox1.Text == "Uragaan")
            {
                pictureBox1.Image = Resources.uragaan_icon_removebg_preview;
                label1.Text = "Uragaan";
            }
            else if (listBox1.Text == "Zorah Magdaros")
            {
                pictureBox1.Image = Resources.zorahmagdaros_icon_removebg_preview;
                label1.Text = "Zorah Magdaros";
            }
            else if (listBox1.Text == "Jyuratodus")
            {
                pictureBox1.Image = Resources.jyuratodus_icon_removebg_preview;
                label1.Text = "Jyuratodus";
            } else if (listBox1.Text == "Lavasioth") 
            {
                pictureBox1.Image = Resources.lavasioth_icon_removebg_preview;
                label1.Text = "Lavasioth";
            }
            else if (listBox1.Text == "Nergigante")
            {
                pictureBox1.Image = Resources.nergigante_icon_removebg_preview;
                label1.Text = "Nergigante";
            }
            else if (listBox1.Text == "Kirin")
            {
                pictureBox1.Image = Resources.kirin_icon_removebg_preview;
                label1.Text = "Kirin";
            }
            else if (listBox1.Text == "Kushala Daora")
            {
                pictureBox1.Image = Resources.kushaladaora_icon_removebg_preview;
                label1.Text = "Kushala Daora";
            }
            else if (listBox1.Text == "Teostra")
            {
                pictureBox1.Image = Resources.teostra_icon_removebg_preview;
                label1.Text = "Teostra";
            }
            else if (listBox1.Text == "Lunastra")
            {
                pictureBox1.Image = Resources.lunastra_icon_removebg_preview;
                label1.Text = "Lunastra";
            }
            else if (listBox1.Text == "Vaal Hazak")
            {
                pictureBox1.Image = Resources.vaalhazak_icon_removebg_preview;
                label1.Text = "Vaal Hazak";
            }
            else if (listBox1.Text == "Kulve Taroth")
            {
                pictureBox1.Image = Resources.kulvetaroth_icon_removebg_preview;
                label1.Text = "Kulve Taroth";
            }
            else if (listBox1.Text == "Xeno'Jiiva")
            {
                pictureBox1.Image = Resources.xenojiiva_icon_removebg_preview;
                label1.Text = "Xeno'Jiiva";
            }
            else if (listBox1.Text == "Behemoth")
            {
                pictureBox1.Image = Resources.behemoth_icon_removebg_preview;
                label1.Text = "Behemoth";
            }
        }

        private void radioButton1_CheckedChanged(object sender, EventArgs e)
        {
            if (listBox1.Text == "Paolumu") 
            {
                label5.Text = "Paolumu se alimenta de ovos de coral e, portanto, não precisa caçar. É capaz de se defender contra outros predadores dos Planaltos Coralinos, como Tzi Tzi Ya Ku e" +
                    " Shamos, no entanto,não é páreo para monstros mais difíceis, como Legiana, Odogaron, Bazelgeuse etc. Como resultado, eles tentam evitar esses inimigos nidificando e se alimentando" +
                    " entre os bosques de coral e os penhascos rochosos mais baixos dos planaltos.";
            } else if (listBox1.Text == "Rathalos")
            {
                label5.Text = "Rathalos é um dos monstros mais icônicos de Monster Hunter, conhecido como o 'Rei dos Céus'. Ele é um predador aéreo feroz e territorial, capaz de voar e lançar fogo.";
            }
            else if (listBox1.Text == "Rathian")
            {
                label5.Text = "Rathian é a contraparte feminina de Rathalos, conhecida como a 'Rainha dos Céus'. Ela é igualmente territorial e perigosa, com ataques venenosos.";
            }

        }

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {
            if (listBox1.Text == "Paolumu")
            {
                pictureBox2.Image = Resources.paolumu_biology;
            }
        }

        private void checkBox2_CheckedChanged(object sender, EventArgs e)
        {
            if (listBox1.Text == "Paolumu")
            {
                label4.Text = "Paolumu está bem abaixo na cadeia alimentar.";
                label6.Text = "Paolumu e Odogaron disputando território";
            }
        }
    }
}
