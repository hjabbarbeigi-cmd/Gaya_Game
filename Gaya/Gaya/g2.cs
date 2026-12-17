using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using WMPLib;
using System.IO;

namespace اصلی
{

    public partial class g2 : Form
    {
        // صدای کلیک دکمه
        public WindowsMediaPlayer button = new WindowsMediaPlayer();

        // نگهداری  کلمات
        string word;

        // میزان سکه
        int score = 500;


        public g2()
        {
            InitializeComponent();

            //مشخص کردن اینکه فرم کجا باز شود
            this.StartPosition = FormStartPosition.Manual;
            this.Location = new Point(180, 50);
        }

        private void g2_Load(object sender, EventArgs e)
        {
            //گداشتن عکس پس زمینه

            pictureBox1.ImageLocation = "picture\\game zardak.tif";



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

            label6.Parent = pictureBox1;
            label6.BackColor = Color.Transparent;

            label7.Parent = pictureBox1;
            label7.BackColor = Color.Transparent;

            label8.Parent = pictureBox1;
            label8.BackColor = Color.Transparent;

            label9.Parent = pictureBox1;
            label9.BackColor = Color.Transparent;


            label10.Parent = pictureBox1;
            label10.BackColor = Color.Transparent;


            label11.Parent = pictureBox1;
            label11.BackColor = Color.Transparent;


            label12.Parent = pictureBox1;
            label12.BackColor = Color.Transparent;


            label13.Parent = pictureBox1;
            label13.BackColor = Color.Transparent;


            label14.Parent = pictureBox1;
            label14.BackColor = Color.Transparent;


            label15.Parent = pictureBox1;
            label15.BackColor = Color.Transparent;


            label16.Parent = pictureBox1;
            label16.BackColor = Color.Transparent;

            label17.Parent = pictureBox1;
            label17.BackColor = Color.Transparent;

            label18.Parent = pictureBox1;
            label18.BackColor = Color.Transparent;

            label19.Parent = pictureBox1;
            label19.BackColor = Color.Transparent;

            label20.Parent = pictureBox1;
            label20.BackColor = Color.Transparent;
        }

        private void label1_Click(object sender, EventArgs e)
        {
            string s = File.ReadAllText("mode.txt");
            if (s == "True")
            {
                button.URL = "audio//2.mp3";
                button.controls.play();
            }

            //1
            if (label11.Text == "")
            {

                if (score > 45)
                {
                    label11.Text = "ب";

                    score -= 45;
                    label8.Text = score.ToString();
                }
            }

            //2
            else if (label11.Text == "ب" && label14.Text == "")
            {
                if (score > 45)
                {
                    label14.Text = "ر";

                    score -= 45;
                    label8.Text = score.ToString();
                }
            }

            //3
            else if (label14.Text == "ر" && label17.Text == "")
            {

                if (score > 45)
                {
                    label17.Text = "ب";

                    score -= 45;
                    label8.Text = score.ToString();
                }
            }

            //11
            else if (label17.Text == "ب" && label12.Text == "")
            {
                if (score > 45)
                {
                    label12.Text = "ر";

                    score -= 45;
                    label8.Text = score.ToString();
                }
            }

            //22
            else if (label12.Text == "ر" && label15.Text == "")
            {

                if (score > 45)
                {
                    label15.Text = "ن";

                    score -= 45;
                    label8.Text = score.ToString();
                }
            }

            //33
            else if (label15.Text == "ن" && label18.Text == "")
            {

                if (score > 45)
                {
                    label18.Text = "ر";

                    score -= 45;
                    label8.Text = score.ToString();
                }
            }

            //111
            else if (label18.Text == "ر" && label13.Text == "")
            {
                if (score > 45)
                {
                    label13.Text = "ج";

                    score -= 45;
                    label8.Text = score.ToString();
                }
            }

            //222
            else if (label13.Text == "ج" && label16.Text == "")
            {
                if (score > 45)
                {
                    label16.Text = "ج";

                    score -= 45;
                    label8.Text = score.ToString();
                }
            }

            //333
            else if (label16.Text == "ج" && label19.Text == "")
            {
                if (score > 45)
                {
                    label19.Text = "ن";

                    score -= 45;
                    label8.Text = score.ToString();
                }
            }

            //3333
            else if (label19.Text == "ن" && label20.Text == "")
            {
                if (score > 45)
                {
                    label20.Text = "ج";

                    score -= 45;
                    label8.Text = score.ToString();
                }
            }



            if (label11.Text == "ب" && label12.Text == "ر" && label13.Text == "ج"
            && label14.Text == "ر" && label15.Text == "ن" &&
            label16.Text == "ج" && label17.Text == "ب" && label18.Text == "ر" &&
            label19.Text == "ن" && label20.Text == "ج")
            {



                // باز کردن  مرحله
                new Form51().ShowDialog();
                label8.Text += 20.ToString();

            }
        }

