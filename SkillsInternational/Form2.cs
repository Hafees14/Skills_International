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
    public partial class Form2 : Form
    {
        public Form2()
        {
            InitializeComponent();
        }

        private void Form2_Load(object sender, EventArgs e)
        {
            // TODO: This line of code loads data into the 'skills_InternationalDataSet.StudentRegistration' table. You can move, or remove it, as needed.
            this.studentRegistrationTableAdapter.Fill(this.skills_InternationalDataSet.StudentRegistration);

        }

        private void logoutlinklbl_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            this.Hide();
            Form1 Login = new Form1();
            Login.Show();
        }

        private void extlinklbl_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            Application.Exit();
        }

        private void backbtn_Click(object sender, EventArgs e)
        {

            this.Hide();
            Form4 Registration = new Form4();
            Registration.Show();
        }
    }
}
