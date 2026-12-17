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
    public partial class Form3 : Form
    {
        // صدای کلیک دکمه
        WindowsMediaPlayer button = new WindowsMediaPlayer();

        public Form3()
        {
            InitializeComponent();
            //مشخص کردن اینکه فرم کجا باز شود
            this.StartPosition = FormStartPosition.Manual;
            this.Location = new Point(180, 50);

        }

        private void Form3_Load(object sender, EventArgs e)
        {
            //گداشتن عکس 
            pictureBox1.ImageLocation = "picture\\grade sabzak.png ";

            //delete the background of the lables

            label1.Parent = pictureBox1;
            label1.BackColor = Color.Transparent;

            label4.Parent = pictureBox1;
            label4.BackColor = Color.Transparent;

            label2.Parent = pictureBox1;
            label2.BackColor = Color.Transparent;

            pictureBox2.Parent = pictureBox1;
            pictureBox2.BackColor= Color.Transparent;

            pictureBox3.Parent = pictureBox1;
            pictureBox3.BackColor= Color.Transparent;

            pictureBox4.Parent = pictureBox1;
            pictureBox4.BackColor= Color.Transparent;

            pictureBox5.Parent = pictureBox1;
            pictureBox5.BackColor= Color.Transparent;

            pictureBox6.Parent = pictureBox1;
            pictureBox6.BackColor= Color.Transparent;

            pictureBox7.Parent = pictureBox1;
            pictureBox7.BackColor= Color.Transparent;

            pictureBox8.Parent = pictureBox1;
            pictureBox8.BackColor= Color.Transparent;

            pictureBox9.Parent = pictureBox1;
            pictureBox9.BackColor= Color.Transparent;

            pictureBox10.Parent = pictureBox1;
            pictureBox10.BackColor= Color.Transparent;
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

            // باز کردن ص مرحله1
            new Form2().ShowDialog();
            this.Hide();
            this.Close();
        }

       
       
        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }



        private void pictureBox3_Click(object sender, EventArgs e)
        {
            // صدای کلیک
            string s = File.ReadAllText("mode.txt");
            if (s == "True")
            {
                button.URL = "audio//2.mp3";
                button.controls.play();
            }

            // باز کردن ص بازی
            new Form4().ShowDialog();
            this.Hide();
            this.Close();

            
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

            // باز کردن ص بازی

            new Form4().ShowDialog();
            this.Hide();
            this.Close();

            
        }

        private void pictureBox4_Click(object sender, EventArgs e)
        {
            // صدای کلیک
            string s = File.ReadAllText("mode.txt");
            if (s == "True")
            {
                button.URL = "audio//2.mp3";
                button.controls.play();
            }

            // باز کردن ص بازی
            new Form4().ShowDialog();
            this.Hide();
            this.Close();

            
        }

        private void pictureBox5_Click(object sender, EventArgs e)
        {
            // صدای کلیک
            string s = File.ReadAllText("mode.txt");
            if (s == "True")
            {
                button.URL = "audio//2.mp3";
                button.controls.play();
            }

            // باز کردن ص بازی
            new Form4().ShowDialog();
            this.Hide();
            this.Close();

            
        }

        private void pictureBox6_Click(object sender, EventArgs e)
        {
            // صدای کلیک
            string s = File.ReadAllText("mode.txt");
            if (s == "True")
            {
                button.URL = "audio//2.mp3";
                button.controls.play();
            }

            // باز کردن ص بازی
            new Form4().ShowDialog();
            this.Hide();
            this.Close();

           
        }

        private void pictureBox7_Click(object sender, EventArgs e)
        {
            // صدای کلیک
            string s = File.ReadAllText("mode.txt");
            if (s == "True")
            {
                button.URL = "audio//2.mp3";
                button.controls.play();
            }

            // باز کردن ص بازی
            new Form4().ShowDialog();
            this.Hide();
            this.Close();

        }   

        private void pictureBox8_Click(object sender, EventArgs e)
        {
            // صدای کلیک
            string s = File.ReadAllText("mode.txt");
            if (s == "True")
            {
                button.URL = "audio//2.mp3";
                button.controls.play();
            }

            // باز کردن ص بازی
            new Form4().ShowDialog();
            this.Hide();
            this.Close();

           
        }
    }
}
