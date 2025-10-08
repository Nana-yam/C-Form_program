namespace C__Form_program
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            timer1.Interval = 1000;
            timer1.Tick += Timer1_Tick;
            timer1.Start();
        }

        private void Timer1_Tick(object? sender, EventArgs e)
        {
            label1.Text = DateTime.Now.ToString("HH:mm:ss");
        }

        private void button1_Click(object sender, EventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog();
            ofd.Title = Message_manage.Title1;
            if (ofd.ShowDialog() == DialogResult.OK)
            {
                textBox1.Text = ofd.FileName;
            }
        }

        private void bottun2_Click(object sender, EventArgs e)
        {
            try
            {
                if (File.Exists(textBox1.Text))
                {
                    textBox1.Text = File.ReadAllText(textBox1.Text);
                }
                else
                {
                    MessageBox.Show(Message_manage.Msg2, Message_manage.Title4, MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch(Exception ex)
            {
                MessageBox.Show(ex.Message, "ERR", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void bottun3_Click(object sender, EventArgs e)
        {
            try
            {
                File.WriteAllText("output.txt", textBox1.Text);
                MessageBox.Show(Message_manage.Msg3, Message_manage.Title2, MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch
            {
                MessageBox.Show("•Û‘¶‚Å‚«‚Ü‚¹‚ñ‚Å‚µ‚½", "ERR", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void bottun4_Click(object sender, EventArgs e) => panel1.BackColor = System.Drawing.Color.Yellow;
        private void bottun5_Click(object sender, EventArgs e) => panel1.BackColor = System.Drawing.Color.Green;
        private void bottun6_Click(object sender, EventArgs e) => panel1.BackColor = System.Drawing.Color.Blue;

        private void bottun7_Click(object sender, EventArgs e)
        {
            DialogResult dr = MessageBox.Show(Message_manage.Msg1, Message_manage.Title3, MessageBoxButtons.OKCancel, MessageBoxIcon.Question);

            if (dr == DialogResult.OK)
            {
                Form2 f2 = new Form2(textBox1.Text);
                if(f2.ShowDialog() == DialogResult.OK)
                {
                    string returnValue = f2.ReturnValue;
                    MessageBox.Show("–ß‚è’l: " + returnValue, "Šm”F");
                }
            }
        }
    }
}
