using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MayınTarlasıYeni
{
    public partial class Form1 : Form
    {
        private const int hucreBoyutu = 40;
        private int satir;
        private int sutun;
        private int mayinSayisi;
        private HucreButton[,] hucreler;
        private Tahta tahta;
        private Button yenidenOynaBtn;



        public Form1()
        {
            InitializeComponent();
            this.Text = "Mayın Tarlası";
            this.ClientSize = new Size(800, 800);
            this.StartPosition = FormStartPosition.CenterScreen;

            // Zorluk seviyesi seçtir
            string zorluk = ZorlukSec();

            // Zorluk seviyesine göre oyun alanı ayarla
            switch (zorluk)
            {
                case "Kolay":
                    satir = 8;
                    sutun = 8;
                    mayinSayisi = 10;
                    break;
                case "Orta":
                    satir = 12;
                    sutun = 12;
                    mayinSayisi = 20;
                    break;
                case "Zor":
                    satir = 16;
                    sutun = 16;
                    mayinSayisi = 40;
                    break;
                default:
                    satir = 8;
                    sutun = 8;
                    mayinSayisi = 10;
                    break;

            }
            this.ClientSize = new Size(sutun * hucreBoyutu, satir * hucreBoyutu+50);
            tahta = new Tahta(satir, sutun, mayinSayisi);
            hucreler = new HucreButton[satir, sutun];
            OyunAlaniOlustur();
            //Yeniden Oyna Butonu
        yenidenOynaBtn = new Button();
            yenidenOynaBtn.Text = "Yeniden Oyna";
            yenidenOynaBtn.Size = new Size(120, 30);
            yenidenOynaBtn.Location = new Point((this.ClientSize.Width - yenidenOynaBtn.Width) / 2, satir * hucreBoyutu + 5);
            yenidenOynaBtn.Click += YenidenOynaBtn_Click;
            this.Controls.Add(yenidenOynaBtn);

        }
        private string ZorlukSec()
        {
            string secim = "Kolay";
            using (Form secimFormu = new Form())
            {
                secimFormu.StartPosition = FormStartPosition.CenterScreen;
                secimFormu.Text = "Zorluk Seç";
                secimFormu.Size = new Size(200, 200);

                ComboBox comboBox = new ComboBox();
                comboBox.Items.AddRange(new string[] { "Kolay", "Orta", "Zor" });
                comboBox.SelectedIndex = 0;
                comboBox.Dock = DockStyle.Top;

                Button baslatBtn = new Button();
                baslatBtn.Text = "Başlat";
                baslatBtn.Dock = DockStyle.Bottom;
                baslatBtn.DialogResult = DialogResult.OK;

                secimFormu.Controls.Add(comboBox);
                secimFormu.Controls.Add(baslatBtn);

                secimFormu.AcceptButton = baslatBtn;

                if (secimFormu.ShowDialog() == DialogResult.OK)
                {
                    secim = comboBox.SelectedItem.ToString();
                }
            }

            return secim;
        }
        
        private void OyunAlaniOlustur()
        {
            for (int i = 0; i < satir; i++)
            {
                for (int j = 0; j < sutun; j++)
                {
                    var btn = new HucreButton(i, j);
                    btn.Size = new Size(hucreBoyutu, hucreBoyutu);
                    btn.Location = new Point(j * hucreBoyutu, i * hucreBoyutu);
                    btn.Click += Btn_Click;
                    this.Controls.Add(btn);
                    hucreler[i, j] = btn;
                }
            }
        }
        private void OyunBaslat()
        {
            tahta = new Tahta(satir, sutun, mayinSayisi);
            for (int i = 0; i < satir; i++)
            {
                for (int j = 0; j < sutun; j++)
                {
                    var btn = hucreler[i, j];
                    btn.Enabled = true;
                    btn.Text = "";
                    btn.BackColor = SystemColors.Control;
                }
            }
        }

        private void YenidenOynaBtn_Click(object sender, EventArgs e)
        {
            OyunBaslat();
        }

        private void Btn_Click(object sender, EventArgs e)
        {
            var btn = sender as HucreButton;
            if (btn == null) return;

            if (!tahta.HamleYap(btn.X, btn.Y))
            {
                btn.Text = "💣";
                btn.BackColor = Color.Red;
                MessageBox.Show("Mayına bastınız! Oyun bitti.");
                TumMayinlariGoster();
                return;
            }

            // Açılmış hücreleri göster
            for (int i = 0; i < satir; i++)
            {
                for (int j = 0; j < sutun; j++)
                {
                    Hucre h = tahta.GetHucre(i, j);
                    HucreButton b = hucreler[i, j];

                    if (h.AcildiMi && b.Enabled)
                    {
                        b.Enabled = false;
                        b.BackColor = Color.LightGray;
                        if (h.KomsuMayinSayisi > 0)
                            b.Text = h.KomsuMayinSayisi.ToString();
                    }
                }
            }

            if (tahta.KazanildiMi())
            {
                MessageBox.Show("Tebrikler! Oyunu kazandınız.");
                TumMayinlariGoster();
            }
        }

        private void TumMayinlariGoster()
        {
            for (int i = 0; i < satir; i++)
                for (int j = 0; j < sutun; j++)
                    if (tahta.GetHucre(i, j).MayinVarMi)
                    {
                        hucreler[i, j].Text = "💣";
                        hucreler[i, j].BackColor = Color.Red;
                    }
        }
    }

    public class HucreButton : Button
    {
        public int X { get; set; }
        public int Y { get; set; }

        public HucreButton(int x, int y)
        {
            X = x;
            Y = y;
            Font = new Font("Consolas", 12);
        }
    }

    public class Hucre
    {
        public bool MayinVarMi { get; private set; }
        public bool AcildiMi { get; private set; }
        public int KomsuMayinSayisi { get; set; }

        public Hucre()
        {
            MayinVarMi = false;
            AcildiMi = false;
            KomsuMayinSayisi = 0;
        }

        public void Ac() => AcildiMi = true;
        public void MayinKoy() => MayinVarMi = true;
    }

    public class Tahta
    {
        private Hucre[,] hucreler;
        private int satir, sutun, mayinSayisi;

        public Tahta(int satir, int sutun, int mayinSayisi)
        {
            this.satir = satir;
            this.sutun = sutun;
            this.mayinSayisi = mayinSayisi;
            hucreler = new Hucre[satir, sutun];
            TahtaOlustur();
            MayinlariYerlestir();
            KomsuMayinlariHesapla();
        }

        private void TahtaOlustur()
        {
            for (int i = 0; i < satir; i++)
                for (int j = 0; j < sutun; j++)
                    hucreler[i, j] = new Hucre();
        }

        private void MayinlariYerlestir()
        {
            Random rand = new Random();
            int kalan = mayinSayisi;

            while (kalan > 0)
            {
                int x = rand.Next(satir);
                int y = rand.Next(sutun);

                if (!hucreler[x, y].MayinVarMi)
                {
                    hucreler[x, y].MayinKoy();
                    kalan--;
                }
            }
        }

        private void KomsuMayinlariHesapla()
        {
            for (int i = 0; i < satir; i++)
                for (int j = 0; j < sutun; j++)
                    if (!hucreler[i, j].MayinVarMi)
                    {
                        int sayac = 0;
                        for (int x = -1; x <= 1; x++)
                            for (int y = -1; y <= 1; y++)
                            {
                                int nx = i + x, ny = j + y;
                                if (nx >= 0 && nx < satir && ny >= 0 && ny < sutun && hucreler[nx, ny].MayinVarMi)
                                    sayac++;
                            }
                        hucreler[i, j].KomsuMayinSayisi = sayac;
                    }
        }

        public bool HamleYap(int x, int y)
        {
            if (hucreler[x, y].AcildiMi) return true;
            if (hucreler[x, y].MayinVarMi)
            {
                hucreler[x, y].Ac();
                return false;
            }

            AcBosHucreler(x, y);
            return true;
        }

        public Hucre GetHucre(int x, int y) => hucreler[x, y];

        public bool KazanildiMi()
        {
            for (int i = 0; i < satir; i++)
                for (int j = 0; j < sutun; j++)
                    if (!hucreler[i, j].MayinVarMi && !hucreler[i, j].AcildiMi)
                        return false;
            return true;
        }

        public void AcBosHucreler(int x, int y)
        {
            if (x < 0 || x >= satir || y < 0 || y >= sutun)
                return;

            Hucre h = hucreler[x, y];
            if (h.AcildiMi || h.MayinVarMi)
                return;

            h.Ac();

            if (h.KomsuMayinSayisi == 0)
            {
                for (int dx = -1; dx <= 1; dx++)
                    for (int dy = -1; dy <= 1; dy++)
                    {
                        int nx = x + dx;
                        int ny = y + dy;
                        if (nx == x && ny == y) continue;
                        AcBosHucreler(nx, ny);
                    }
            }
        }
    }

}
