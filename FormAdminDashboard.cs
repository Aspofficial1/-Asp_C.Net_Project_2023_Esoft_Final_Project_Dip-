using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace WindowsFormsApplication13
{
    public partial class FormAdminDashboard : Form
    {
        public FormAdminDashboard()
        {
            InitializeComponent();
        }

        private void pictureBox7_Click(object sender, EventArgs e)
        {
            DialogResult d1 = MessageBox.Show("Do You Need  To Exit ? ", "Message", MessageBoxButtons.YesNo, MessageBoxIcon.Error);
            if (d1 == DialogResult.Yes)
            {
                Application.Exit();
            }
        }

        private void pictureBox3_Click(object sender, EventArgs e)
        {
           
        }

        private void pictureBox5_Click(object sender, EventArgs e)
        {
            
        }

        private void pictureBox6_Click(object sender, EventArgs e)
        {
            
        }

        private void pictureBox3_Click_1(object sender, EventArgs e)
        {
            FormDashboard dashboard = new FormDashboard();
            dashboard.Show();
            this.Hide();
        }

        private void pictureBox5_Click_1(object sender, EventArgs e)
        {
            FormStudent student = new FormStudent();
            student.Show();
            this.Hide();
        }

        private void pictureBox6_Click_1(object sender, EventArgs e)
        {
            FormTacherDashboard teacherdahboard = new FormTacherDashboard();
            teacherdahboard.Show();
            this.Hide();
        }

        private void pictureBox21_Click(object sender, EventArgs e)
        {
            FormResgisterEmpolar empoler = new FormResgisterEmpolar();
            empoler.Show();
            this.Hide();
        }

        private void pictureBox7_Click_1(object sender, EventArgs e)
        {
            DialogResult d1 = MessageBox.Show("Do You Need  To Exit ? ", "Message", MessageBoxButtons.YesNo, MessageBoxIcon.Error);
            if (d1 == DialogResult.Yes)
            {
                Application.Exit();
            }
        }

        private void pictureBox4_Click(object sender, EventArgs e)
        {

        }

        private void pictureBox13_Click(object sender, EventArgs e)
        {
            FormNewPassWordAndUSername newaccount = new FormNewPassWordAndUSername();
            newaccount.Show();
            this.Hide();
        }

        private void radioButton1_CheckedChanged(object sender, EventArgs e)
        {
            
               
           
           
        }

        private void FormAdminDashboard_Load(object sender, EventArgs e)
        {
            panel3.Visible = true;
            panel9.Visible = true;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            
        }

        private void button2_Click(object sender, EventArgs e)
        {
            
        }

        private void button3_Click(object sender, EventArgs e)
        {
          
        }

        private void radioButton2_CheckedChanged(object sender, EventArgs e)
        {
            
        }

        private void button3_Click_1(object sender, EventArgs e)
        {
            
        }

        private void button6_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click_1(object sender, EventArgs e)
        {

        }

        private void radioButton1_CheckedChanged_1(object sender, EventArgs e)
        {
            panel5.Visible = true;
            panel7.Visible = false;
        }

        private void btnunlock_Click(object sender, EventArgs e)
        {
            if (txtuserN.Text != "" && txtpW.Text != "")
            {
                string username, password;

                username = txtuserN.Text;
                password = txtpW.Text;

                if (username == "abhishek" && password == "abhi123")
                {
                    DialogResult d1 = MessageBox.Show("Unlock Success", "Message", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    if (d1 == DialogResult.OK)
                    {
                        panel3.Visible = false;
                        pictureBox21.Visible = true;
                        label15.Visible = true;
                    }
                }
                else if (username != "abhishek" && password != "abhi123")
                {
                    DialogResult d1 = MessageBox.Show("Unlock UnSuccess Try Agine", "Message", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    if (d1 == DialogResult.OK)
                    {
                        txtuserN.Clear();
                        txtpW.Clear();
                        txtuserN.Focus();

                    }
                }
                else if (username != "abhishek")
                {
                    DialogResult d1 = MessageBox.Show("User Name is Incorrect", "Message", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    if (d1 == DialogResult.OK)
                    {
                        txtuserN.Clear();
                        txtuserN.Focus();

                    }
                }
                else if (password != "abhi123")
                {
                    DialogResult d1 = MessageBox.Show("PassWord is Incorrect", "Message", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    if (d1 == DialogResult.OK)
                    {
                        txtpW.Clear();
                        txtpW.Focus();

                    }
                }
            }
            else
            {
                MessageBox.Show(" Fill the Empty textboxs", "Message", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }

        }

        private void radioButton2_CheckedChanged_1(object sender, EventArgs e)
        {
            panel5.Visible = false;
            panel7.Visible = true;
        }

        private void btnuL_Click(object sender, EventArgs e)
        {
            if (txtusernameA.Text != "" && txtpasswordA.Text!="")
            {
                string Username, Password;

                Username = txtusernameA.Text;
                Password = txtpasswordA.Text;

                if (Username == "Nisal" && Password == "Nisal123")
                {
                    DialogResult d1 = MessageBox.Show("Unlock Success", "Message", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    if (d1 == DialogResult.OK)
                    {
                        panel3.Visible = false;
                        pictureBox21.Visible = true;
                        label15.Visible = true;
                    }
                }
                else if (Username != "Nisal" && Password != "Nisal123")
                {
                    DialogResult d1 = MessageBox.Show("Unlock UnSuccess Try Agine", "Message", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    if (d1 == DialogResult.OK)
                    {
                        txtusernameA.Clear();
                        txtpasswordA.Clear();
                        txtusernameA.Focus();

                    }
                }
                else if (Username != "Nisal")
                {
                    DialogResult d1 = MessageBox.Show("User Name is Incorrect", "Message", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    if (d1 == DialogResult.OK)
                    {
                        txtusernameA.Clear();
                        txtusernameA.Focus();

                    }
                }
                else if (Password != "Nisal123")
                {
                    DialogResult d1 = MessageBox.Show("PassWord is Incorrect", "Message", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    if (d1 == DialogResult.OK)
                    {
                        txtpasswordA.Clear();
                        txtpasswordA.Focus();

                    }
                }
            }
            else
            {
                MessageBox.Show(" Fill the Empty textboxs","Message" ,MessageBoxButtons.OK , MessageBoxIcon.Warning );
            }
        }

        private void panel8_Paint(object sender, PaintEventArgs e)
        {

        }

        private void button1_Click_2(object sender, EventArgs e)
        {
            txtuserN.Clear();
            txtpW.Clear();
            txtuserN.Focus();
        }

        private void button2_Click_1(object sender, EventArgs e)
        {
            txtusernameA.Clear();
            txtpasswordA.Clear();
            txtusernameA.Focus();
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            timer1.Enabled = true;
            progressBar1.Increment(1);
            if(progressBar1.Value == 20)
            {
                timer1.Enabled = false;
                panel9.Visible = false;
            }
        }

        private void pictureBox24_Click(object sender, EventArgs e)
        {
            panel9.Visible = false;
        }

        private void button3_Click_2(object sender, EventArgs e)
        {
            FormTacherDashboard teacherdahboard = new FormTacherDashboard();
            teacherdahboard.Show();
            this.Hide();
        }

        private void pictureBox18_Click(object sender, EventArgs e)
        {
            FormAdminAndEmplyeeList list = new FormAdminAndEmplyeeList();
            list.Show();
            this.Hide();
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}