        private void label9_Click(object sender, EventArgs e)
        {
            string s = File.ReadAllText("mode.txt");
            if (s == "True")
            {
                button.URL = "audio//2.mp3";
                button.controls.play();
            }

            // باز کردن ص مرحله2
            new Form3().ShowDialog();
            this.Close();
        }

        private void label2_Click(object sender, EventArgs e)
        {
            string s = File.ReadAllText("mode.txt");
            if (s == "True")
            {
                button.URL = "audio//2.mp3";
                button.controls.play();
            }

            // پاک کردن کلماتی که اشتباه انتخاب کردیم
            label4.Text = "";
            label5.Enabled = true;
            label6.Enabled = true;
            label7.Enabled = true;
            label10.Enabled = true;
            word = "";
        }

        private void label3_Click(object sender, EventArgs e)
        {
            string s = File.ReadAllText("mode.txt");
            if (s == "True")
            {
                button.URL = "audio//2.mp3";
                button.controls.play();
            }

            // جابجایی حروف

            if (label6.Text == "ج")
            {
                label5.Text = "ج";
                label6.Text = "ر";
                label7.Text = "ب";
                label10.Text = "ن";
            }

            else if (label6.Text == "ر" && label7.Text == "ب")
            {
                label5.Text = "ن";
                label6.Text = "ب";
                label7.Text = "ر";
                label10.Text = "ج";
            }

            else if (label6.Text == "ب" && label7.Text == "ر")
            {
                label5.Text = "ر";
                label6.Text = "ج";
                label7.Text = "ن";
                label10.Text = "ب";
            }


        }

        private void label4_Click(object sender, EventArgs e)
        {
            string s = File.ReadAllText("mode.txt");
            if (s == "True")
            {
                button.URL = "audio//2.mp3";
                button.controls.play();
            }

            string m = "برج";
            string o = "رنج";
            string r = "برنج";


            if (label4.Text == m)
            {
                label11.Text = "ب";
                label12.Text = "ر";
                label13.Text = "ج";
            }

            if (label4.Text == o)
            {
                label14.Text = "ر";
                label15.Text = "ن";
                label16.Text = "ج";
            }

            if (label4.Text == r)
            {
                label17.Text = "ب";
                label18.Text = "ر";
                label19.Text = "ن";
                label20.Text = "ج";
            }


            label4.Text = "";
            word = "";
            label5.Enabled = true;
            label6.Enabled = true;
            label7.Enabled = true;
            label10.Enabled = true;


            
            if (label11.Text == "ب" && label12.Text == "ر" && label13.Text == "ج"
            && label14.Text == "ر" && label15.Text == "ن" &&
            label16.Text == "ج" && label17.Text == "ب" && label18.Text == "ر" &&
            label19.Text == "ن" && label20.Text == "ج")
            {



                // باز کردن  مرحله
                new Form51().ShowDialog();
                label8.Text += 20.ToString();

            }

        }

        private void label5_Click(object sender, EventArgs e)
        {
            string s = File.ReadAllText("mode.txt");
            if (s == "True")
            {
                button.URL = "audio//2.mp3";
                button.controls.play();
            }

            word += label5.Text;
            label4.Text = word;
            label5.Enabled = false;
        }

        private void label6_Click(object sender, EventArgs e)
        {
            string s = File.ReadAllText("mode.txt");
            if (s == "True")
            {
                button.URL = "audio//2.mp3";
                button.controls.play();
            }

            word += label6.Text;
            label4.Text = word;
            label6.Enabled = false;
        }

        private void label7_Click(object sender, EventArgs e)
        {
            string s = File.ReadAllText("mode.txt");
            if (s == "True")
            {
                button.URL = "audio//2.mp3";
                button.controls.play();
            }

            word += label7.Text;
            label4.Text = word;
            label7.Enabled = false;
        }

        private void label10_Click(object sender, EventArgs e)
        {
            string s = File.ReadAllText("mode.txt");
            if (s == "True")
            {
                button.URL = "audio//2.mp3";
                button.controls.play();
            }

            word += label10.Text;
            label4.Text = word;
            label10.Enabled = false;
        }

        private void label9_Click_1(object sender, EventArgs e)
        {
            string s = File.ReadAllText("mode.txt");
            if (s == "True")
            {
                button.URL = "audio//2.mp3";
                button.controls.play();
            }

            // باز کردن ص مرحله2
            new m2().ShowDialog();
            this.Close();
        }

        private void label8_Click(object sender, EventArgs e)
        {

        }

        private void label14_Click(object sender, EventArgs e)
        {

        }
    }
    
}
