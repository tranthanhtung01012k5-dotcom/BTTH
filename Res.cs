using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace baithwin
{
    public partial class Res : Form
    {
        public Res()
        {
            InitializeComponent();
        }

      
        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void txtUser_TextChanged(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            string name = txtName.Text;
            string user = txtUserName.Text;
            string pass = txtPass.Text;
            string rePass = txtRePass.Text;
            if ( pass == rePass)
            {
                MessageBox.Show("Mật khẩu nhập chính xác");
                Form1 f2 = new Form1();
                f2.Show();
                this.Close();
            }
            else
            {
                MessageBox.Show("Mật khẩu không chính xác");
            }
        }
    }
}
