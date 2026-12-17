using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO;
using WMPLib;

namespace اصلی
{
   
    public partial class Form8 : Form
    {
        // صدای کلیک دکمه
        public WindowsMediaPlayer button = new WindowsMediaPlayer();

        // تعریف متغیر
        int movie;
        Random random = new Random();

        public Form8()
        {
            InitializeComponent();

            //مشخص کردن اینکه فرم کجا باز شود
            this.StartPosition = FormStartPosition.Manual;
            this.Location = new Point(400, 110);
        }

        private void Form8_Load(object sender, EventArgs e)
        {

            //گداشتن عکس 
            pictureBox1.ImageLocation = "picture\\coin.tif";
            pictureBox2.ImageLocation = "picture\\coin1.tif";

            // پخش فیلم
            axWindowsMediaPlayer1.uiMode = "none";
            movie = random.Next(1, 4);
            axWindowsMediaPlayer1.URL = "movie\\" + movie.ToString() + ".mp4";
            timer1.Enabled = true;



        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {
            // صدای کلیک
            string s = File.ReadAllText("mode.txt");
            if (s == "True")
            {
                button.URL = "audio//2.mp3";
                button.controls.play();
            }

            // رفتن به یک سایت
            if (movie==1 || movie==3)
                System.Diagnostics.Process.Start("https://cafebazaar.ir/app/com.supercell.clashroyale");
            else if(movie==2)
                System.Diagnostics.Process.Start("https://par30games.net/27432/download-middle-earth-shadow-of-war-definitive-edition-game-for-pc/\r\n");
            

            // متوقف کردن فیلم
            axWindowsMediaPlayer1.Ctlcontrols.stop();

            new Form1().ShowDialog();
            this.Close();
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            // نمایان شدن دکمه بیرون رفتن
           
            pictureBox1.Visible = true;
            timer1.Stop();
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            // صدای کلیک
            string s = File.ReadAllText("mode.txt");
            if (s == "True")
            {
                button.URL = "audio//2.mp3";
                button.controls.play();
            }

            // بسته شدن فرم 8
            this.Hide();
            this.Close();
            axWindowsMediaPlayer1.Ctlcontrols.stop();

        }

        private void axWindowsMediaPlayer1_Enter(object sender, EventArgs e)
        {

        }
    }
}
