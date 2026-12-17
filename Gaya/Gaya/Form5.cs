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
    public partial class Form51 : Form
    {
        // صدای کلیک دکمه
        public WindowsMediaPlayer button = new WindowsMediaPlayer();

        public Label lable2
        {
            get { return label2; }
        }


        public Form51()
        {
            InitializeComponent();
            //مشخص کردن اینکه فرم کجا باز شود
            this.StartPosition = FormStartPosition.Manual;
            this.Location = new Point(480, 150);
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

            // باز کردن ص اصلی
            new Form2().ShowDialog();
            this.Close();
           
        }

        private void label1_Click(object sender, EventArgs e)
        {
            // باز کردن مرحله بعد

           
        }

        private void Form5_Load(object sender, EventArgs e)
        {

            //delete the background of the lables

            label1.Parent = pictureBox1;
            label1.BackColor = Color.Transparent;

            label2.Parent = pictureBox1;
            label2.BackColor = Color.Transparent;

            label3.Parent = pictureBox1;
            label3.BackColor = Color.Transparent;

            //گداشتن عکس پس زمینه
            pictureBox1.ImageLocation = "picture\\game message.png ";
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }
    }
}
