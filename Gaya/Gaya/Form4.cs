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
   
    public partial class Form4 : Form
    {

        // صدای کلیک دکمه
        public WindowsMediaPlayer button = new WindowsMediaPlayer();


        // نگهداری  کلمات
        string word;

        // میزان سکه
        int score =500 ;

        

        public Form4()
        {
            InitializeComponent();

            //مشخص کردن اینکه فرم کجا باز شود
            this.StartPosition = FormStartPosition.Manual;
            this.Location = new Point(180, 50);

        }

        private void Form4_Load(object sender, EventArgs e)
        {
            

            //گداشتن عکس پس زمینه

            pictureBox1.ImageLocation = "picture\\game sabzak.tif";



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


           
        }



        private void label7_Click(object sender, EventArgs e)
        {
            // صدای کلیک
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

        private void label6_Click(object sender, EventArgs e)
        {
            // صدای کلیک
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

        private void label5_Click(object sender, EventArgs e)
        {
            // صدای کلیک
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

        private void label2_Click(object sender, EventArgs e)
        {
            // صدای کلیک
            string s = File.ReadAllText("mode.txt");
            if (s == "True")
            {
                button.URL = "audio//2.mp3";
                button.controls.play();
            }

            label4.Text = "";
            label5.Enabled = true;
            label6.Enabled = true;
            label7.Enabled = true;
            word = "";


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

            string word1 = "زن";
            string word2 = "گز";
            string word3 = "زنگ";


            if (label4.Text == word1)
            {
                label10.Text= "ز";
                label11.Text = "ن";
            }

            if (label4.Text == word2)
            {
                label12.Text = "گ";
                label13.Text = "ز";
            }

            if (label4.Text == word3)
            {
                label14.Text = "ز";
                label15.Text = "ن";
                label16.Text = "گ";
            }


            label4.Text = "";
            word = "";
            label5.Enabled = true;
            label6.Enabled = true;
            label7.Enabled = true;



            if (label10.Text == "ز" && label11.Text == "ن" && label12.Text == "گ"
            && label13.Text =="ز" && label14.Text =="ز" &&
            label15.Text =="ن" && label16.Text =="گ" )
            {

                

                // پیام شما برنده شدید
                new Form51().ShowDialog();
                label8.Text += 20.ToString();
                this.Close();


                

            }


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

            // جابجایی حروف

            if (label5.Text == "ن")
            {
                label5.Text = "گ";
                label6.Text = "ز";
                label7.Text = "ن";
            }

            else if (label6.Text == "ز" && label7.Text == "ن")
            {
                label5.Text = "ز";
                label6.Text = "ن";
                label7.Text = "گ";
            }

            else if (label6.Text == "ن" && label7.Text == "گ")
            {
                label5.Text = "ن";
                label6.Text = "گ";
                label7.Text = "ز";
            }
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

            //کمک به کاربر
            //1
            if (label10.Text == "")
                {

                    if (score > 45)
                    {
                        label10.Text = "ز";

                        score -= 45;
                        label8.Text = score.ToString();
                    }
                }

                //2
                else if (label10.Text == "ز" && label12.Text == "")
                {
                    if (score > 45)
                    {
                        label12.Text = "گ";

                        score -= 45;
                        label8.Text = score.ToString();
                    }
                }

                //3
                else if (label12.Text == "گ" && label14.Text == "" )
                {

                    if (score > 45)
                    {
                        label14.Text = "ز";

                        score -= 45;
                        label8.Text = score.ToString();
                    }
                }

                //11
                else if (label14.Text == "ز" && label11.Text == "" )
                {
                    if (score > 45)
                    {
                        label11.Text = "ن";

                        score -= 45;
                        label8.Text = score.ToString();
                    }
                }

                //22
                else if (label11.Text == "ن" && label13.Text == "" )
                {

                    if (score > 45)
                        {
                        label13.Text = "ز";

                        score -= 45;
                            label8.Text = score.ToString();
                        }
                }

                //33
                else if (label13.Text == "ز" && label15.Text == "" )
                {

                    if (score > 45)
                    {
                        label15.Text = "ن";

                        score -= 45;
                        label8.Text = score.ToString();
                    }
                }

                //333
                else if (label15.Text == "ن" && label16.Text == "")
                {
                    if (score > 45)
                    {
                        label16.Text = "گ";

                        score -= 45;
                        label8.Text = score.ToString();
                    }
                }

            if (label10.Text == "ز" && label11.Text == "ن" && label12.Text == "گ"
            && label13.Text == "ز" && label14.Text == "ز" &&
            label15.Text == "ن" && label16.Text == "گ")
            {



                // پیام شما برنده شدید
                new Form51().ShowDialog();
                label8.Text += 20.ToString();
                this.Close();

                
                
            }
        }

        private void label9_Click(object sender, EventArgs e)
        {
            // صدای کلیک
            string s = File.ReadAllText("mode.txt");
            if (s == "True")
            {
                button.URL = "audio//2.mp3";
                button.controls.play();
            }

            // باز کردن ص مرحله2
            new Form3().ShowDialog();
            this.Hide();
            this.Close();

            button.URL = "audio//3.mp3";
            button.controls.play();

            
        }

        private void label8_Click(object sender, EventArgs e)
        {
           
        }
    }
}
