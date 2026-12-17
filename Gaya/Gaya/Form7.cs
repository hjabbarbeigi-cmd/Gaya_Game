using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using WMPLib;
using System.IO;

namespace اصلی
{
    public partial class Form7 : Form
    {

        public bool seting;
        public bool seting1;

        // صدای کلیک دکمه
        public WindowsMediaPlayer button = new WindowsMediaPlayer();

        public Form7()
        {
            InitializeComponent();
            //مشخص کردن اینکه فرم کجا باز شود
            this.StartPosition = FormStartPosition.Manual;
            this.Location = new Point(480, 150);
            
        }

        private void Form7_Load(object sender, EventArgs e)
        {
            // کلیک دکمه
            string s = File.ReadAllText("mode.txt");
            if (s == "True")
            {
                pictureBox3.ImageLocation = "";
                pictureBox3.Visible = false;
            }
            else if (s == "False")
            {

                pictureBox3.Visible = true;
                pictureBox3.ImageLocation = "picture\\setting1.png";
            }

            // موزیک اصلی
            string s1 = File.ReadAllText("mode1.txt");
            if (s1 == "True")
            {
                pictureBox2.ImageLocation = "";
                pictureBox2.Visible = false;
            }
            else if (s1 == "False")
            {

                pictureBox2.Visible = true;
                pictureBox2.ImageLocation = "picture\\setting1.png";
            }
            
            //گذاشتن عکس پس زمینه
            pictureBox1.ImageLocation = "picture\\setting.png";



           


            
            pictureBox2.Parent = pictureBox1;
            pictureBox2.BackColor = Color.Transparent;

            pictureBox3.Parent = pictureBox1;
            pictureBox3.BackColor = Color.Transparent;

            
            label1.Parent = pictureBox1;
            label1.BackColor = Color.Transparent;

            label2.Parent = pictureBox1;
            label2.BackColor = Color.Transparent;


            
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
           


        }

        private void label1_Click(object sender, EventArgs e)
        {

            // ذخیره در فایل
            seting1 = false;
            File.WriteAllText("mode1.txt", seting1.ToString());

            // استپ کردن موریک

            Form1.stop();

            // عکس
            pictureBox2.Visible = true;
            pictureBox2.ImageLocation = "picture\\setting1.png";

        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {            
            // ذخیره در فایل
            seting1 = true;
            File.WriteAllText("mode1.txt", seting1.ToString());

            // پلی کردن دوباره موزیک 
            Form1.play();

            // عکس
            pictureBox2.ImageLocation = "";
            pictureBox2.Visible = false;

        }

        private void label2_Click(object sender, EventArgs e)
        {
            // ذخیره در فایل
            seting = false;
            File.WriteAllText("mode.txt", seting.ToString());

            // عکس
            pictureBox3.Visible = true;
            pictureBox3.ImageLocation = "picture\\setting1.png";
        }

        private void pictureBox3_Click(object sender, EventArgs e)
        {
            // ذخیره در فایل
            seting = true;
            File.WriteAllText("mode.txt", seting.ToString());
            
            button.URL = "audio//2.mp3";
            button.controls.play();
            
            // عکس
            pictureBox3.ImageLocation = "";
            pictureBox3.Visible= false;
        }
    }
}
