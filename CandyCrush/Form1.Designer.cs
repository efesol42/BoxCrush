namespace CandyCrush
{
    partial class Form1
    {
        /// <summary>
        ///Gerekli tasarımcı değişkeni.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///Kullanılan tüm kaynakları temizleyin.
        /// </summary>
        ///<param name="disposing">yönetilen kaynaklar dispose edilmeliyse doğru; aksi halde yanlış.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer üretilen kod

        /// <summary>
        /// Tasarımcı desteği için gerekli metot - bu metodun 
        ///içeriğini kod düzenleyici ile değiştirmeyin.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            this.panel1 = new System.Windows.Forms.Panel();
            this.label1 = new System.Windows.Forms.Label();
            this.button1 = new System.Windows.Forms.Button();
            this.önemsiz = new System.Windows.Forms.Label();
            this.nickname = new System.Windows.Forms.Label();
            this.önemsiz1 = new System.Windows.Forms.Label();
            this.skor = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.hamle = new System.Windows.Forms.Label();
            this.button2 = new System.Windows.Forms.Button();
            this.timer1 = new System.Windows.Forms.Timer(this.components);
            this.label3 = new System.Windows.Forms.Label();
            this.sure = new System.Windows.Forms.Label();
            this.pauseButton = new System.Windows.Forms.Button();
            this.progressBar1 = new System.Windows.Forms.ProgressBar();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.Location = new System.Drawing.Point(22, 25);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(533, 370);
            this.panel1.TabIndex = 0;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(719, 82);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(0, 16);
            this.label1.TabIndex = 1;
            // 
            // button1
            // 
            this.button1.Location = new System.Drawing.Point(595, 415);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(75, 23);
            this.button1.TabIndex = 2;
            this.button1.UseVisualStyleBackColor = true;
            // 
            // önemsiz
            // 
            this.önemsiz.AutoSize = true;
            this.önemsiz.Font = new System.Drawing.Font("Microsoft YaHei", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.önemsiz.Location = new System.Drawing.Point(576, 42);
            this.önemsiz.Name = "önemsiz";
            this.önemsiz.Size = new System.Drawing.Size(94, 27);
            this.önemsiz.TabIndex = 3;
            this.önemsiz.Text = "Oyuncu:";
            // 
            // nickname
            // 
            this.nickname.AutoSize = true;
            this.nickname.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.nickname.Location = new System.Drawing.Point(676, 47);
            this.nickname.Name = "nickname";
            this.nickname.Size = new System.Drawing.Size(32, 20);
            this.nickname.TabIndex = 4;
            this.nickname.Text = "efe";
            // 
            // önemsiz1
            // 
            this.önemsiz1.AutoSize = true;
            this.önemsiz1.Font = new System.Drawing.Font("Microsoft YaHei", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.önemsiz1.Location = new System.Drawing.Point(576, 91);
            this.önemsiz1.Name = "önemsiz1";
            this.önemsiz1.Size = new System.Drawing.Size(63, 27);
            this.önemsiz1.TabIndex = 5;
            this.önemsiz1.Text = "Skor:";
            // 
            // skor
            // 
            this.skor.AutoSize = true;
            this.skor.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.skor.Location = new System.Drawing.Point(670, 96);
            this.skor.Name = "skor";
            this.skor.Size = new System.Drawing.Size(18, 20);
            this.skor.TabIndex = 6;
            this.skor.Text = "0";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft YaHei", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label2.Location = new System.Drawing.Point(576, 144);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(147, 27);
            this.label2.TabIndex = 7;
            this.label2.Text = "Kalan Hamle:";
            // 
            // hamle
            // 
            this.hamle.AutoSize = true;
            this.hamle.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.hamle.Location = new System.Drawing.Point(747, 149);
            this.hamle.Name = "hamle";
            this.hamle.Size = new System.Drawing.Size(27, 20);
            this.hamle.TabIndex = 8;
            this.hamle.Text = "20";
            // 
            // button2
            // 
            this.button2.Location = new System.Drawing.Point(680, 415);
            this.button2.Name = "button2";
            this.button2.Size = new System.Drawing.Size(75, 23);
            this.button2.TabIndex = 9;
            this.button2.UseVisualStyleBackColor = true;
            // 
            // timer1
            // 
            this.timer1.Interval = 1000;
            this.timer1.Tick += new System.EventHandler(this.timer1_Tick);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Tai Le", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(578, 193);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(116, 26);
            this.label3.TabIndex = 11;
            this.label3.Text = "Kalan süre:";
            // 
            // sure
            // 
            this.sure.AutoSize = true;
            this.sure.Font = new System.Drawing.Font("Microsoft Tai Le", 12F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.sure.Location = new System.Drawing.Point(709, 194);
            this.sure.Name = "sure";
            this.sure.Size = new System.Drawing.Size(60, 25);
            this.sure.TabIndex = 12;
            this.sure.Text = "01:30";
            // 
            // pauseButton
            // 
            this.pauseButton.Location = new System.Drawing.Point(644, 288);
            this.pauseButton.Name = "pauseButton";
            this.pauseButton.Size = new System.Drawing.Size(75, 23);
            this.pauseButton.TabIndex = 13;
            this.pauseButton.Text = "Pause";
            this.pauseButton.UseVisualStyleBackColor = true;
            this.pauseButton.Click += new System.EventHandler(this.pauseButton_Click);
            // 
            // progressBar1
            // 
            this.progressBar1.ForeColor = System.Drawing.Color.Red;
            this.progressBar1.Location = new System.Drawing.Point(581, 222);
            this.progressBar1.Maximum = 60;
            this.progressBar1.Name = "progressBar1";
            this.progressBar1.Size = new System.Drawing.Size(206, 23);
            this.progressBar1.TabIndex = 14;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("$this.BackgroundImage")));
            this.ClientSize = new System.Drawing.Size(843, 450);
            this.Controls.Add(this.progressBar1);
            this.Controls.Add(this.pauseButton);
            this.Controls.Add(this.sure);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.button2);
            this.Controls.Add(this.hamle);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.skor);
            this.Controls.Add(this.önemsiz1);
            this.Controls.Add(this.nickname);
            this.Controls.Add(this.önemsiz);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.panel1);
            this.KeyPreview = true;
            this.Name = "Form1";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Label önemsiz;
        private System.Windows.Forms.Label nickname;
        private System.Windows.Forms.Label önemsiz1;
        private System.Windows.Forms.Label skor;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label hamle;
        private System.Windows.Forms.Button button2;
        private System.Windows.Forms.Timer timer1;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label sure;
        private System.Windows.Forms.Button pauseButton;
        private System.Windows.Forms.ProgressBar progressBar1;
    }
}

