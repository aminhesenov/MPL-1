namespace firstLesson
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            
            if(username.Text== "admin" && password.Text == "12345")
               // MessageBox.Show("Correct");//bildirish qutusu
               notf.Text= "Correct";
            else
               // MessageBox.Show("Username or password in correct");
               notf.Text = "Username or password in correct";
        }
    }
}
