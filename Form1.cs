using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Data.Sql;
using System.Data.SqlClient;

namespace WindowsFormsApplication13
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }



        private void pictureBox3_Click(object sender, EventArgs e)
        {
            DialogResult d1 = MessageBox.Show("Do You Need Exit ? " , "Message" , MessageBoxButtons.YesNo , MessageBoxIcon.Error);
            if (d1 == DialogResult.Yes)
            {
                Application.Exit();
            }
            else
                txtusername.Focus();
        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {
            if (txtpassword.Text != "" && txtusername.Text != "")
            {
                string username, password;

                username = txtusername.Text;
                password = txtpassword.Text;

                if (username == "admin" && password == "123")
                {
                    DialogResult d2 = MessageBox.Show("Login Done", "Message", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    if (d2 == DialogResult.OK)
                    {
                        Formloading loading = new Formloading();
                        loading.Show();
                        this.Hide();
                    }
                }
                else if (username != "admin" && password != "123")
                {

                    DialogResult d3 = MessageBox.Show("Plese Enter The corrnt Values", "Error", MessageBoxButtons.RetryCancel, MessageBoxIcon.Error);
                    if (d3 == DialogResult.Retry)
                    {
                        txtpassword.Clear();
                        txtusername.Clear();
                        txtusername.Focus();
                    }
                    else
                        txtusername.Focus();
                }
                else if (username != "admin")
                {
                    DialogResult d4 = MessageBox.Show("UserName Is Not Incorrect", "User Name Error", MessageBoxButtons.RetryCancel, MessageBoxIcon.Error);
                    if (d4 == DialogResult.Retry)
                    {
                        txtusername.Clear();
                        txtusername.Focus();
                    }
                    else
                        txtusername.Focus();
                }
                else if (password != "123")
                {
                    DialogResult d5 = MessageBox.Show("PassWord Is Not Incorrect", "PassWord Error", MessageBoxButtons.RetryCancel, MessageBoxIcon.Error);
                    if (d5 == DialogResult.Retry)
                    {
                        txtpassword.Clear();
                        txtpassword.Focus();
                    }
                    else
                        txtpassword.Focus();
                }

            }
            else
            {
                DialogResult d2 = MessageBox.Show(" Please Fill the Empty Textbox ", "Message", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
           
        }

        private void pictureBox4_Click(object sender, EventArgs e)
        {
            txtusername.Clear();
            txtpassword.Clear();
            txtusername.Focus();
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            timer1.Enabled = true;
            progressBar1.Increment(1);
            if (progressBar1.Value ==20)
            {
                timer1.Enabled = false;
                panel8.Visible = false;
            }
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            panel8.Visible = true;
        }

        private void pictureBox24_Click(object sender, EventArgs e)
        {
            panel8.Visible = false;
        }
    }
}
