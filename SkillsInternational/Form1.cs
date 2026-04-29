using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SkillsInternational
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void lgnbtn_Click(object sender, EventArgs e)
        {
            string UName = untxtbox.Text;
            string PWord = pwtxtbox.Text;

            if (UName == "Admin" && PWord== "Skills@123")
            {
                MessageBox.Show("Login Successful", "LOGIN", MessageBoxButtons.OK, MessageBoxIcon.Information);

                this.Hide();
                Form4 StudentRegistration = new Form4();
                StudentRegistration.Show();
            }
            else
            {
                MessageBox.Show("Login Failed","LOGIN",MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void extbtn_Click(object sender, EventArgs e)
        {
            if(MessageBox.Show("Are you sure want to exit","Exit",MessageBoxButtons.YesNo,MessageBoxIcon.Warning)==DialogResult.Yes)
            {
                Application.Exit();
            }
        }

        private void clrbtn_Click(object sender, EventArgs e)
        {
                untxtbox.Clear();
                pwtxtbox.Clear();
        }

        private void extbtn_Click_1(object sender, EventArgs e)
        {
            if (MessageBox.Show("Are you sure want to exit", "Exit", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
            {
                Application.Exit();
            }
        }
    }
}
