using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace C__Form_program
{
    public partial class Form3 : Form
    {
        public Form3()
        {
            InitializeComponent();
        }

        private void Form3_Load(object sender, EventArgs e)
        {
            pictureBox1.Image = Image.FromFile("https://images.pexels.com/photos/34190187/pexels-photo-34190187.jpeg?cs=srgb&dl=pexels-larissafarber-34190187.jpg&fm=jpg&w=640&h=881&_gl=1*1q4eagm*_ga*MTk4MTU0OTA4MC4xNzU5ODg3MDgw*_ga_8JE65Q40S6*czE3NTk4ODcwNzkkbzEkZzEkdDE3NTk4ODcxMjEkajE4JGwwJGgw");
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
        }

        private void radioButton_CheckedChanged(object sender, EventArgs e)
        {
            RadioButton rb = sender as RadioButton;
            if (rb.Checked)
            {
                label1.Text = rb.Text;
            }
        }

        private void radioButton8_CheckedChanged(object sender, EventArgs e)
        {
            if (radioButton8.Checked)
            {
                comboBox1.Items.Clear();
                comboBox1.Items.AddRange(new string[] {"Mon", "Tue", "Wed", "Thu", "Fri", "Sat", "Sun"});
            }
        }

        private void radioButton9_CheckedChanged(object sender, EventArgs e)
        {
            if (radioButton9.Checked)
            {
                comboBox1.Items.Clear();
                comboBox1.Items.AddRange(new string[]
                {
                    "Jan.","Feb.","Mar.","Apr.","May.","Jun.","Jul.","Aug.","Sep.","Oct.","Nov.","Dec."
                });
            }
        }

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {
            if (checkBox1.Checked)
            {
                MessageBox.Show(Message_manage.Msg4, Message_manage.Title3, MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void button1_MouseEnter(object sender, EventArgs e)
        {
            button1.ForeColor = System.Drawing.Color.Black;
            button1.Cursor = Cursors.Hand;
        }

        private void button1_MouseLeave(object sender, EventArgs e)
        {
            button1.ForeColor =System.Drawing.Color.Yellow;
            button1.Cursor = Cursors.Default;
        }

        private void radioButton10_CheckedChanged(object sender, EventArgs e)
        {
            if(radioButton10.Checked) pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
        }

        private void radioButton11_CheckedChanged(object sender, EventArgs e)
        {
            if (radioButton11.Checked) pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
        }

        private void radioButton12_CheckedChanged(object sender, EventArgs e)
        {
            if (radioButton12.Checked) pictureBox1.SizeMode = PictureBoxSizeMode.CenterImage;
        }
    }
}
