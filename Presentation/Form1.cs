namespace Presentation
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (label1.Text == "Rojo")
            {
                label1.Text = "Verde";
                label1.BackColor = Color.Green;
            }
            else;
            {
                label1.Text = "Rojo";
                label1.BackColor= Color.Red;
            }
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            label3.Text = comboBox1.SelectedItem.ToString();
        }

        private void BtnAgregar_Click(object sender, EventArgs e)
        {
            comboBox1.Items.Add(textBox1.Text);
            textBox1.Clear();
        }

        private void dateTimePicker1_ValueChanged(object sender, EventArgs e)
        {
            comboBox1.Items.Add(dateTimePicker1.Text);
        }

        private void btnAgregarFecha_Click(object sender, EventArgs e)
        {
            ComboBoxFecha.Items.Add(dateTimePicker1.Text);
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            label5.Text = $"valor del intervalo $" +(timer1.Interval);
        }
    }
}
