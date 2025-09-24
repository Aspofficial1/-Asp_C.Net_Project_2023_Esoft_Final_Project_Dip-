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
    public partial class formstudntlist : Form
    {
        public formstudntlist()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            SqlConnection conn = new SqlConnection("Data Source=DESKTOP-J0M2Q6A\\SQLEXPRESS;Initial Catalog=nalandacollege;Integrated Security=True");
            conn.Open();
            SqlDataAdapter sqlda = new SqlDataAdapter("SELECT * FROM StudentResgister6to11 ", conn);
            DataTable dt = new DataTable();
            sqlda.Fill(dt);
            btnartEE.DataSource = dt;
            label39.Text = " Grade Six To Nine Sinhala Medium (Student List)";
        }

        private void button2_Click(object sender, EventArgs e)
        {
            SqlConnection connE = new SqlConnection("Data Source=DESKTOP-J0M2Q6A\\SQLEXPRESS;Initial Catalog=nalandacollege;Integrated Security=True");
            connE.Open();
            SqlDataAdapter sqlda = new SqlDataAdapter("SELECT * FROM student6to11E ", connE);
            DataTable dt = new DataTable();
            sqlda.Fill(dt);
            btnartEE.DataSource = dt;
            label39.Text = " Grade Six To Nine English Medium (Student List)";
        }

        private void button3_Click(object sender, EventArgs e)
        {
            SqlConnection connbioS = new SqlConnection("Data Source=DESKTOP-J0M2Q6A\\SQLEXPRESS;Initial Catalog=nalandacollege;Integrated Security=True");
            connbioS.Open();
            SqlDataAdapter sqlda = new SqlDataAdapter("SELECT * FROM Student12and13bioSinhala ", connbioS);
            DataTable dt = new DataTable();
            sqlda.Fill(dt);
            btnartEE.DataSource = dt;
            label39.Text = " Grade twelve Bio Sinhala Medium (Student List)";
        }

        private void button4_Click(object sender, EventArgs e)
        {
            SqlConnection connbioS = new SqlConnection("Data Source=DESKTOP-J0M2Q6A\\SQLEXPRESS;Initial Catalog=nalandacollege;Integrated Security=True");
            connbioS.Open();
            SqlDataAdapter sqlda = new SqlDataAdapter("SELECT * FROM student12and13bioEnglish ", connbioS);
            DataTable dt = new DataTable();
            sqlda.Fill(dt);
            btnartEE.DataSource = dt;
            label39.Text = " Grade twelve Bio English Medium (Student List)";
        }

        private void button5_Click(object sender, EventArgs e)
        {
            SqlConnection connmatshs = new SqlConnection("Data Source=DESKTOP-J0M2Q6A\\SQLEXPRESS;Initial Catalog=nalandacollege;Integrated Security=True");
            connmatshs.Open();
            SqlDataAdapter sqlda = new SqlDataAdapter("SELECT * FROM Studentmaths12to13Sinhala ", connmatshs);
            DataTable dt = new DataTable();
            sqlda.Fill(dt);
            btnartEE.DataSource = dt;
            label39.Text = " Grade twelve Maths Sinhala Medium (Student List)";
        }

        private void button6_Click(object sender, EventArgs e)
        {
            SqlConnection connmatshE = new SqlConnection("Data Source=DESKTOP-J0M2Q6A\\SQLEXPRESS;Initial Catalog=nalandacollege;Integrated Security=True");
            connmatshE.Open();
            SqlDataAdapter sqlda = new SqlDataAdapter("SELECT * FROM StudentMaths12to13english ", connmatshE);
            DataTable dt = new DataTable();
            sqlda.Fill(dt);
            btnartEE.DataSource = dt;
            label39.Text = " Grade twelve Maths English Medium (Student List)";
        }

        private void button7_Click(object sender, EventArgs e)
        {
            SqlConnection connart = new SqlConnection("Data Source=DESKTOP-J0M2Q6A\\SQLEXPRESS;Initial Catalog=nalandacollege;Integrated Security=True");
            connart.Open();
            SqlDataAdapter sqlda = new SqlDataAdapter("SELECT * FROM StudentsArt12to13Sinhala ", connart);
            DataTable dt = new DataTable();
            sqlda.Fill(dt);
            btnartEE.DataSource = dt;
            label39.Text = " Grade twelve Art Sinhala Medium (Student List)";
        }

        private void button8_Click(object sender, EventArgs e)
        {
            SqlConnection connartE = new SqlConnection("Data Source=DESKTOP-J0M2Q6A\\SQLEXPRESS;Initial Catalog=nalandacollege;Integrated Security=True");
            connartE.Open();
            SqlDataAdapter sqlda = new SqlDataAdapter("SELECT * FROM StudentsArt12to13Englsih ", connartE);
            DataTable dt = new DataTable();
            sqlda.Fill(dt);
            btnartEE.DataSource = dt;
            label39.Text = " Grade twelve Art English Medium (Student List)";
        }

        private void button9_Click(object sender, EventArgs e)
        {
            SqlConnection conncmz = new SqlConnection("Data Source=DESKTOP-J0M2Q6A\\SQLEXPRESS;Initial Catalog=nalandacollege;Integrated Security=True");
            conncmz.Open();
            SqlDataAdapter sqlda = new SqlDataAdapter("SELECT * FROM Studentcommaerx12to13englsih ", conncmz);
            DataTable dt = new DataTable();
            sqlda.Fill(dt);
            btnartEE.DataSource = dt;
            label39.Text = " Grade twelve Commerce Sinhala Medium (Student List)";
        }

        private void button10_Click(object sender, EventArgs e)
        {
            SqlConnection conncmzE = new SqlConnection("Data Source=DESKTOP-J0M2Q6A\\SQLEXPRESS;Initial Catalog=nalandacollege;Integrated Security=True");
            conncmzE.Open();
            SqlDataAdapter sqlda = new SqlDataAdapter("SELECT * FROM StudentCommerz12to13Englsih ", conncmzE);
            DataTable dt = new DataTable();
            sqlda.Fill(dt);
            btnartEE.DataSource = dt;
            label39.Text = " Grade twelve Commerce English Medium (Student List)";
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
            FormAdminDashboard admindashboard = new FormAdminDashboard();
            admindashboard.Show();
            this.Hide();
        }

        private void panel5_Paint(object sender, PaintEventArgs e)
        {

        }

        private void pictureBox19_Click(object sender, EventArgs e)
        {
            FormStudent student = new FormStudent();
            student.Show();
            this.Hide();
        }

        private void panel28_Paint(object sender, PaintEventArgs e)
        {

        }

        private void radioButton2_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void radioButton1_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void btnsixS_Click(object sender, EventArgs e)
        {
            SqlConnection conn = new SqlConnection("Data Source=DESKTOP-J0M2Q6A\\SQLEXPRESS;Initial Catalog=nalandacollege;Integrated Security=True");
            conn.Open();
            SqlCommand cmd = new SqlCommand("Select * from StudentResgister6to11 where Reg_Number=@Reg_Number", conn);
            cmd.Parameters.AddWithValue("@Reg_Number", int.Parse(txtregnumber.Text));
            SqlDataAdapter da = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            da.Fill(dt);
            btnartEE.DataSource = dt;
            label39.Text = " Grade Six To Nine Sinhala Medium (Student List)";
            panel27.Visible = false;
            // claer
            txtregnumber.Clear();
            radioButton3.Checked = false;
            radioButton9.Checked = false;
            checkBox1.Checked = false;
            checkBox2.Checked = false;
            checkBox3.Checked = false;
            checkBox4.Checked = false;
            checkBox5.Checked = false;
            checkBox6.Checked = false;
        }

        private void button2_Click_1(object sender, EventArgs e)
        {
            //12 bio
            if (radioButton9.Checked == true && checkBox1.Checked == true && checkBox3.Checked == true)
            {
                btnBIOSS.Visible = true;
                btnsixS.Visible = false;
                btnsixE.Visible = false;
                btnBIOEE.Visible = false;
                btnmathsSS.Visible = false;
                btnartSS.Visible = false;
                btnartEEE.Visible = false;
                btncomzSS.Visible = false;
                btncomzEE.Visible = false;
                
            }
            else if (radioButton9.Checked == true && checkBox3.Checked == true && checkBox2.Checked == true)
            {
                btnBIOEE.Visible = true;
                btnBIOSS.Visible = false;
                btnsixS.Visible = false;
                btnsixE.Visible = false;
                btnmathsSS.Visible = false;
                btnmathsEE.Visible = false;
                btnartSS.Visible = false;
                btnartEEE.Visible = false;
                btncomzEE.Visible = false;
                btncomzSS.Visible = false;
                
            }
            // 12 maths 
            else if (radioButton9.Checked == true && checkBox1.Checked == true && checkBox4.Checked == true)
            {
                btnmathsSS.Visible = true;
                btnBIOEE.Visible = false;
                btnBIOSS.Visible = false;
                btnsixS.Visible = false;
                btnsixE.Visible = false;
                btnmathsEE.Visible = false;
                btnartSS.Visible = false;
                btnartEEE.Visible = false;
                btncomzSS.Visible = false;
                btncomzEE.Visible = false;
            }
            else if (radioButton9.Checked == true && checkBox4.Checked == true && checkBox2.Checked == true)
            {
                btnmathsEE.Visible = true;
                btnmathsSS.Visible = false;
                btnBIOEE.Visible = false;
                btnBIOSS.Visible = false;
                btnsixS.Visible = false;
                btnsixE.Visible = false;
                btnartSS.Visible = false;
                btnartEEE.Visible = false;
                btncomzSS.Visible = false;
                btncomzEE.Visible = false;
            }
            //art 
            else if (radioButton9.Checked == true && checkBox1.Checked == true && checkBox5.Checked == true)
            {
                btnartSS.Visible = true;
                btnmathsEE.Visible = false;
                btnmathsSS.Visible = false;
                btnBIOEE.Visible = false;
                btnBIOSS.Visible = false;
                btnsixS.Visible = false;
                btnsixE.Visible = false;
                btnartEEE.Visible = false;
                btncomzSS.Visible = false;
                btncomzEE.Visible = false;
            }
            else if (radioButton9.Checked == true && checkBox2.Checked == true && checkBox5.Checked == true)
            {
                btnartEEE.Visible = true;
                btnartSS.Visible = false;
                btnmathsEE.Visible = false;
                btnmathsSS.Visible = false;
                btnBIOEE.Visible = false;
                btnBIOSS.Visible = false;
                btnsixS.Visible = false;
                btnsixE.Visible = false;
                btncomzSS.Visible = false;
                btncomzEE.Visible = false;
            }
            // comz 
            else if (radioButton9.Checked == true && checkBox1.Checked == true && checkBox6.Checked == true)
            {
                btncomzSS.Visible = true;
                btnartEEE.Visible = false;
                btnartSS.Visible = false;
                btnmathsEE.Visible = false;
                btnmathsSS.Visible = false;
                btnBIOEE.Visible = false;
                btnBIOSS.Visible = false;
                btnsixS.Visible = false;
                btnsixE.Visible = false;
                btncomzEE.Visible = false;
            }
            else if (radioButton9.Checked == true && checkBox2.Checked == true && checkBox6.Checked == true)
            {
                btncomzEE.Visible = true;
                btncomzSS.Visible = false;
                btnartEEE.Visible = false;
                btnartSS.Visible = false;
                btnmathsEE.Visible = false;
                btnmathsSS.Visible = false;
                btnBIOEE.Visible = false;
                btnBIOSS.Visible = false;
                btnsixS.Visible = false;
                btnsixE.Visible = false;
            }
            //6
            else if (radioButton3.Checked == true && checkBox1.Checked == true)
            {
                btnsixS.Visible = true;
                btnsixE.Visible = false;
                btnBIOSS.Visible = false;
                btnBIOEE.Visible = false;
                btnmathsSS.Visible = false;
                btnmathsEE.Visible = false;
                btnartSS.Visible = false;
                btnartEEE.Visible = false;
                btncomzSS.Visible = false;
                btncomzEE.Visible = false;
            }
            else if (radioButton3.Checked == true && checkBox2.Checked == true)
            {
                btnsixS.Visible = false;
                btnBIOSS.Visible = false;
                btnsixE.Visible = true;
                btnBIOEE.Visible = false;
                btnmathsSS.Visible = false;
                btnmathsEE.Visible = false;
                btnartSS.Visible = false;
                btnartEEE.Visible = false;
                btncomzSS.Visible = false;
                btncomzEE.Visible = false;
            }
            
               
        }

        private void btnsixE_Click(object sender, EventArgs e)
        {
            SqlConnection conn = new SqlConnection("Data Source=DESKTOP-J0M2Q6A\\SQLEXPRESS;Initial Catalog=nalandacollege;Integrated Security=True");
            conn.Open();
            SqlCommand cmd = new SqlCommand("Select * from student6to11E where Reg_Number=@Reg_Number", conn);
            cmd.Parameters.AddWithValue("@Reg_Number", int.Parse(txtregnumber.Text));
            SqlDataAdapter da = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            da.Fill(dt);
            btnartEE.DataSource = dt;
            label39.Text = " Grade Six To Nine English Medium (Student List)"; 
            panel27.Visible = false;
            // claer
            txtregnumber.Clear();
            radioButton3.Checked = false;
            radioButton9.Checked = false;
            checkBox1.Checked = false;
            checkBox2.Checked = false;
            checkBox3.Checked = false;
            checkBox4.Checked = false;
            checkBox5.Checked = false;
            checkBox6.Checked = false;
        }

        private void btnBIOSS_Click(object sender, EventArgs e)
        {
            SqlConnection conn = new SqlConnection("Data Source=DESKTOP-J0M2Q6A\\SQLEXPRESS;Initial Catalog=nalandacollege;Integrated Security=True");
            conn.Open();
            SqlCommand cmd = new SqlCommand("Select * from Student12and13bioSinhala where Reg_Number=@Reg_Number", conn);
            cmd.Parameters.AddWithValue("@Reg_Number", int.Parse(txtregnumber.Text));
            SqlDataAdapter da = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            da.Fill(dt);
            btnartEE.DataSource = dt;
            label39.Text = " Grade twelve Bio Sinhala Medium (Student List)";
            panel27.Visible = false;
            // claer
            txtregnumber.Clear();
            radioButton3.Checked = false;
            radioButton9.Checked = false;
            checkBox1.Checked = false;
            checkBox2.Checked = false;
            checkBox3.Checked = false;
            checkBox4.Checked = false;
            checkBox5.Checked = false;
            checkBox6.Checked = false;
        }

        private void btnBIOEE_Click(object sender, EventArgs e)
        {
            SqlConnection conn = new SqlConnection("Data Source=DESKTOP-J0M2Q6A\\SQLEXPRESS;Initial Catalog=nalandacollege;Integrated Security=True");
            conn.Open();
            SqlCommand cmd = new SqlCommand("Select * from student12and13bioEnglish where Reg_Number=@Reg_Number", conn);
            cmd.Parameters.AddWithValue("@Reg_Number", int.Parse(txtregnumber.Text));
            SqlDataAdapter da = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            da.Fill(dt);
            btnartEE.DataSource = dt;
            label39.Text = " Grade twelve Bio English Medium (Student List)";
            panel27.Visible = false;
            // claer
            txtregnumber.Clear();
            radioButton3.Checked = false;
            radioButton9.Checked = false;
            checkBox1.Checked = false;
            checkBox2.Checked = false;
            checkBox3.Checked = false;
            checkBox4.Checked = false;
            checkBox5.Checked = false;
            checkBox6.Checked = false;
        }

        private void btnNQS_Click(object sender, EventArgs e)
        {
            panel27.Visible = true;
        }

        private void btnmathsSS_Click(object sender, EventArgs e)
        {
            SqlConnection conn = new SqlConnection("Data Source=DESKTOP-J0M2Q6A\\SQLEXPRESS;Initial Catalog=nalandacollege;Integrated Security=True");
            conn.Open();
            SqlCommand cmd = new SqlCommand("Select * from Studentmaths12to13Sinhala where Reg_Number=@Reg_Number", conn);
            cmd.Parameters.AddWithValue("@Reg_Number", int.Parse(txtregnumber.Text));
            SqlDataAdapter da = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            da.Fill(dt);
            btnartEE.DataSource = dt;
            label39.Text = " Grade twelve Maths Sinhala Medium (Student List)";
            panel27.Visible = false;
            // claer
            txtregnumber.Clear();
            radioButton3.Checked = false;
            radioButton9.Checked = false;
            checkBox1.Checked = false;
            checkBox2.Checked = false;
            checkBox3.Checked = false;
            checkBox4.Checked = false;
            checkBox5.Checked = false;
            checkBox6.Checked = false;
        }

        private void btnmathsEE_Click(object sender, EventArgs e)
        {
            SqlConnection conn = new SqlConnection("Data Source=DESKTOP-J0M2Q6A\\SQLEXPRESS;Initial Catalog=nalandacollege;Integrated Security=True");
            conn.Open();
            SqlCommand cmd = new SqlCommand("Select * from StudentMaths12to13english where Reg_Number=@Reg_Number", conn);
            cmd.Parameters.AddWithValue("@Reg_Number", int.Parse(txtregnumber.Text));
            SqlDataAdapter da = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            da.Fill(dt);
            btnartEE.DataSource = dt;
            label39.Text = " Grade twelve Maths English Medium (Student List)";
            panel27.Visible = false;
            // claer
            txtregnumber.Clear();
            radioButton3.Checked = false;
            radioButton9.Checked = false;
            checkBox1.Checked = false;
            checkBox2.Checked = false;
            checkBox3.Checked = false;
            checkBox4.Checked = false;
            checkBox5.Checked = false;
            checkBox6.Checked = false;
        }

        private void btnartSS_Click(object sender, EventArgs e)
        {
            SqlConnection conn = new SqlConnection("Data Source=DESKTOP-J0M2Q6A\\SQLEXPRESS;Initial Catalog=nalandacollege;Integrated Security=True");
            conn.Open();
            SqlCommand cmd = new SqlCommand("Select * from StudentsArt12to13Sinhala where Reg_Number=@Reg_Number", conn);
            cmd.Parameters.AddWithValue("@Reg_Number", int.Parse(txtregnumber.Text));
            SqlDataAdapter da = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            da.Fill(dt);
            btnartEE.DataSource = dt;
            label39.Text = " Grade twelve Art Sinhala Medium (Student List)";
            panel27.Visible = false;
            // claer
            txtregnumber.Clear();
            radioButton3.Checked = false;
            radioButton9.Checked = false;
            checkBox1.Checked = false;
            checkBox2.Checked = false;
            checkBox3.Checked = false;
            checkBox4.Checked = false;
            checkBox5.Checked = false;
            checkBox6.Checked = false;
        }

        private void btnartEEE_Click(object sender, EventArgs e)
        {
            SqlConnection conn = new SqlConnection("Data Source=DESKTOP-J0M2Q6A\\SQLEXPRESS;Initial Catalog=nalandacollege;Integrated Security=True");
            conn.Open();
            SqlCommand cmd = new SqlCommand("Select * from StudentsArt12to13Englsih where Reg_Number=@Reg_Number", conn);
            cmd.Parameters.AddWithValue("@Reg_Number", int.Parse(txtregnumber.Text));
            SqlDataAdapter da = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            da.Fill(dt);
            btnartEE.DataSource = dt;
            label39.Text = " Grade twelve Art English Medium (Student List)";
            panel27.Visible = false;
            // claer
            txtregnumber.Clear();
            radioButton3.Checked = false;
            radioButton9.Checked = false;
            checkBox1.Checked = false;
            checkBox2.Checked = false;
            checkBox3.Checked = false;
            checkBox4.Checked = false;
            checkBox5.Checked = false;
            checkBox6.Checked = false;
        }

        private void button2_Click_2(object sender, EventArgs e)
        {
            // claer
            txtregnumber.Clear();
            radioButton3.Checked = false;
            radioButton9.Checked = false;
            checkBox1.Checked = false;
            checkBox2.Checked = false;
            checkBox3.Checked = false;
            checkBox4.Checked = false;
            checkBox5.Checked = false;
            checkBox6.Checked = false;
        }

        private void pictureBox12_Click(object sender, EventArgs e)
        {
            panel27.Visible = false;
        }

        private void btncomzSS_Click(object sender, EventArgs e)
        {
            SqlConnection conn = new SqlConnection("Data Source=DESKTOP-J0M2Q6A\\SQLEXPRESS;Initial Catalog=nalandacollege;Integrated Security=True");
            conn.Open();
            SqlCommand cmd = new SqlCommand("Select * from Studentcommaerx12to13englsih where Reg_Number=@Reg_Number", conn);
            cmd.Parameters.AddWithValue("@Reg_Number", int.Parse(txtregnumber.Text));
            SqlDataAdapter da = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            da.Fill(dt);
            btnartEE.DataSource = dt;
            label39.Text = " Grade twelve Commerce Sinhala Medium (Student List)";
            panel27.Visible = false;
            // claer
            txtregnumber.Clear();
            radioButton3.Checked = false;
            radioButton9.Checked = false;
            checkBox1.Checked = false;
            checkBox2.Checked = false;
            checkBox3.Checked = false;
            checkBox4.Checked = false;
            checkBox5.Checked = false;
            checkBox6.Checked = false;
        }

        private void btncomzEE_Click(object sender, EventArgs e)
        {
            SqlConnection conn = new SqlConnection("Data Source=DESKTOP-J0M2Q6A\\SQLEXPRESS;Initial Catalog=nalandacollege;Integrated Security=True");
            conn.Open();
            SqlCommand cmd = new SqlCommand("Select * from StudentCommerz12to13Englsih where Reg_Number=@Reg_Number", conn);
            cmd.Parameters.AddWithValue("@Reg_Number", int.Parse(txtregnumber.Text));
            SqlDataAdapter da = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            da.Fill(dt);
            btnartEE.DataSource = dt;
            label39.Text = " Grade twelve Commerce Sinhala Medium (Student List)";
            panel27.Visible = false;
            // claer
            txtregnumber.Clear();
            radioButton3.Checked = false;
            radioButton9.Checked = false;
            checkBox1.Checked = false;
            checkBox2.Checked = false;
            checkBox3.Checked = false;
            checkBox4.Checked = false;
            checkBox5.Checked = false;
            checkBox6.Checked = false;
        }

        private void radioButton3_CheckedChanged(object sender, EventArgs e)
        {

        }
    }
}
