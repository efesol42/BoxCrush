using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CandyCrush
{
    public partial class Form1 : Form
    {
        private butonlar[,] btnGrid;
        private Color renk1;
        private int cols;
        private int rows;
        butonlar sonTiklananButon = new butonlar();
        int sayacX = 0;
        int sayacY = 0;
        int kalanHak = 20;
        int puan = 0;
        Random rnd=new Random();
        int saniye = 0;
       bool isPaused=false;
        
       

        public Form1(string username)
        {
            InitializeComponent();
            ekraniDoldur();
            ekranKontrol();
            nickname.Text = username;
            timer1.Start();
            progressBar1.Value = 60;

            this.KeyPreview = true;

           
          //  button3.BackgroundImageLayout = ImageLayout.Stretch;

        }
        

        

        public void ekraniDoldur()
        {
           

        ///////////////Ekranda bulunacak buton sayısını hesaplama////////////
            rows = panel1.Width / butonlar.btnSize;
            cols=panel1.Height / butonlar.btnSize;
            btnGrid= new butonlar[rows, cols];

            //////////butonlar iki boyutlu dizisini yeni butonlar oluşturakrak doldur////////////
            for(int r=0;r < rows; r++)
            {
                for(int c=0;c < cols; c++)
                {
                    btnGrid[r, c] = new butonlar();
                    btnGrid[r, c].row = r;
                    btnGrid[r, c].col = c;
                    btnGrid[r, c].Click += butona_Tiklandi;
                    panel1.Controls.Add(btnGrid[r, c]);
                    btnGrid[r, c].Location = new Point(r * butonlar.btnSize, c * butonlar.btnSize);
                }
            }

        }

        private async void butona_Tiklandi(object sender, EventArgs e)
        {
            butonlar temp = (butonlar)sender;
            // butonlar ilkTiklananButon=temp;
            sayacX = 0;
            sayacY = 0;

            if (isPaused == false)
            {

                if (kalanHak != 0)
                {
                    if ((Math.Abs(temp.row - sonTiklananButon.row) == 1 && temp.col == sonTiklananButon.col) || ((Math.Abs(temp.col - sonTiklananButon.col) == 1 && temp.row == sonTiklananButon.row)))
                    {

                        sonTiklananButon.BackColor = temp.BackColor;

                        temp.BackColor = renk1;

                        kalanHak--;

                        hamle.Text = kalanHak.ToString();

                        button1.BackColor = sonTiklananButon.BackColor;
                        button2.BackColor = temp.BackColor;

                        await Task.Delay(1000);
                        //////////////////////////////////////// ///SİYAH RENK JOKERI (GÖKKUŞAĞI)
                        if (temp.BackColor == Color.Black || sonTiklananButon.BackColor == Color.Black)
                        {
                            MessageBox.Show("GÖKKUŞAĞI JOKERI KULLANILDI!!!!!!!!");
                            Color şanslıRenk = yeniRenkBelirleyici();
                            for (int r = 0; r < rows; r++)
                            {
                                for (int c = 0; c < cols; c++)
                                {
                                    if (btnGrid[r, c].BackColor == şanslıRenk)
                                    {
                                        puan += 100;
                                        btnGrid[r, c].BackColor = Color.White;
                                    }
                                }
                            }
                            temp.BackColor = yeniRenkBelirleyici();
                            sonTiklananButon.BackColor = yeniRenkBelirleyici();
                        }
                        //////////////////////////////////////////////////////////////////////////////////////////////////////
                        ///

                        ///////////////////////////////////////////////////CYAN RENK JOKERİ(KOPTER)
                        if (temp.BackColor == Color.LightCyan || sonTiklananButon.BackColor == Color.LightCyan)
                        {
                            MessageBox.Show("KOPTER JOKERI KULLANILDI!!!!!!!!");
                            int x = rnd.Next() % rows;
                            int y = rnd.Next() % cols;
                            btnGrid[x, y].BackColor = Color.White;
                            temp.BackColor = yeniRenkBelirleyici();
                            sonTiklananButon.BackColor = yeniRenkBelirleyici();
                            puan += 100;
                        }
                        //////////////////////////////////////////////////////////////////////////////////////////
                        ///

                        if (temp.BackColor == Color.HotPink || sonTiklananButon.BackColor == Color.HotPink)
                        {
                            MessageBox.Show("ROKET JOKERI KULLANILDI!!!!!!!!");
                            for (int r = 0; r < rows; r++)
                            {
                                btnGrid[r, temp.col].BackColor = Color.White;
                            }
                            for (int c = 0; c < cols; c++)
                            {
                                btnGrid[temp.row, c].BackColor = Color.White;
                            }
                            puan += 5000;

                        }

                        patlaKontrolX(temp);
                        button2.BackColor = secilenRenk;
                        patlaKontrolY(temp);
                        sonTiklananButon.BackColor = yeniRenkBelirleyici();
                        ekranKontrol();
                        skor.Text = puan.ToString();



                        // MessageBox.Show("SayacX=" + sayacX.ToString() + "\nSayacY="+sayacY.ToString());
                    }


                }

                else
                {
                    MessageBox.Show("Oyun bitti!");
                }


                sonTiklananButon = (butonlar)sender;
                renk1 = sonTiklananButon.BackColor;


            }
        }
        Color secilenRenk;

        private void patlaKontrolX(butonlar temp)
        {
            int sag = temp.row;
            int sol = temp.row;
           secilenRenk = temp.BackColor;

            while (sag < rows && btnGrid[sag, temp.col].BackColor == secilenRenk)
            {
                
                sayacX++;
                sag++;
            }
            while (sol >=0 && btnGrid[sol, temp.col].BackColor == secilenRenk)
            {
                
                sayacX++;
                sol--;
            }

            sayacX--;


            //X EKSENINDE PATLAMA
           if (sayacX >= 3)
            {
                for(int i=temp.row;i<sag; ++i)
                {
                    btnGrid[i, temp.col].BackColor = yeniRenkBelirleyici();
                        puan += (sayacX * 5);
                    
                }
                   
                for(int i=temp.row;i>sol; --i)
                {
                    btnGrid[i, temp.col].BackColor = yeniRenkBelirleyici();
                    puan += (sayacX * 5);
                }
            }

        }

        Color yeniRenkBelirleyici()
        {
            Color yeniRenk=butonlar.renkDizisi[rnd.Next() % (butonlar.renkDizisi.Length)];
            Color joker = butonlar.jokerler[rnd.Next() % (butonlar.jokerler.Length)];
            int zar = rnd.Next() % 10;

            if(zar == 1)
                return joker;
            
            else
                return yeniRenk;
            
        }

        private void patlaKontrolY(butonlar temp)
        {
            int ust = temp.col;
            int alt = temp.col;

            if (sayacX >= 3)
            {
                alt++;
                ust--;
                sayacY+=2;
            }

            while(ust>=0 && secilenRenk == btnGrid[temp.row, ust].BackColor)
            {
                sayacY++;
                ust--;
            }

            while(alt<cols && secilenRenk==btnGrid[temp.row, alt].BackColor)
            {
                sayacY++;
                alt++;
            }



           sayacY--;

            //Y EKSENINDE PATLAMA
            if(sayacY >= 3)
            {
                for(int i = temp.col; i > ust; --i)
                {

                    btnGrid[temp.row, i].BackColor = yeniRenkBelirleyici();
                    puan += (sayacY * 5);
                }
                for (int i = temp.col; i < alt; ++i)
                {
                    btnGrid[temp.row, i].BackColor = yeniRenkBelirleyici();
                    puan += (sayacY * 5);
                }
            }

        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            ekranKontrol();
            saniye++;
           // dakika += saniye / 60;
            sure.Text = (60-saniye).ToString();

            progressBar1.Value--;

            if (saniye-60==0)
            {
                timer1.Stop();
            }
            
        }

        async void ekranKontrol()
        {
            await Task.Delay(1000);

            for (int r = 0; r < rows; ++r)
            {
                for(int c = 0; c < cols; ++c)
                {
                    sayacX = 0;
                    sayacY = 0;

                       ////////////////////KAHVERENGI JOKER KONTROL(BOMBA)
                    if (btnGrid[r, c].BackColor == Color.Brown)
                    {
                        MessageBox.Show("DIKKAT!! BOMBA JOKERI PATLAMAK UZERE!!!!!!!!");
                        if (r == 0 || r == rows - 1 || c == 0 || r == cols - 2)
                        {
                            btnGrid[r, c].BackColor = yeniRenkBelirleyici();
                        }

                        else
                        {
                            btnGrid[r - 1, c].BackColor = yeniRenkBelirleyici();
                            btnGrid[r + 1, c].BackColor = yeniRenkBelirleyici();
                            btnGrid[r, c - 1].BackColor = yeniRenkBelirleyici();
                            btnGrid[r, c + 1].BackColor = yeniRenkBelirleyici();
                            btnGrid[r - 1, c - 1].BackColor = yeniRenkBelirleyici();
                            btnGrid[r + 1, c - 1].BackColor = yeniRenkBelirleyici();
                            btnGrid[r + 1, c + 1].BackColor = yeniRenkBelirleyici();
                            btnGrid[r - 1, c + 1].BackColor = yeniRenkBelirleyici();
                            btnGrid[r, c].BackColor = yeniRenkBelirleyici();
                            puan += 1200;
                        }



                    }
                    //////////////////////////////////////////////////////////////////////////////////
                    ///
                    if (btnGrid[r, c].BackColor == Color.White)
                    {
                        btnGrid[r, c].BackColor = yeniRenkBelirleyici();

                    }

                    patlaKontrolX(btnGrid[r, c]);
                    patlaKontrolY(btnGrid[r, c]);

                }
            }

            skor.Text = puan.ToString();
        }

        private void pauseButton_Click(object sender, EventArgs e)
        {
            isPaused = !isPaused;

            if (isPaused)
            {
                timer1.Stop();
                MessageBox.Show("Oyun Durduruldu.");
            }
            else {
                MessageBox.Show("Oyun Devam ediyor.");
            timer1.Start();
        }
            

        }
    }
}
