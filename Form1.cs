using System.Xml.Linq;

namespace WinForms.UserDefineFunction
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        string fname;
        string lname;

        private bool checkName(string name)
        {
            if (string.IsNullOrWhiteSpace(name))
            {
                MessageBox.Show("กำหนดให้ไม่เป็นที่ว่าง");
                return false;
            }
            if (name.Length < 2)
            {
                MessageBox.Show("กำหนดให้มีอย่างน้อย 2 ตัว");
                return false;
            }
            return true;
        }

        private bool checkPassword(TextBox password, TextBox ConfirPassword)
        {
            if (string.IsNullOrWhiteSpace(password.Text) || string.IsNullOrWhiteSpace(ConfirPassword.Text))
            {
                MessageBox.Show("กำหนดให้ไม่เป็นที่ว่าง");
                password.Focus();
                return false;
            }
            if (password.Text.Length < 8)
            {
                MessageBox.Show("กำหนดให้มีอย่างน้อย 8 ตัว");
                password.Focus();
                return false;
            }
            if (password.Text != ConfirPassword.Text)
            {
                MessageBox.Show("รหัสผ่านไม่ตรงกัน");
                ConfirPassword.Focus();
                return false;
            }
            return true;
        }
        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox3_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox4_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox5_TextChanged(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {

            fname = textBox1.Text;
            lname = textBox5.Text;
            checkName(fname);
            checkName(lname);
            checkPassword(textBox3, textBox4);
        }

      
        
    }
}
