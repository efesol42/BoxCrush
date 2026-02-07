using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Drawing;

namespace CandyCrush
{
    partial class butonlar : Button
    {

        public static Color[] renkDizisi = { Color.Red,Color.Blue,Color.Yellow,Color.Green };
        public static Color[] jokerler = { Color.Black, Color.Brown, Color.HotPink, Color.LightCyan };

        public static int btnSize = 50;
        static Random rnd= new Random();

        public int row {  get; set; }
        public int col { get; set; }

       public butonlar()
           
        {
            row = 0;
            col = 0;
            Width = Height = btnSize;
            int ilkRenk = rnd.Next()%renkDizisi.Length;
            this.BackColor=renkDizisi[ilkRenk];
        }


    }
}
