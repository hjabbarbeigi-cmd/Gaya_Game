using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Media;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using WMPLib;
using System.IO;

namespace اصلی
{
    public partial class Form1 : Form
    {
        //   موزیک پس زمینه 
        public static WindowsMediaPlayer player = new WindowsMediaPlayer();

        // صدای کلیک دکمه
         WindowsMediaPlayer button = new WindowsMediaPlayer();

        Form7 f7 = new Form7();

        
        


        public Form1()
        {
            InitializeComponent();


            // موزیک
            string s1 = File.ReadAllText("mode1.txt");
            if (s1 == "True")
            {
                player.URL = "audio//3.mp3";
                player.controls.play();
            }

            //مشخص کردن اینکه فرم کجا باز شود
            this.StartPosition = FormStartPosition.Manual;
            this.Location = new Point(180, 50);
        }

        // قطع موزیک 
        public static void stop()
        {
            if(player != null)
            {
                player.controls.stop();
            }

        }

        // پخش موزیک
        public static void play()
        {
            if (player != null)
            {
                player.controls.play();
            }

        }


        private void Form1_Load(object sender, EventArgs e)
        {
           

            // گذاشتن عکس
            pictureBox1.ImageLocation = "picture\\game.png";


            //delete the background of the lables
            
            label1.Parent = pictureBox1;
            label1.BackColor = Color.Transparent;

            label2.Parent = pictureBox1;
            label2.BackColor = Color.Transparent;

            label3.Parent = pictureBox1;
            label3.BackColor = Color.Transparent;

            label4.Parent = pictureBox1;
            label4.BackColor = Color.Transparent;

            label5.Parent = pictureBox1;
            label5.BackColor = Color.Transparent;
            
            


        }



        private void label5_Click(object sender, EventArgs e)
        {

            // صدای کلیک
            string s = File.ReadAllText("mode.txt");
            if (s == "True")
            {
                button.URL = "audio//2.mp3";
                button.controls.play();
            }

            // 1باز کردن ص مراحل
            new Form2().ShowDialog();
            this.Hide();
            this.Close();

           

        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void label1_Click_1(object sender, EventArgs e)
        {
            // صدای کلیک
            string s = File.ReadAllText("mode.txt");
            if (s == "True")
            {
                button.URL = "audio//2.mp3";
                button.controls.play();
            }

            //باز کردن تنظیمات  
            new Form7().ShowDialog();
            
          
        }

        private void label2_Click(object sender, EventArgs e)
        {
            // صدای کلیک
            string s = File.ReadAllText("mode.txt");
            if (s == "True")
            {
                button.URL = "audio//2.mp3";
                button.controls.play();
            }


            // باز کردن فروشگاه  
            new Form6().ShowDialog();

            
        }

        private void label3_Click(object sender, EventArgs e)
        {
            // صدای کلیک
            string s = File.ReadAllText("mode.txt");
            if (s == "True")
            {
                button.URL = "audio//2.mp3";
                button.controls.play();
            }

            // باز کردن سکه رایگان  
            new Form8().ShowDialog();

        }

      

        
    }
}
