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
    public partial class Form2 : Form
    {
        // صدای کلیک دکمه
        WindowsMediaPlayer button = new WindowsMediaPlayer();

        public Form2()
        {
            InitializeComponent();
            //مشخص کردن اینکه فرم کجا باز شود
            this.StartPosition = FormStartPosition.Manual;
            this.Location = new Point(180, 50);
        }

        private void Form2_Load(object sender, EventArgs e)
        {
            //اوردن عکسا 
            pictureBox2.ImageLocation = "picture//grade1.tif";
            pictureBox1.ImageLocation = "picture//grade11.tif";


            //delete the background of the lables

            label1.Parent = pictureBox1;
            label1.BackColor = Color.Transparent;

            label2.Parent = pictureBox1;
            label2.BackColor = Color.Transparent;

            label3.Parent = pictureBox2;
            label3.BackColor = Color.Transparent;

            label4.Parent = pictureBox2;
            label4.BackColor = Color.Transparent;

            label5.Parent = pictureBox2;
            label5.BackColor = Color.Transparent;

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

            // باز کردن ص مراحل1
            new Form3().ShowDialog();
            this.Hide();
            this.Close();
        }

        private void label1_Click(object sender, EventArgs e)
        {

            // صدای کلیک
            string s = File.ReadAllText("mode.txt");
            if (s == "True")
            {
                button.URL = "audio//2.mp3";
                button.controls.play();
            }

            // باز کردن ص اصلی
            new Form1().ShowDialog();
            this.Hide();
            this.Close();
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


            // باز کردن ص تنظیمات
            new Form7().ShowDialog();
            
        }

        private void label4_Click(object sender, EventArgs e)
        {
            // صدای کلیک
            string s = File.ReadAllText("mode.txt");
            if (s == "True")
            {
                button.URL = "audio//2.mp3";
                button.controls.play();
            }

            // باز کردن ص مراح2
            new m2().ShowDialog();
            this.Hide();
            this.Close();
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

            // باز کردن ص مراحل3
            new m3().ShowDialog();
            this.Hide();
            this.Close();
        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {

        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }
    }
}
