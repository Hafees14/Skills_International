using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SkillsInternational
{
    public partial class Form4 : Form
    {
        public Form4()
        {
            InitializeComponent();
            LoadRegNo();
        }

        private string constring = @"Data Source=DESKTOP-HGHB0P2;Initial Catalog=Skills_International;Integrated Security=True;TrustServerCertificate=True";

       
        private void LoadRegNo()
        {
            try
            {
                using (SqlConnection con = new SqlConnection(constring))
                {
                    string qry = "SELECT RegNo FROM StudentRegistration";
                    SqlCommand cmd = new SqlCommand(qry, con);
                    con.Open();

                    SqlDataReader reader = cmd.ExecuteReader();
                    while (reader.Read())
                    {
                        regnocombox.Items.Add(reader["RegNo"].ToString());
                    }
                }
            }
            catch(Exception ex)
            {
                MessageBox.Show("Error while Loading: "+ ex.Message);
            }
        }

        private void LoadStudentDetails(int RegNo)
        {
            try
            {
                using (SqlConnection con = new SqlConnection(constring))
                {
                    string qry = "SELECT * FROM StudentRegistration WHERE RegNo = @RegNo";
                    SqlCommand cmd = new SqlCommand(qry, con);
                    cmd.Parameters.AddWithValue("@RegNo", RegNo);
                    con.Open();

                    SqlDataReader reader = cmd.ExecuteReader();

                    if (reader.Read())
                    {
                        fntxtbx.Text = reader["FirstName"].ToString();
                        lntxtbx.Text = reader["LastName"].ToString();
                        nictxtbx.Text = reader["NIC"].ToString();
                        dateTimePicker1.Text = reader["DateOfBirth"].ToString();

                        string Gender = reader["Gender"].ToString();
                        maleradiobtn.Checked = (Gender == "Male");
                        femaleradiobtn.Checked = (Gender == "Female");

                        addtxtbx.Text = reader["Address"].ToString();
                        mailtxtbx.Text = reader["Email"].ToString();
                        mobtxtbx.Text = reader["MobileNo"].ToString();
                        hometxtbx.Text = reader["HomeNo"].ToString();
                        pntxtbx.Text = reader["ParentName"].ToString();
                        pnictxtbx.Text = reader["ParentNIC"].ToString();
                        cntxtbx.Text = reader["ParentContactNo"].ToString();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error while Data retrieving: " + ex.Message);
            }
        }

        

        private void save()
        {
            int RegNo = int.Parse(regnocombox.Text);
            string FirstName = fntxtbx.Text;
            string LastName = lntxtbx.Text;
            string NIC = nictxtbx.Text;
            DateTime DateOfBirth = Convert.ToDateTime(dateTimePicker1.Text);
            string Gender;
            if (maleradiobtn.Checked)
            {
                Gender = "Male";
            }
            else
            {
                Gender = "Female";
            }
            string Address = addtxtbx.Text;
            string Email = mailtxtbx.Text;
            int MobileNo = int.Parse(mobtxtbx.Text);
            int HomeNo = int.Parse(hometxtbx.Text);
            string ParentName = pntxtbx.Text;
            string ParentNIC = pnictxtbx.Text;
            int ParentContactNo = int.Parse(cntxtbx.Text);



            string Query = "insert into StudentRegistration values ('" + RegNo + "','" + FirstName + "','" + LastName + "','" + NIC + "','" + DateOfBirth + "','" + Gender + "','" + Address + "','" + Email + "','" + MobileNo + "','" + HomeNo + "','" + ParentName + "','" + ParentNIC + "','" + ParentContactNo + "')";
            SqlConnection con = new SqlConnection(constring);
            SqlCommand cmd = new SqlCommand(Query, con);

            con.Open();
            cmd.ExecuteNonQuery();

            MessageBox.Show("Student details added successfully", "REGISTRATION", MessageBoxButtons.OK, MessageBoxIcon.Information);
            clrFun();
        }

        private void update() 
        {
            int RegNo = int.Parse(regnocombox.Text);
            string FirstName = fntxtbx.Text;
            string LastName = lntxtbx.Text;
            string NIC = nictxtbx.Text;
            DateTime DateOfBirth = Convert.ToDateTime(dateTimePicker1.Text);
            string Gender;
            if (maleradiobtn.Checked)
            {
                Gender = "Male";
            }
            else
            {
                Gender = "Female";
            }
            string Address = addtxtbx.Text;
            string Email = mailtxtbx.Text;
            int MobileNo = int.Parse(mobtxtbx.Text);
            int HomeNo = int.Parse(hometxtbx.Text);
            string ParentName = pntxtbx.Text;
            string ParentNIC = pnictxtbx.Text;
            int ParentContactNo = int.Parse(cntxtbx.Text);


            string Query = "UPDATE StudentRegistration SET FirstName='" + FirstName + "', LastName='" + LastName + "' , NIC='" + NIC + "' , DateOfBirth='" + DateOfBirth + "' , Gender='" + Gender + "' , Address='" + Address + "' , Email='" + Email + "' , MobileNo='" + MobileNo + "' , HomeNo='" + HomeNo + "' , ParentName='" + ParentName + "', ParentNIC='" + ParentNIC + "' , ParentContactNo='" + ParentContactNo + "' where RegNO='" + RegNo + "'";

            SqlConnection con = new SqlConnection(constring);
            SqlCommand cmd = new SqlCommand(Query, con);

            con.Open();
            cmd.ExecuteNonQuery() ;

            MessageBox.Show("Student details updated successfully", "REGISTRATION", MessageBoxButtons.OK, MessageBoxIcon.Information);
            clrFun();

        }

        private void clrFun()
        {
            fntxtbx.Clear();
            lntxtbx.Clear();
            nictxtbx.Clear();
            maleradiobtn.Checked = false;
            femaleradiobtn.Checked = false;
            addtxtbx.Clear();
            mailtxtbx.Clear();
            mobtxtbx.Clear();
            hometxtbx.Clear();
            pntxtbx.Clear();
            pnictxtbx.Clear();
            cntxtbx.Clear();
        }

        private void delete()
        {
            int RegNo = int.Parse(regnocombox.Text);

            if (MessageBox.Show("Are sure want to delete Student details", "REGISTRATION", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                string Query = "DELETE from StudentRegistration where RegNo = '" + RegNo + "'";
                SqlConnection con = new SqlConnection(constring);
                SqlCommand cmd = new SqlCommand(Query, con);

                con.Open();
                cmd.ExecuteNonQuery();

                MessageBox.Show("Student details deleted successfully", "REGISTRATION", MessageBoxButtons.OK, MessageBoxIcon.Information);

                clrFun();
            }

        }


        private void button1_Click(object sender, EventArgs e)
        {
            save();
        }

        private void updbtn_Click(object sender, EventArgs e)
        {
            update();
        }

        private void clrbtn_Click(object sender, EventArgs e)
        {
            clrFun();
        }

        private void delbtn_Click(object sender, EventArgs e)
        {
           delete();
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

        private void regnocombox_SelectedIndexChanged(object sender, EventArgs e)
        {
            if(regnocombox.SelectedItem != null)
            {
                int selectID = Convert.ToInt32(regnocombox.SelectedItem.ToString());
                LoadStudentDetails(selectID);
            }
        }

        private void button1_Click_1(object sender, EventArgs e)
        {
            this.Hide();
            Form2 Gridview = new Form2();
            Gridview.Show();
        }
    }
}
