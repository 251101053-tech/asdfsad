namespace asdfsadsadf
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        CRUD std = new CRUD();

        private void Form1_Load(object sender, EventArgs e)
        {
            dataGridView1.DataSource = std.listele();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            std.Ekle(textBox1.Text, textBox2.Text, textBox3.Text);
            dataGridView1.DataSource = std.listele();

        }
    }
}