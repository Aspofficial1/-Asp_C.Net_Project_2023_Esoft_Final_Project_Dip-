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
    public partial class FormAdminPassWord : Form
    {
        public FormAdminPassWord()
        {
            InitializeComponent();
        }
        SqlConnection con = new SqlConnection("Data Source=DESKTOP-J0M2Q6A\\SQLEXPRESS;Initial Catalog=nalandacollege;Integrated Security=True");
        private void pictureBox4_Click(object sender, EventArgs e)
        {
            txtusername.Clear();
            txtpassword.Clear();
            txtusername.Focus();
        }

        private void pictureBox3_Click(object sender, EventArgs e)
        {
            DialogResult d1 = MessageBox.Show("Do You Need Exit ? ", "Message", MessageBoxButtons.YesNo, MessageBoxIcon.Error);
            if (d1 == DialogResult.Yes)
            {
                Application.Exit();
            }
            else
                txtusername.Focus();
        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {

            if (txtusername.Text != "" && txtpassword.Text != "")
            {
                string UserName, PassWord;

                UserName = txtusername.Text;
                PassWord = txtpassword.Text;

                try
                {
                    string a1 = " SELECT * FROM  login WHERE UserName='" + txtusername.Text + "' And PassWord='" + txtpassword.Text + "' ";
                    SqlDataAdapter da = new SqlDataAdapter(a1, con);

                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    if (dt.Rows.Count > 0)
                    {
                        UserName = txtusername.Text;
                        PassWord = txtpassword.Text;

                        DialogResult d1 = MessageBox.Show("Login Successful", "Message", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        if (d1 == DialogResult.OK)
                        {
                            Formloading loading = new Formloading();
                            loading.Show();
                            this.Hide();
                        }
                    }
                    else
                    {
                        DialogResult d2 = MessageBox.Show("Login faile", "Login Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        if (d2 == DialogResult.OK)
                        {
                            txtusername.Clear();
                            txtpassword.Clear();
                            txtusername.Focus();
                        }

                    }

                }
                catch
                {
                    MessageBox.Show("Please Check The DataBass Is Connected", "DataBass is not open", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    DialogResult d1 = MessageBox.Show("For Fix The Problem Do you Need To Exit ? ", "DataBass is not open", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    if (d1 == DialogResult.OK)
                    {
                        Application.Exit();
                    }
                }
                finally
                {
                    con.Close();
                }
            }
            else
            {
                DialogResult d2 = MessageBox.Show(" Please Fill the Empty Textbox ", "Message", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void FormAdminPassWord_Load(object sender, EventArgs e)
        {
            panel8.Visible = true;
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            timer1.Enabled = true;
            progressBar1.Increment(1);
            if (progressBar1.Value == 20)
            {
                timer1.Enabled = false;
                panel8.Visible = false;
            }
        }

        private void pictureBox24_Click(object sender, EventArgs e)
        {
            panel8.Visible = false;
        }
    }
}
