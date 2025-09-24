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
    public partial class FormNewPassWordAndUSername : Form
    {
        public FormNewPassWordAndUSername()
        {
            InitializeComponent();
        }

        private void pictureBox3_Click(object sender, EventArgs e)
        {
            FormDashboard dashboard = new FormDashboard();
            dashboard.Show();
            this.Hide();
        }

        private void pictureBox5_Click(object sender, EventArgs e)
        {
            FormStudent student = new FormStudent();
            student.Show();
            this.Hide();
        }

        private void pictureBox6_Click(object sender, EventArgs e)
        {
            FormTacherDashboard teacherdahboard = new FormTacherDashboard();
            teacherdahboard.Show();
            this.Hide();
        }

        private void pictureBox4_Click(object sender, EventArgs e)
        {
            FormAdminDashboard admin = new FormAdminDashboard();
            admin.Show();
            this.Hide();
        }

        private void pictureBox7_Click(object sender, EventArgs e)
        {
            DialogResult d1 = MessageBox.Show("Do You Need  To Exit ? ", "Message", MessageBoxButtons.YesNo, MessageBoxIcon.Error);
            if (d1 == DialogResult.Yes)
            {
                Application.Exit();
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (txtusernameCN.Text != "" && txtpasswordCN.Text != "")
            {
                SqlConnection con = new SqlConnection("Data Source=DESKTOP-J0M2Q6A\\SQLEXPRESS;Initial Catalog=nalandacollege;Integrated Security=True");
                con.Open();
                SqlCommand cmdtochack = new SqlCommand("Select Convert(Varchar(10),UserName) from login where Convert(Varchar(10),UserName)='" + txtusernameCN.Text + "' ", con);
                string UserName = (string)cmdtochack.ExecuteScalar();
                con.Close();
                if (UserName == txtusernameCN.Text)
                {
                    DialogResult d2 = MessageBox.Show("This UserName Already Exist", "error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    if (d2 == DialogResult.OK)
                    {
                        txtusernameCN.Clear();
                        txtpasswordCN.Clear();
                    }
                }
                else
                {

                    con.Open();
                    SqlCommand cmd = new SqlCommand("INSERT INTO login VALUES (@UserName,@PassWord) ", con);
                    cmd.Parameters.AddWithValue("@UserName", txtusernameCN.Text);
                    cmd.Parameters.AddWithValue("@PassWord", txtpasswordCN.Text);
                    cmd.ExecuteNonQuery();
                    DialogResult d1 = MessageBox.Show("New UserName And PassWord Adding Successful", "Message", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    if (d1 == DialogResult.OK)
                    {
                        txtusernameCN.Clear();
                        txtpasswordCN.Clear();
                        txtusernameCN.Focus();
                    }
                    con.Close();
                }
            }
            else
            {
                DialogResult d2 = MessageBox.Show(" Please Fill the empty ", "Message", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (TxtUSernameUA.Text != "" && txtpasswotdUA.Text != "")
            {
                SqlConnection con = new SqlConnection("Data Source=DESKTOP-J0M2Q6A\\SQLEXPRESS;Initial Catalog=nalandacollege;Integrated Security=True");
                con.Open();
                SqlCommand cmd = new SqlCommand("UPDATE login SET PassWord=@PassWord WHERE UserName=@UserName", con);
                cmd.Parameters.AddWithValue("@UserName", TxtUSernameUA.Text);
                cmd.Parameters.AddWithValue("@PassWord", txtpasswotdUA.Text);
                cmd.ExecuteNonQuery();
                DialogResult d1 = MessageBox.Show("Your PassWord Update Successful", "Message", MessageBoxButtons.OK, MessageBoxIcon.Information);
                if (d1 == DialogResult.OK)
                {
                    TxtUSernameUA.Clear();
                    txtpasswotdUA.Clear();
                    TxtUSernameUA.Focus();
                }
                con.Close();
            }
            else
            {
                DialogResult d2 = MessageBox.Show(" Please Fill the empty Textbox ", "Message", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {
            // table
            SqlConnection conn = new SqlConnection("Data Source=DESKTOP-J0M2Q6A\\SQLEXPRESS;Initial Catalog=nalandacollege;Integrated Security=True");
            conn.Open();
            SqlDataAdapter sqlda = new SqlDataAdapter("SELECT * FROM login ", conn);
            DataTable dt = new DataTable();
            sqlda.Fill(dt);
            dataGridView1.DataSource = dt;
        }

        private void pictureBox12_Click(object sender, EventArgs e)
        {
            if (txtSeusername.Text != "")
            {
                SqlConnection conn = new SqlConnection("Data Source=DESKTOP-J0M2Q6A\\SQLEXPRESS;Initial Catalog=nalandacollege;Integrated Security=True");
                conn.Open();
                SqlCommand cmd = new SqlCommand("Select * from login where UserName=@UserName", conn);
                cmd.Parameters.AddWithValue("@UserName", txtSeusername.Text);
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);
                dataGridView1.DataSource = dt;
            }
            else
            {
                DialogResult d2 = MessageBox.Show(" Please Fill the UserName Textbox ", "Message", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void FormNewPassWordAndUSername_Load(object sender, EventArgs e)
        {
            txtusernameCN.Focus();
            panel8.Visible = true;
        }

        private void button3_Click(object sender, EventArgs e)
        {
            txtusernameCN.Clear();
            txtpasswordCN.Clear();
            txtusernameCN.Focus();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            TxtUSernameUA.Clear();
            txtpasswotdUA.Clear();
            TxtUSernameUA.Focus();
        }

        private void button5_Click(object sender, EventArgs e)
        {
            if (TxtUSernameUA.Text != "")
            {
                SqlConnection conn = new SqlConnection("Data Source=DESKTOP-J0M2Q6A\\SQLEXPRESS;Initial Catalog=nalandacollege;Integrated Security=True");
                conn.Open();
                SqlCommand cmd = new SqlCommand("Delete login where UserName=@UserName", conn);
                cmd.Parameters.AddWithValue("@UserName", TxtUSernameUA.Text);
                cmd.ExecuteNonQuery();
                conn.Close();
                MessageBox.Show("Delete the Account SuccessFul", "Message", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                DialogResult d2 = MessageBox.Show(" Please Fill the empty Textbox ", "Message", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void pictureBox24_Click(object sender, EventArgs e)
        {
            panel8.Visible = false;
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
    }
}
