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
    public partial class Form2 : Form
    {
        public string ReturnValue { get; set; }
        public Form2(string input)
        {
            InitializeComponent();
            textBox1.Text = input;

        }

        private void button1_Click(object sender, EventArgs e)
        {
            var items = textBox1.Text.Split(',');
            if (items.Length > 0) textBox2.Text = items[0];
            if (items.Length > 1) textBox3.Text = items[1];
            if (items.Length > 2) textBox4.Text = items[2];
            if (items.Length > 3) textBox5.Text = items[3];
        }

        private void button2_Click(object sender, EventArgs e)
        {
            textBox2.Text =textBox2.Text.Trim();
            textBox3.Text =textBox3.Text.Trim();
            textBox4.Text =textBox4.Text.Trim();
            textBox5.Text =textBox5.Text.Trim();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            textBox2.Text = textBox2.Text.Replace(" ", "").Replace(" ", "");
            textBox3.Text = textBox3.Text.Replace(" ", "").Replace(" ", "");
            textBox4.Text = textBox4.Text.Replace(" ", "").Replace(" ", "");
            textBox5.Text = textBox5.Text.Replace(" ", "").Replace(" ", "");
        }

        private void button4_Click(object sender, EventArgs e)
        {
            int count = (int)numericUpDown1.Value;
            richTextBox1.Clear();
            for(int i = 0; i<= count; i++)
            {
                richTextBox1.AppendText(string.Join("", Enumerable.Range(0, i + 1)) + Environment.NewLine);
            }
        }
        private void button5_Click(object sender, EventArgs e)
        {
            ReturnValue = textBox1.Text;
            this.DialogResult = DialogResult.OK;
            this.Close();
        }
    }
}
