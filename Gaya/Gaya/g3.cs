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
using System.IO;
using WMPLib;

namespace اصلی
{
    public partial class g3 : Form
    {
        // صدای کلیک دکمه
        public WindowsMediaPlayer button = new WindowsMediaPlayer();


        // نگهداری  کلمات
        string word;

        // میزان سکه
        int score = 500;

        public g3()
        {
            InitializeComponent();
            //مشخص کردن اینکه فرم کجا باز شود
            this.StartPosition = FormStartPosition.Manual;
            this.Location = new Point(180, 50);
        }

        private void g3_Load(object sender, EventArgs e)
        {
            //گداشتن عکس پس زمینه

            pictureBox1.ImageLocation = "picture\\game abrak.tif";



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

            label21.Parent = pictureBox1;
            label21.BackColor = Color.Transparent;

            label22.Parent = pictureBox1;
            label22.BackColor = Color.Transparent;

            label23.Parent = pictureBox1;
            label23.BackColor = Color.Transparent;

            label24.Parent = pictureBox1;
            label24.BackColor = Color.Transparent;

           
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
                    label11.Text = "م";

                    score -= 45;
                    label10.Text = score.ToString();
                }
            }

            //2
            else if (label11.Text == "م" && label14.Text == "")
            {
                if (score > 45)
                {
                    label14.Text = "ک";

                    score -= 45;
                    label10.Text = score.ToString();
                }
            }

            //3
            else if (label14.Text == "ک" && label17.Text == "")
            {

                if (score > 45)
                {
                    label17.Text = "م";

                    score -= 45;
                    label10.Text = score.ToString();
                }
            }

            //4
            else if (label17.Text == "م" && label21.Text == "")
            {
                if (score > 45)
                {
                    label21.Text = "ک";

                    score -= 45;
                    label10.Text = score.ToString();
                }
            }

            //22
            else if (label21.Text == "ک" && label12.Text == "")
            {

                if (score > 45)
                {
                    label12.Text = "ل";

                    score -= 45;
                    label10.Text = score.ToString();
                }
            }

            //33
            else if (label12.Text == "ل" && label15.Text == "")
            {

                if (score > 45)
                {
                    label15.Text = "ل";

                    score -= 45;
                    label10.Text = score.ToString();
                }
            }

            //111
            else if (label15.Text == "ل" && label18.Text == "")
            {
                if (score > 45)
                {
                    label18.Text = "ل";

                    score -= 45;
                    label10.Text = score.ToString();
                }
            }

            //222
            else if (label18.Text == "ل" && label22.Text == "")
            {
                if (score > 45)
                {
                    label22.Text = "ل";

                    score -= 45;
                    label10.Text = score.ToString();
                }
            }

            //333
            else if (label22.Text == "ل" && label13.Text == "")
            {
                if (score > 45)
                {
                    label13.Text = "ک";

                    score -= 45;
                    label10.Text = score.ToString();
                }
            }

            //3333
            else if (label13.Text == "ک" && label16.Text == "")
            {
                if (score > 45)
                {
                    label16.Text = "م";

                    score -= 45;
                    label10.Text = score.ToString();
                }
            }


            else if (label16.Text == "م" && label19.Text == "")
            {
                if (score > 45)
                {
                    label19.Text = "ک";

                    score -= 45;
                    label10.Text = score.ToString();
                }
            }

            else if (label19.Text == "ک" && label23.Text == "")
            {
                if (score > 45)
                {
                    label23.Text = "م";

                    score -= 45;
                    label10.Text = score.ToString();
                }
            }

            else if (label23.Text == "م" && label20.Text == "")
            {
                if (score > 45)
                {
                    label20.Text = "ه";

                    score -= 45;
                    label10.Text = score.ToString();
                }
            }

            else if (label20.Text == "ه" && label24.Text == "")
            {
                if (score > 45)
                {
                    label24.Text = "ه";

                    score -= 45;
                    label10.Text = score.ToString();
                }
            }


            if (label11.Text == "م" && label12.Text == "ل" && label13.Text == "ک"
            && label14.Text == "ک" && label15.Text == "ل" &&
            label16.Text == "م" && label17.Text == "م" && label18.Text == "ل" &&
            label19.Text == "ک" && label20.Text == "ه" && label21.Text == "ک" && label22.Text == "ل" 
            && label23.Text == "م" && label24.Text == "ه")
            {



                // باز کردن  مرحله
                new Form51().ShowDialog();
                label10.Text += 20.ToString();

            }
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
            label8.Enabled = true;
            word = "";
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
            new m3().ShowDialog();
            this.Close();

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

            if (label6.Text == "م")
            {
                label5.Text = "ل";
                label6.Text = "ک";
                label7.Text = "م";
                label8.Text = "ه";
            }

            else if (label6.Text == "ک" && label7.Text == "م")
            {
                label5.Text = "م";
                label6.Text = "ه";
                label7.Text = "ک";
                label8.Text = "ل";
            }

            else if (label6.Text == "ه" && label7.Text == "ک")
            {
                label5.Text = "ه";
                label6.Text = "ل";
                label7.Text = "م";
                label8.Text = "ک";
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

            string m = "ملک";
            string o = "کلم";
            string r = "ملکه";
            string v = "کلمه";


            if (label4.Text == m)
            {
                label11.Text = "م";
                label12.Text = "ل";
                label13.Text = "ک";
            }

            if (label4.Text == o)
            {
                label14.Text = "ک";
                label15.Text = "ل";
                label16.Text = "م";
            }

            if (label4.Text == r)
            {
                label17.Text = "م";
                label18.Text = "ل";
                label19.Text = "ک";
                label20.Text = "ه";
            }

            if (label4.Text == v)
            {
                label21.Text = "ک";
                label22.Text = "ل";
                label23.Text = "م";
                label24.Text = "ه";
            }


            label4.Text = "";
            word = "";
            label5.Enabled = true;
            label6.Enabled = true;
            label7.Enabled = true;
            label8.Enabled = true;


            if (label11.Text == "م" && label12.Text == "ل" && label13.Text == "ک"
            && label14.Text == "ک" && label15.Text == "ل" &&
            label16.Text == "م" && label17.Text == "م" && label18.Text == "ل" &&
            label19.Text == "ک" && label20.Text == "ه" && label21.Text == "ک" && label22.Text == "ل"
            && label23.Text == "م" && label24.Text == "ه")
            {



                // باز کردن  مرحله
                new Form51().ShowDialog();
                label10.Text += 20.ToString();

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

        private void label8_Click(object sender, EventArgs e)
        {
            string s = File.ReadAllText("mode.txt");
            if (s == "True")
            {
                button.URL = "audio//2.mp3";
                button.controls.play();
            }

            word += label8.Text;
            label4.Text =word;
            label8.Enabled = false;
        }
    }
}
