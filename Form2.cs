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
    public partial class Form2 : Form
    {
        public Form2()
        {
            InitializeComponent();
        }
        string n1, n2, ans;
        private void radioButton1_CheckedChanged(object sender, EventArgs e)
        {
           
        }

        private void radioButton2_CheckedChanged(object sender, EventArgs e)
        {
           
        }

        private void pictureBox19_Click(object sender, EventArgs e)
        {
            FormAttndaceDashBoard dashboardAtt = new FormAttndaceDashBoard();
            dashboardAtt.Show();
            this.Hide();
        }

        private void label11_Click(object sender, EventArgs e)
        {

        }

        private void textBox4_TextChanged(object sender, EventArgs e)
        {

        }

        private void radioButton1_CheckedChanged_1(object sender, EventArgs e)
        {
            txtDD1.Text = "/";
        }

        private void radioButton2_CheckedChanged_1(object sender, EventArgs e)
        {
            txtDD1.Text = "0";
        }

        private void label14_Click(object sender, EventArgs e)
        {

        }

        private void label15_Click(object sender, EventArgs e)
        {

        }

        private void textBox6_TextChanged(object sender, EventArgs e)
        {

        }

        private void radioButton4_CheckedChanged(object sender, EventArgs e)
        {
            txtD2.Text = "/";
        }

        private void radioButton3_CheckedChanged(object sender, EventArgs e)
        {
            txtD2.Text = "0";
        }

        private void radioButton5_CheckedChanged(object sender, EventArgs e)
        {
            txtD3.Text = "0";
        }

        private void radioButton6_CheckedChanged(object sender, EventArgs e)
        {
            txtD3.Text = "/";
        }

        private void textBox7_TextChanged(object sender, EventArgs e)
        {

        }

        private void label16_Click(object sender, EventArgs e)
        {

        }

        private void label17_Click(object sender, EventArgs e)
        {

        }

        private void radioButton7_CheckedChanged(object sender, EventArgs e)
        {
            txtD4.Text = "0";
        }

        private void radioButton8_CheckedChanged(object sender, EventArgs e)
        {
            txtD4.Text = "/";
        }

        private void textBox8_TextChanged(object sender, EventArgs e)
        {

        }

        private void radioButton10_CheckedChanged(object sender, EventArgs e)
        {
            txtD5.Text = "/";
        }

        private void radioButton12_CheckedChanged(object sender, EventArgs e)
        {
            txtD6.Text = "/";
        }

        private void radioButton14_CheckedChanged(object sender, EventArgs e)
        {
            txtD7.Text = "/";
        }

        private void radioButton16_CheckedChanged(object sender, EventArgs e)
        {
            txtD8.Text = "/";
        }

        private void radioButton18_CheckedChanged(object sender, EventArgs e)
        {
            txtD9.Text = "/";
        }

        private void radioButton20_CheckedChanged(object sender, EventArgs e)
        {
            txtD10.Text = "/";
        }

        private void radioButton22_CheckedChanged(object sender, EventArgs e)
        {
            txtD11.Text = "/";
        }

        private void radioButton24_CheckedChanged(object sender, EventArgs e)
        {
            txtD12.Text = "/";
        }

        private void radioButton26_CheckedChanged(object sender, EventArgs e)
        {
            txtD13.Text = "/";
        }

        private void radioButton28_CheckedChanged(object sender, EventArgs e)
        {
            txtD14.Text = "/";
        }

        private void radioButton56_CheckedChanged(object sender, EventArgs e)
        {
            txtD15.Text = "/";
        }

        private void radioButton54_CheckedChanged(object sender, EventArgs e)
        {
            txtD16.Text = "/";
        }

        private void radioButton52_CheckedChanged(object sender, EventArgs e)
        {
            txtD17.Text = "/";
        }

        private void radioButton50_CheckedChanged(object sender, EventArgs e)
        {
            txtD18.Text = "/";
        }

        private void radioButton48_CheckedChanged(object sender, EventArgs e)
        {
            txtD19.Text = "/";
        }

        private void radioButton46_CheckedChanged(object sender, EventArgs e)
        {
            txtD20.Text = "/";
        }

        private void radioButton44_CheckedChanged(object sender, EventArgs e)
        {
            txtD21.Text = "/";
        }

        private void radioButton42_CheckedChanged(object sender, EventArgs e)
        {
            txtD22.Text = "/";
        }

        private void radioButton40_CheckedChanged(object sender, EventArgs e)
        {
            txtD23.Text = "/";
        }

        private void radioButton38_CheckedChanged(object sender, EventArgs e)
        {
            txtD24.Text = "/";
        }

        private void radioButton36_CheckedChanged(object sender, EventArgs e)
        {
            txtD25.Text = "/";
        }

        private void radioButton34_CheckedChanged(object sender, EventArgs e)
        {
            txtD26.Text = "/";
        }

        private void radioButton32_CheckedChanged(object sender, EventArgs e)
        {
            txtD27.Text = "/";
        }

        private void radioButton30_CheckedChanged(object sender, EventArgs e)
        {
            txtD28.Text = "/";
        }

        private void radioButton58_CheckedChanged(object sender, EventArgs e)
        {
            txtD29.Text = "/";
        }

        private void radioButton60_CheckedChanged(object sender, EventArgs e)
        {
            txtD30.Text = "/";
        }

        private void radioButton62_CheckedChanged(object sender, EventArgs e)
        {
            txtD31.Text = "/";
        }

        private void radioButton9_CheckedChanged(object sender, EventArgs e)
        {
            txtD5.Text = "0";
        }

        private void radioButton11_CheckedChanged(object sender, EventArgs e)
        {
            txtD6.Text = "0";
        }

        private void radioButton13_CheckedChanged(object sender, EventArgs e)
        {
            txtD7.Text = "0";
        }

        private void radioButton15_CheckedChanged(object sender, EventArgs e)
        {
            txtD8.Text = "0";
        }

        private void radioButton17_CheckedChanged(object sender, EventArgs e)
        {
            txtD9.Text = "0";
        }

        private void radioButton19_CheckedChanged(object sender, EventArgs e)
        {
            txtD10.Text = "0";
        }

        private void radioButton21_CheckedChanged(object sender, EventArgs e)
        {
            txtD11.Text = "0";
        }

        private void radioButton23_CheckedChanged(object sender, EventArgs e)
        {
            txtD12.Text = "0";
        }

        private void radioButton25_CheckedChanged(object sender, EventArgs e)
        {
            txtD13.Text = "0";
        }

        private void radioButton27_CheckedChanged(object sender, EventArgs e)
        {
            txtD14.Text = "0";
        }

        private void radioButton55_CheckedChanged(object sender, EventArgs e)
        {
            txtD15.Text = "0";
        }

        private void radioButton53_CheckedChanged(object sender, EventArgs e)
        {
            txtD16.Text = "0";
        }

        private void radioButton51_CheckedChanged(object sender, EventArgs e)
        {
            txtD17.Text = "0";
        }

        private void radioButton49_CheckedChanged(object sender, EventArgs e)
        {
            txtD18.Text = "0";
        }

        private void radioButton47_CheckedChanged(object sender, EventArgs e)
        {
            txtD19.Text = "0";
        }

        private void radioButton45_CheckedChanged(object sender, EventArgs e)
        {
            txtD20.Text = "0";
        }

        private void radioButton43_CheckedChanged(object sender, EventArgs e)
        {
            txtD21.Text = "0";
        }

        private void radioButton41_CheckedChanged(object sender, EventArgs e)
        {
            txtD22.Text = "0";
        }

        private void radioButton39_CheckedChanged(object sender, EventArgs e)
        {
            txtD23.Text = "0";
        }

        private void radioButton37_CheckedChanged(object sender, EventArgs e)
        {
            txtD24.Text = "0";
        }

        private void radioButton35_CheckedChanged(object sender, EventArgs e)
        {
            txtD25.Text = "0";
        }

        private void radioButton33_CheckedChanged(object sender, EventArgs e)
        {
            txtD26.Text = "0";
        }

        private void radioButton31_CheckedChanged(object sender, EventArgs e)
        {
            txtD27.Text = "0";
        }

        private void radioButton29_CheckedChanged(object sender, EventArgs e)
        {
            txtD28.Text = "0";
        }

        private void radioButton57_CheckedChanged(object sender, EventArgs e)
        {
            txtD29.Text = "0";
        }

        private void radioButton59_CheckedChanged(object sender, EventArgs e)
        {
            txtD30.Text = "0";
        }

        private void radioButton61_CheckedChanged(object sender, EventArgs e)
        {
            txtD31.Text = "0";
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
            FormStudent studnetdashboard = new FormStudent();
            studnetdashboard.Show();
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

        private void comboBoxgrade_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (comboBoxgrade.Text == "Grade 12")
            {
                comboBoxclass.Visible = true;
            }
            else if (comboBoxgrade.Text == "Grade 13")
            {
                comboBoxclass.Visible = true;
            }
            else if (comboBoxgrade.Text == "Grade 10")
            {
                comboBoxclass.Visible = false;
                comboBoxclass.Text = " ";
            }
            else if (comboBoxgrade.Text == "Grade 9")
            {
                comboBoxclass.Visible = false;
                comboBoxclass.Text = " ";
            }
            else if (comboBoxgrade.Text == "Grade 8")
            {
                comboBoxclass.Visible = false;
                comboBoxclass.Text = " ";
            }
            else if (comboBoxgrade.Text == "Grade 7")
            {
                comboBoxclass.Visible = false;
                comboBoxclass.Text = " ";
            }
            else if (comboBoxgrade.Text == "Grade 6")
            {
                comboBoxclass.Visible = false;
                comboBoxclass.Text = " ";
            }
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {
           
        }

        private void btnviwe_Click(object sender, EventArgs e)
        {
            n1 = comboBoxgrade.Text;
            n2 = comboBoxclass.Text;
            ans = n1 + n2;
            txtclass.Text = ans.ToString();
        }

        private void combomonth_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (combomonth.Text == "January")
            {
                //29
                label43.Visible = true;
                txtD29.Visible = true;
                radioButton58.Visible = true;
                radioButton57.Visible = true;
                //30
                label44.Visible = true;
                txtD30.Visible = true;
                radioButton60.Visible = true;
                radioButton59.Visible = true;
                //31
                label46.Visible = true;
                txtD31.Visible = true;
                radioButton62.Visible = true;
                radioButton61.Visible = true;
            }
            else if (combomonth.Text == "February")
            {
                //29
                label43.Visible = false;
                txtD29.Visible = false;
                radioButton58.Visible = false;
                radioButton57.Visible = false;
                //30
                label44.Visible = false;
                txtD30.Visible = false;
                radioButton60.Visible = false;
                radioButton59.Visible = false;
                //31
                label46.Visible = false;
                txtD31.Visible = false;
                radioButton62.Visible = false;
                radioButton61.Visible = false;
            }
            else if (combomonth.Text == "March")
            {
                //29
                label43.Visible = true;
                txtD29.Visible = true;
                radioButton58.Visible = true;
                radioButton57.Visible = true;
                //30
                label44.Visible = true;
                txtD30.Visible = true;
                radioButton60.Visible = true;
                radioButton59.Visible = true;
                //31
                label46.Visible = true;
                txtD31.Visible = true;
                radioButton62.Visible = true;
                radioButton61.Visible = true;
            }
            else if (combomonth.Text == "April")
            {
                //29
                label43.Visible = true;
                txtD29.Visible = true;
                radioButton58.Visible = true;
                radioButton57.Visible = true;
                //30
                label44.Visible = true;
                txtD30.Visible = true;
                radioButton60.Visible = true;
                radioButton59.Visible = true;
                //31
                label46.Visible = false;
                txtD31.Visible = false;
                radioButton62.Visible = false;
                radioButton61.Visible = false;

            }
            else if (combomonth.Text == "May")
            {
                //29
                label43.Visible = true;
                txtD29.Visible = true;
                radioButton58.Visible = true;
                radioButton57.Visible = true;
                //30
                label44.Visible = true;
                txtD30.Visible = true;
                radioButton60.Visible = true;
                radioButton59.Visible = true;
                //31
                label46.Visible = true;
                txtD31.Visible = true;
                radioButton62.Visible = true;
                radioButton61.Visible = true;
            }
            else if (combomonth.Text == "June")
            {
                //29
                label43.Visible = true;
                txtD29.Visible = true;
                radioButton58.Visible = true;
                radioButton57.Visible = true;
                //30
                label44.Visible = true;
                txtD30.Visible = true;
                radioButton60.Visible = true;
                radioButton59.Visible = true;
                //31
                label46.Visible = false;
                txtD31.Visible = false;
                radioButton62.Visible = false;
                radioButton61.Visible = false;
            }
            else if (combomonth.Text == "July")
            {
                //29
                label43.Visible = true;
                txtD29.Visible = true;
                radioButton58.Visible = true;
                radioButton57.Visible = true;
                //30
                label44.Visible = true;
                txtD30.Visible = true;
                radioButton60.Visible = true;
                radioButton59.Visible = true;
                //31
                label46.Visible = true;
                txtD31.Visible = true;
                radioButton62.Visible = true;
                radioButton61.Visible = true;
            }
            else if (combomonth.Text == "August")
            {
                //29
                label43.Visible = true;
                txtD29.Visible = true;
                radioButton58.Visible = true;
                radioButton57.Visible = true;
                //30
                label44.Visible = true;
                txtD30.Visible = true;
                radioButton60.Visible = true;
                radioButton59.Visible = true;
                //31
                label46.Visible = true;
                txtD31.Visible = true;
                radioButton62.Visible = true;
                radioButton61.Visible = true;
            }
            else if (combomonth.Text == "September")
            {
                //29
                label43.Visible = true;
                txtD29.Visible = true;
                radioButton58.Visible = true;
                radioButton57.Visible = true;
                //30
                label44.Visible = true;
                txtD30.Visible = true;
                radioButton60.Visible = true;
                radioButton59.Visible = true;
                //31
                label46.Visible = false;
                txtD31.Visible = false;
                radioButton62.Visible = false;
                radioButton61.Visible = false;
            }
            else if (combomonth.Text == "October")
            {
                //29
                label43.Visible = true;
                txtD29.Visible = true;
                radioButton58.Visible = true;
                radioButton57.Visible = true;
                //30
                label44.Visible = true;
                txtD30.Visible = true;
                radioButton60.Visible = true;
                radioButton59.Visible = true;
                //31
                label46.Visible = true;
                txtD31.Visible = true;
                radioButton62.Visible = true;
                radioButton61.Visible = true;
            }
            else if (combomonth.Text == "November")
            {
                //29
                label43.Visible = true;
                txtD29.Visible = true;
                radioButton58.Visible = true;
                radioButton57.Visible = true;
                //30
                label44.Visible = true;
                txtD30.Visible = true;
                radioButton60.Visible = true;
                radioButton59.Visible = true;
                //31
                label46.Visible = false;
                txtD31.Visible = false;
                radioButton62.Visible = false;
                radioButton61.Visible = false;
            }
            else if (combomonth.Text == "December")
            {
                //29
                label43.Visible = true;
                txtD29.Visible = true;
                radioButton58.Visible = true;
                radioButton57.Visible = true;
                //30
                label44.Visible = true;
                txtD30.Visible = true;
                radioButton60.Visible = true;
                radioButton59.Visible = true;
                //31
                label46.Visible = true;
                txtD31.Visible = true;
                radioButton62.Visible = true;
                radioButton61.Visible = true;
            }
        }

        private void Form2_Load(object sender, EventArgs e)
        {
            comboBoxclass.Focus();

            // table
            SqlConnection conn = new SqlConnection("Data Source=DESKTOP-J0M2Q6A\\SQLEXPRESS;Initial Catalog=nalandacollege;Integrated Security=True");
            conn.Open();
            SqlDataAdapter sqlda = new SqlDataAdapter("SELECT * FROM daybydayAtt ", conn);
            DataTable dt = new DataTable();
            sqlda.Fill(dt);
            dataGridView1.DataSource = dt;
        }

        private void pictureBox8_Click(object sender, EventArgs e)
        {
            if (txtclass.Text != "" && txtregnumber.Text != "" && txtfullname.Text != "" && txtyear.Text != "" & comboterm.Text != "" && combomonth.Text != "")
            {
                SqlConnection con = new SqlConnection("Data Source=DESKTOP-J0M2Q6A\\SQLEXPRESS;Initial Catalog=nalandacollege;Integrated Security=True");
                con.Open();
                SqlCommand cmd = new SqlCommand("INSERT INTO daybydayAtt VALUES (@Class ,@Reg_Number , @Full_Name ,@Year ,@Term , @Month ,@Day1 , @Day2 , @Day3 , @Day4 ,@Day5 ,@Day6 ,@Day7 , @Day8 , @Day9 , @Day10 , @Day11 , @Day12  , @Day13 , @Day14 , @Day15 , @Day16 , @Day17 , @Day18 , @Day19 , @Day20 , @Day21 , @Day22 , @Day23 , @Day24 , @Day25 , @Day26 , @Day27 , @Day28 , @Day29 ,@Day30 ,@Day31 ) ", con);
                cmd.Parameters.AddWithValue("@Class", txtclass.Text);
                cmd.Parameters.AddWithValue("@Reg_Number", int.Parse(txtregnumber.Text));
                cmd.Parameters.AddWithValue("@Full_Name", txtfullname.Text);
                cmd.Parameters.AddWithValue("@Year", txtyear.Text);
                cmd.Parameters.AddWithValue("@Term", comboterm.Text);
                cmd.Parameters.AddWithValue("@Month", combomonth.Text);

                cmd.Parameters.AddWithValue("@Day1", txtDD1.Text);
                cmd.Parameters.AddWithValue("@Day2", txtD2.Text);
                cmd.Parameters.AddWithValue("@Day3", txtD3.Text);
                cmd.Parameters.AddWithValue("@Day4", txtD4.Text);
                cmd.Parameters.AddWithValue("@Day5", txtD5.Text);
                cmd.Parameters.AddWithValue("@Day6", txtD6.Text);
                cmd.Parameters.AddWithValue("@Day7", txtD7.Text);
                cmd.Parameters.AddWithValue("@Day8", txtD8.Text);
                cmd.Parameters.AddWithValue("@Day9", txtD9.Text);
                cmd.Parameters.AddWithValue("@Day10", txtD10.Text);

                cmd.Parameters.AddWithValue("@Day11", txtD11.Text);
                cmd.Parameters.AddWithValue("@Day12", txtD12.Text);
                cmd.Parameters.AddWithValue("@Day13", txtD13.Text);
                cmd.Parameters.AddWithValue("@Day14", txtD14.Text);
                cmd.Parameters.AddWithValue("@Day15", txtD15.Text);
                cmd.Parameters.AddWithValue("@Day16", txtD16.Text);
                cmd.Parameters.AddWithValue("@Day17", txtD17.Text);
                cmd.Parameters.AddWithValue("@Day18", txtD18.Text);
                cmd.Parameters.AddWithValue("@Day19", txtD19.Text);
                cmd.Parameters.AddWithValue("@Day20", txtD20.Text);

                cmd.Parameters.AddWithValue("@Day21", txtD21.Text);
                cmd.Parameters.AddWithValue("@Day22", txtD22.Text);
                cmd.Parameters.AddWithValue("@Day23", txtD23.Text);
                cmd.Parameters.AddWithValue("@Day24", txtD24.Text);
                cmd.Parameters.AddWithValue("@Day25", txtD25.Text);
                cmd.Parameters.AddWithValue("@Day26", txtD26.Text);
                cmd.Parameters.AddWithValue("@Day27", txtD27.Text);
                cmd.Parameters.AddWithValue("@Day28", txtD28.Text);
                cmd.Parameters.AddWithValue("@Day29", txtD29.Text);
                cmd.Parameters.AddWithValue("@Day30", txtD30.Text);

                cmd.Parameters.AddWithValue("@Day31", txtD30.Text);
                cmd.ExecuteNonQuery();
                DialogResult d1 = MessageBox.Show("Student Date Adding SuccessFul", "Message", MessageBoxButtons.OK, MessageBoxIcon.Information);
                if (d1 == DialogResult.OK)
                {
                    txtclass.Clear();
                    txtregnumber.Clear();
                    txtfullname.Clear();
                    txtyear.Clear();
                    comboterm.Text = "  ";
                    combomonth.Text = " ";

                    txtDD1.Clear();
                    txtD2.Clear();
                    txtD3.Clear();
                    txtD4.Clear();
                    txtD5.Clear();
                    txtD6.Clear();
                    txtD7.Clear();
                    txtD8.Clear();
                    txtD9.Clear();
                    txtD10.Clear();
                    comboBoxgrade.Text = " ";
                    txtD11.Clear();
                    txtD12.Clear();
                    txtD13.Clear();
                    txtD14.Clear();
                    txtD15.Clear();
                    txtD16.Clear();
                    txtD17.Clear();
                    txtD18.Clear();
                    txtD19.Clear();
                    txtD20.Clear();
                    comboBoxclass.Text = "  ";
                    txtD21.Clear();
                    txtD22.Clear();
                    txtD23.Clear();
                    txtD24.Clear();
                    txtD25.Clear();
                    txtD26.Clear();
                    txtD27.Clear();
                    txtD28.Clear();
                    txtD29.Clear();
                    txtD30.Clear();

                    txtD30.Clear();

                    comboBoxgrade.Focus();

                }
            }
            else
            {
                DialogResult d2 = MessageBox.Show(" Please Fill the Empty Textbox ", "Message", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
          
        }

        private void pictureBox11_Click(object sender, EventArgs e)
        {
            txtclass.Clear();
            txtregnumber.Clear();
            txtyear.Clear();
            comboterm.Text = "  ";
            combomonth.Text = " ";

            txtDD1.Clear();
            txtD2.Clear();
            txtD3.Clear();
            txtD4.Clear();
            txtD5.Clear();
            txtD6.Clear();
            txtD7.Clear();
            txtD8.Clear();
            txtD9.Clear();
            txtD10.Clear();

            txtD11.Clear();
            txtD12.Clear();
            txtD13.Clear();
            txtD14.Clear();
            txtD15.Clear();
            txtD16.Clear();
            txtD17.Clear();
            txtD18.Clear();
            txtD19.Clear();
            txtD20.Clear();
            comboBoxclass.Text = "  ";
            txtD21.Clear();
            txtD22.Clear();
            txtD23.Clear();
            txtD24.Clear();
            txtD25.Clear();
            txtD26.Clear();
            txtD27.Clear();
            txtD28.Clear();
            txtD29.Clear();
            txtD30.Clear();

            txtD30.Clear();

            radioButton1.Checked = false;
            radioButton2.Checked = false;
            radioButton3.Checked = false;
            radioButton4.Checked = false;
            radioButton5.Checked = false;
            radioButton6.Checked = false;
            radioButton7.Checked = false;
            radioButton8.Checked = false;
            radioButton9.Checked = false;
            radioButton10.Checked = false;
           

            radioButton11.Checked = false;
            radioButton12.Checked = false;
            radioButton13.Checked = false;
            radioButton14.Checked = false;
            radioButton15.Checked = false;
            radioButton16.Checked = false;
            radioButton17.Checked = false;
            radioButton18.Checked = false;
            radioButton19.Checked = false;
            radioButton20.Checked = false;
          

            radioButton21.Checked = false;
            radioButton22.Checked = false;
            radioButton23.Checked = false;
            radioButton24.Checked = false;
            radioButton25.Checked = false;
            radioButton26.Checked = false;
            radioButton27.Checked = false;
            radioButton28.Checked = false;
            radioButton29.Checked = false;
            radioButton30.Checked = false;
           

            radioButton31.Checked = false;
            radioButton32.Checked = false;
            radioButton33.Checked = false;
            radioButton34.Checked = false;
            radioButton35.Checked = false;
            radioButton36.Checked = false;
            radioButton37.Checked = false;
            radioButton38.Checked = false;
            radioButton39.Checked = false;
            radioButton40.Checked = false;
          

            radioButton41.Checked = false;
            radioButton42.Checked = false;
            radioButton43.Checked = false;
            radioButton44.Checked = false;
            radioButton45.Checked = false;
            radioButton46.Checked = false;
            radioButton47.Checked = false;
            radioButton48.Checked = false;
            radioButton49.Checked = false;
            radioButton50.Checked = false;
            

            radioButton51.Checked = false;
            radioButton52.Checked = false;
            radioButton53.Checked = false;
            radioButton54.Checked = false;
            radioButton55.Checked = false;
            radioButton56.Checked = false;
            radioButton57.Checked = false;
            radioButton58.Checked = false;
            radioButton59.Checked = false;
            radioButton60.Checked = false;
            radioButton61.Checked = false;

            radioButton62.Checked = false;

            // table
            SqlConnection conn = new SqlConnection("Data Source=DESKTOP-J0M2Q6A\\SQLEXPRESS;Initial Catalog=nalandacollege;Integrated Security=True");
            conn.Open();
            SqlDataAdapter sqlda = new SqlDataAdapter("SELECT * FROM daybydayAtt ", conn);
            DataTable dt = new DataTable();
            sqlda.Fill(dt);
            dataGridView1.DataSource = dt;

            comboBoxgrade.Focus();
        }

        private void pictureBox10_Click(object sender, EventArgs e)
        {
            if (txtregnumber.Text != "")
            {
                SqlConnection conn = new SqlConnection("Data Source=DESKTOP-J0M2Q6A\\SQLEXPRESS;Initial Catalog=nalandacollege;Integrated Security=True");
                conn.Open();
                SqlCommand cmd = new SqlCommand("Delete daybydayAtt where Reg_Number=@Reg_Number", conn);
                cmd.Parameters.AddWithValue("@Reg_Number", int.Parse(txtregnumber.Text));
                cmd.ExecuteNonQuery();
                conn.Close();
                MessageBox.Show("Delete the Student Data Successful", "Message", MessageBoxButtons.OK, MessageBoxIcon.Information);
                txtregnumber.Clear();
                txtregnumber.Focus();
            }
            else
            {
                DialogResult d2 = MessageBox.Show(" Please Fill the Reg Number Textbox ", "Message", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void pictureBox12_Click(object sender, EventArgs e)
        {
            if (txtregnumber.Text != "")
            {
                SqlConnection conn = new SqlConnection("Data Source=DESKTOP-J0M2Q6A\\SQLEXPRESS;Initial Catalog=nalandacollege;Integrated Security=True");
                conn.Open();
                SqlCommand cmd = new SqlCommand("Select * from daybydayAtt where Reg_Number=@Reg_Number", conn);
                cmd.Parameters.AddWithValue("@Reg_Number", int.Parse(txtregnumber.Text));
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);
                dataGridView1.DataSource = dt;
            }
            else
            {
                DialogResult d2 = MessageBox.Show(" Please Fill the Reg Number Textbox ", "Message", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            
            // all textbox thu
            string Readregnumber = txtregnumber.Text.Trim();
            string Readregnumber2 = txtregnumber.Text.Trim();

            string constring = "Data Source=DESKTOP-J0M2Q6A\\SQLEXPRESS;Initial Catalog=nalandacollege;Integrated Security=True";
            string qury = "SELECT Full_Name, Year,   Term,    Month,   Day1,   Day2,     Day3,    Day4,   Day5,   Day6,   Day7,   Day8,   Day9,   Day10,  Day11,   Day12,    Day13,  Day14,  Day15,  Day16,   Day17,  Day18,  Day19,   Day20,  Day21,  Day22,  Day23,  Day24,   Day25,  Day26 ,Day27 ,Day28 , Day29 , Day30 ,Day31  FROM daybydayAtt WHERE Reg_Number=@Reg_Number AND  Class=@Class";
            using (SqlConnection con = new SqlConnection(constring))
            {
                SqlCommand cmd = new SqlCommand(qury, con);
                cmd.Parameters.AddWithValue("@Class", txtclass.Text);
                cmd.Parameters.AddWithValue("@Reg_Number", int.Parse(txtregnumber.Text));
                con.Open();
                SqlDataReader readre = cmd.ExecuteReader();
                if (readre.Read())
                {

                    txtfullname.Text = readre["Full_Name"].ToString();
                    txtyear.Text = readre["Year"].ToString();
                    comboterm.Text = readre["Term"].ToString();
                    combomonth.Text = readre["Month"].ToString();

                    txtDD1.Text = readre["Day1"].ToString();
                    txtD2.Text = readre["Day2"].ToString();
                    txtD3.Text = readre["Day3"].ToString();
                    txtD4.Text = readre["Day4"].ToString();
                    txtD5.Text = readre["Day5"].ToString();
                    txtD6.Text = readre["Day6"].ToString();
                    txtD7.Text = readre["Day7"].ToString();
                    txtD8.Text = readre["Day8"].ToString();
                    txtD9.Text = readre["Day9"].ToString();
                    txtD10.Text = readre["Day10"].ToString();

                    txtD11.Text = readre["Day11"].ToString();
                    txtD12.Text = readre["Day12"].ToString();
                    txtD13.Text = readre["Day13"].ToString();
                    txtD14.Text = readre["Day14"].ToString();
                    txtD15.Text = readre["Day15"].ToString();
                    txtD16.Text = readre["Day16"].ToString();
                    txtD17.Text = readre["Day17"].ToString();
                    txtD18.Text = readre["Day18"].ToString();
                    txtD19.Text = readre["Day19"].ToString();
                    txtD20.Text = readre["Day20"].ToString();

                    txtD21.Text = readre["Day21"].ToString();
                    txtD22.Text = readre["Day22"].ToString();
                    txtD23.Text = readre["Day23"].ToString();
                    txtD24.Text = readre["Day24"].ToString();
                    txtD25.Text = readre["Day25"].ToString();
                    txtD26.Text = readre["Day26"].ToString();
                    txtD27.Text = readre["Day27"].ToString();
                    txtD28.Text = readre["Day28"].ToString();
                    txtD29.Text = readre["Day29"].ToString();
                    txtD30.Text = readre["Day30"].ToString();

                    txtD31.Text = readre["Day31"].ToString();

                }
                else
                {
                    txtfullname.Text = string.Empty;
                    txtyear.Text = string.Empty;
                    comboterm.Text = string.Empty;
                    combomonth.Text = string.Empty;

                    txtDD1.Text = string.Empty;
                    txtD2.Text = string.Empty;
                    txtD3.Text = string.Empty;
                    txtD4.Text = string.Empty;
                    txtD5.Text = string.Empty;
                    txtD6.Text = string.Empty;
                    txtD7.Text = string.Empty;
                    txtD8.Text = string.Empty;
                    txtD9.Text = string.Empty;
                    txtD10.Text = string.Empty;

                    txtD11.Text = string.Empty;
                    txtD12.Text = string.Empty;
                    txtD13.Text = string.Empty;
                    txtD14.Text = string.Empty;
                    txtD15.Text = string.Empty;
                    txtD16.Text = string.Empty;
                    txtD17.Text = string.Empty;
                    txtD18.Text = string.Empty;
                    txtD19.Text = string.Empty;
                    txtD20.Text = string.Empty;

                    txtD21.Text = string.Empty;
                    txtD22.Text = string.Empty;
                    txtD23.Text = string.Empty;
                    txtD24.Text = string.Empty;
                    txtD25.Text = string.Empty;
                    txtD26.Text = string.Empty;
                    txtD27.Text = string.Empty;
                    txtD28.Text = string.Empty;
                    txtD29.Text = string.Empty;
                    txtD30.Text = string.Empty;

                    txtD31.Text = string.Empty;

                    MessageBox.Show("No Matching Date Found", "Message", MessageBoxButtons.OK, MessageBoxIcon.Error);

                }

            }
        }

        private void pictureBox9_Click(object sender, EventArgs e)
        {
            if (txtclass.Text != "" && txtregnumber.Text != "" )
            {
             SqlConnection con = new SqlConnection("Data Source=DESKTOP-J0M2Q6A\\SQLEXPRESS;Initial Catalog=nalandacollege;Integrated Security=True");
             con.Open();
             SqlCommand cmd = new SqlCommand("UPDATE daybydayAtt SET Full_Name=@Full_Name , Year=@Year , Term=@Term , Month=@Month , Day1=@Day1 ,  Day2=@Day2 ,  Day3=@Day3 ,  Day4=@Day4 , Day5=@Day5 ,Day6=@Day6 , Day7=@Day7 ,  Day8=@Day8 , Day9=@Day9 , Day10=@Day10 ,Day11=@Day11 ,  Day12=@Day12 , Day13=@Day13 , Day14=@Day14  , Day15=@Day15 ,Day16=@Day16 , Day17=@Day17 ,  Day18=@Day18 ,  Day19=@Day19 , Day20=@Day20 ,Day21=@Day21 ,   Day22=@Day22 ,   Day23=@Day23 ,  Day24=@Day24 ,Day25=@Day25  ,Day26=@Day26 ,Day27=@Day27 , Day28=@Day28 , Day29=@Day29 , Day30=@Day30 , Day31=@Day31 FROM daybydayAtt WHERE Class=@Class AND Reg_Number=@Reg_Number ", con);
             cmd.Parameters.AddWithValue("@Class", txtclass.Text);
                cmd.Parameters.AddWithValue("@Reg_Number", int.Parse(txtregnumber.Text));
                cmd.Parameters.AddWithValue("@Full_Name", txtfullname.Text);
                cmd.Parameters.AddWithValue("@Year", txtyear.Text);
                cmd.Parameters.AddWithValue("@Term", comboterm.Text);
                cmd.Parameters.AddWithValue("@Month", combomonth.Text);

                cmd.Parameters.AddWithValue("@Day1", txtDD1.Text);
                cmd.Parameters.AddWithValue("@Day2", txtD2.Text);
                cmd.Parameters.AddWithValue("@Day3", txtD3.Text);
                cmd.Parameters.AddWithValue("@Day4", txtD4.Text);
                cmd.Parameters.AddWithValue("@Day5", txtD5.Text);
                cmd.Parameters.AddWithValue("@Day6", txtD6.Text);
                cmd.Parameters.AddWithValue("@Day7", txtD7.Text);
                cmd.Parameters.AddWithValue("@Day8", txtD8.Text);
                cmd.Parameters.AddWithValue("@Day9", txtD9.Text);
                cmd.Parameters.AddWithValue("@Day10", txtD10.Text);

                cmd.Parameters.AddWithValue("@Day11", txtD11.Text);
                cmd.Parameters.AddWithValue("@Day12", txtD12.Text);
                cmd.Parameters.AddWithValue("@Day13", txtD13.Text);
                cmd.Parameters.AddWithValue("@Day14", txtD14.Text);
                cmd.Parameters.AddWithValue("@Day15", txtD15.Text);
                cmd.Parameters.AddWithValue("@Day16", txtD16.Text);
                cmd.Parameters.AddWithValue("@Day17", txtD17.Text);
                cmd.Parameters.AddWithValue("@Day18", txtD18.Text);
                cmd.Parameters.AddWithValue("@Day19", txtD19.Text);
                cmd.Parameters.AddWithValue("@Day20", txtD20.Text);

                cmd.Parameters.AddWithValue("@Day21", txtD21.Text);
                cmd.Parameters.AddWithValue("@Day22", txtD22.Text);
                cmd.Parameters.AddWithValue("@Day23", txtD23.Text);
                cmd.Parameters.AddWithValue("@Day24", txtD24.Text);
                cmd.Parameters.AddWithValue("@Day25", txtD25.Text);
                cmd.Parameters.AddWithValue("@Day26", txtD26.Text);
                cmd.Parameters.AddWithValue("@Day27", txtD27.Text);
                cmd.Parameters.AddWithValue("@Day28", txtD28.Text);
                cmd.Parameters.AddWithValue("@Day29", txtD29.Text);
                cmd.Parameters.AddWithValue("@Day30", txtD30.Text);

                cmd.Parameters.AddWithValue("@Day31", txtD30.Text);
                cmd.ExecuteNonQuery();
                DialogResult d1 = MessageBox.Show("Student Date Update Successful", "Message", MessageBoxButtons.OK, MessageBoxIcon.Information);
                if (d1 == DialogResult.OK)
                {
                    txtclass.Clear();
                    txtregnumber.Clear();
                    txtfullname.Clear();
                    txtyear.Clear();
                    comboterm.Text = "  ";
                    combomonth.Text = " ";

                    txtDD1.Clear();
                    txtD2.Clear();
                    txtD3.Clear();
                    txtD4.Clear();
                    txtD5.Clear();
                    txtD6.Clear();
                    txtD7.Clear();
                    txtD8.Clear();
                    txtD9.Clear();
                    txtD10.Clear();
                    comboBoxgrade.Text = " ";
                    txtD11.Clear();
                    txtD12.Clear();
                    txtD13.Clear();
                    txtD14.Clear();
                    txtD15.Clear();
                    txtD16.Clear();
                    txtD17.Clear();
                    txtD18.Clear();
                    txtD19.Clear();
                    txtD20.Clear();
                    comboBoxclass.Text = "  ";
                    txtD21.Clear();
                    txtD22.Clear();
                    txtD23.Clear();
                    txtD24.Clear();
                    txtD25.Clear();
                    txtD26.Clear();
                    txtD27.Clear();
                    txtD28.Clear();
                    txtD29.Clear();
                    txtD30.Clear();

                    txtD30.Clear();

                    comboBoxgrade.Focus();

                }
            }
            else
            {
                DialogResult d2 = MessageBox.Show(" Please Fill the Empty Textbox ", "Message", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
    }
}
