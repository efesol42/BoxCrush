using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CandyCrush
{
    public partial class Form3 : Form
    {
        public Form3()
        {
            InitializeComponent();
            brown.BackColor = Color.Brown;
            pink.BackColor = Color.Pink;
            lightCyan.BackColor = Color.LightCyan;
            black.BackColor = Color.Black;
        }
       
        private void brown_Click(object sender, EventArgs e)
            
        { 
            aciklama.Text = "Gökkuşağı jokerini temsil eden kahverengi elementler\n" +
                "oyun ekranından rastgele bir renge ait tüm bileşenleri patlatır.\n Beklenmedik kombolar yapmak ve puanını katlamak için birebir.";
        }

       

        private void pink_Click(object sender, EventArgs e)
        {
            aciklama.Text = "Roket jokerini temsil eden pembe elementler\n" +
                 "jokerin kullanıldığı noktayla aynı hizada olan satır ve\n sütunlardaki tüm elemanları patlatarak oldukça yüksek puan kazanmanı sağlar. ";

        }

        private void lightCyan_Click(object sender, EventArgs e)
        {
            aciklama.Text = "Kopter jokerini temsil eden açık mavi elementler\n" +
                "oyun ekranından rastgele seçilecen herhangi bir bileşeni patlatır.\nBulunduğun konumdan bağımsız bölgelerde hamleler yapmak için birebir";

        }

        private void black_Click(object sender, EventArgs e)
        {
            aciklama.Text = "Bomba jokerini temsil eden siyah elementler\n" +
                "Oyun ekranında belirdiği andan hemen sonra aniden patlayarak\n çevresini saran tüm bileşenleri patlatır.\n" +
                " Üst üste çılgın kombolar yapmana olanak sağlar.";
        }

        private void button1_Click(object sender, EventArgs e)
        {
            
        }
    }
}
