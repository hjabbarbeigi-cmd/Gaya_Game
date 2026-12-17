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
    public partial class Form6 : Form
    {
        // صدای کلیک دکمه
        public WindowsMediaPlayer button = new WindowsMediaPlayer();

        public Form6()
        {
            InitializeComponent();

            //مشخص کردن اینکه فرم کجا باز شود
            this.StartPosition = FormStartPosition.Manual;
            this.Location = new Point(180, 50);
        }

        private void Form6_Load(object sender, EventArgs e)
        {
            // گداشتن عکس
            pictureBox2.ImageLocation = "picture\\shop1.tif";
            pictureBox1.ImageLocation = "picture\\shop.tif";

            

            label1.Parent = pictureBox1;
            label1.BackColor = Color.Transparent;

            label2.Parent = pictureBox1;
            label2.BackColor = Color.Transparent;

            label5.Parent = pictureBox2;
            label5.BackColor = Color.Transparent;

            label4.Parent = pictureBox2;
            label4.BackColor = Color.Transparent;

            label6.Parent = pictureBox2;
            label6.BackColor = Color.Transparent;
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
            this.Close();
        }

        private void label2_Click(object sender, EventArgs e)
        {
            //  سکه
            
        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {

        }

        private void label5_Click(object sender, EventArgs e)
        {

        }

        private void label6_Click(object sender, EventArgs e)
        {

        }
    }
}
