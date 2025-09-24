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
    public partial class FormTachersSalery : Form
    {
        public FormTachersSalery()
        {
            InitializeComponent();
        }

        private void pictureBox19_Click(object sender, EventArgs e)
        {
            FormTacherDashboard tacherdas = new FormTacherDashboard();
            tacherdas.Show();
            this.Hide();
        }

        private void pictureBox3_Click(object sender, EventArgs e)
        {
            FormDashboard dashbaord = new FormDashboard();
            dashbaord.Show();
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
            FormTacherDashboard teacher = new FormTacherDashboard();
            teacher.Show();
            this.Hide();
        }

        private void pictureBox4_Click(object sender, EventArgs e)
        {
            FormAdminDashboard admin = new FormAdminDashboard();
            admin.Show();
            this.Hide();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            txtpaydayj.Text = dateTimePicker1.Text;
        }

        private void button5_Click(object sender, EventArgs e)
        {
            txtpaydayf.Text = dateTimePicker2.Text;
        }

        private void button6_Click(object sender, EventArgs e)
        {
            txtpaydaym.Text = dateTimePicker3.Text;
        }

        private void button7_Click(object sender, EventArgs e)
        {
            txtpaydayA.Text = dateTimePicker4.Text;
        }

        private void button8_Click(object sender, EventArgs e)
        {
            txtpaydayMm.Text = dateTimePicker5.Text;
        }

        private void button9_Click(object sender, EventArgs e)
        {
            txtpaydayjju.Text = dateTimePicker6.Text;
        }

        private void button10_Click(object sender, EventArgs e)
        {
            txtpaydayjly.Text = dateTimePicker7.Text;
        }

        private void button11_Click(object sender, EventArgs e)
        {
            txtpaydayAa.Text = dateTimePicker8.Text;
        }

        private void button12_Click(object sender, EventArgs e)
        {
            txtpaydaySe.Text = dateTimePicker9.Text;
        }

        private void button13_Click(object sender, EventArgs e)
        {
            txtpaydayOc.Text = dateTimePicker10.Text;
        }

        private void button15_Click(object sender, EventArgs e)
        {
            txtpaydayNo.Text = dateTimePicker12.Text;
        }

        private void button14_Click(object sender, EventArgs e)
        {
            txtpaydayDe.Text = dateTimePicker11.Text;
        }

        private void pictureBox8_Click(object sender, EventArgs e)
        {
            if (txtragn.Text != "" && txtname.Text != "" && txtyear.Text != "")
            {
                SqlConnection con = new SqlConnection("Data Source=DESKTOP-J0M2Q6A\\SQLEXPRESS;Initial Catalog=nalandacollege;Integrated Security=True");
                con.Open();
                SqlCommand cmd = new SqlCommand("INSERT INTO teachersSalery VALUES (@Reg_Number ,@Full_Name , @Year , @January ,@PayedDay_J ,@February , @PayedDay_F , @March  , @PayedDay_M  , @April , @PayedDay_A  , @May , @PayedDay_Ma , @June ,@PayedDay_Ju , @July ,@PayedDay_Jul  ,  @August , @PayedDay_Au , @September ,@PayedDay_Se ,  @October  , @PayedDay_Oct  , @November , @PayedDay_No  , @December ,  @PayedDay_De ) ", con);
                cmd.Parameters.AddWithValue("@Reg_Number", int.Parse(txtragn.Text));
                cmd.Parameters.AddWithValue("@Full_Name", txtname.Text);
                cmd.Parameters.AddWithValue("@Year", txtyear.Text);

                cmd.Parameters.AddWithValue("@January", comobojanu.Text);
                cmd.Parameters.AddWithValue("@PayedDay_J", txtpaydayj.Text);

                cmd.Parameters.AddWithValue("@February", combofeb.Text);
                cmd.Parameters.AddWithValue("@PayedDay_F", txtpaydayf.Text);

                cmd.Parameters.AddWithValue("@March", combomarch.Text);
                cmd.Parameters.AddWithValue("@PayedDay_M", txtpaydaym.Text);

                cmd.Parameters.AddWithValue("@April", comboapril.Text);
                cmd.Parameters.AddWithValue("@PayedDay_A", txtpaydayA.Text);

                cmd.Parameters.AddWithValue("@May", combomay.Text);
                cmd.Parameters.AddWithValue("@PayedDay_Ma", txtpaydayMm.Text);

                cmd.Parameters.AddWithValue("@June", combojune.Text);
                cmd.Parameters.AddWithValue("@PayedDay_Ju", txtpaydayjju.Text);

                cmd.Parameters.AddWithValue("@July", combojuly.Text);
                cmd.Parameters.AddWithValue("@PayedDay_Jul", txtpaydayjly.Text);

                cmd.Parameters.AddWithValue("@August", comboaugets.Text);
                cmd.Parameters.AddWithValue("@PayedDay_Au", txtpaydayAa.Text);

                cmd.Parameters.AddWithValue("@September", combosept.Text);
                cmd.Parameters.AddWithValue("@PayedDay_Se", txtpaydaySe.Text);

                cmd.Parameters.AddWithValue("@October", combooct.Text);
                cmd.Parameters.AddWithValue("@PayedDay_Oct", txtpaydayOc.Text);

                cmd.Parameters.AddWithValue("@November", combonovem.Text);
                cmd.Parameters.AddWithValue("@PayedDay_No", txtpaydayNo.Text);

                cmd.Parameters.AddWithValue("@December", combodec.Text);
                cmd.Parameters.AddWithValue("@PayedDay_De", txtpaydayDe.Text);

                cmd.ExecuteNonQuery();
                DialogResult d1 = MessageBox.Show("Teachers Salery 1st Adding Successful ", "Message", MessageBoxButtons.OK, MessageBoxIcon.Information);
                if (d1 == DialogResult.OK)
                {
                    comobojanu.Text = " ";
                    combofeb.Text = " ";
                    combomarch.Text = " ";
                    comboapril.Text = " ";
                    combomay.Text = " ";
                    combojune.Text = " ";
                    combojuly.Text = " ";
                    comboaugets.Text = " ";
                    combosept.Text = " ";
                    combooct.Text = " ";
                    combonovem.Text = " ";
                    txtpaydayDe.Text = " ";

                    txtragn.Clear();
                    txtname.Clear();
                    txtyear.Clear();
                    txtpaydayj.Clear();
                    txtpaydayf.Clear();
                    txtpaydaym.Clear();
                    txtpaydayA.Clear();
                    txtpaydayMm.Clear();
                    txtpaydayjju.Clear();
                    txtpaydayjly.Clear();
                    txtpaydayAa.Clear();
                    txtpaydaySe.Clear();
                    txtpaydayOc.Clear();
                    txtpaydayNo.Clear();
                    txtpaydayDe.Clear();
                    txtragn.Focus();

                }
                con.Close();
            }
            else
            {
                DialogResult d2 = MessageBox.Show(" Please Fill the Empty Textbox ", "Message", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void pictureBox7_Click(object sender, EventArgs e)
        {
            DialogResult d1 = MessageBox.Show("Do You Need  To Exit ? ", "Message", MessageBoxButtons.YesNo, MessageBoxIcon.Error);
            if (d1 == DialogResult.Yes)
            {
                Application.Exit();
            }
        }

        private void pictureBox20_Click(object sender, EventArgs e)
        {
            panel4.Visible = true;
            btnupdate.Visible = true;
            btnback.Visible = true;
        }

        private void btnback_Click(object sender, EventArgs e)
        {
            panel4.Visible = false;
            btnupdate.Visible = false;
            btnback.Visible = false;
        }

        private void btnupdate_Click(object sender, EventArgs e)
        {
            if (txtragn.Text != "" && txtname.Text != "" && txtyear.Text != "")
            {
                SqlConnection con = new SqlConnection("Data Source=DESKTOP-J0M2Q6A\\SQLEXPRESS;Initial Catalog=nalandacollege;Integrated Security=True");
                con.Open();
                SqlCommand cmd = new SqlCommand(" UPDATE teachersSalery SET Full_Name=@Full_Name , Year=@Year ,  January=@January ,PayedDay_J=@PayedDay_J , February=@February  ,  PayedDay_F=@PayedDay_F ,  March=@March  ,  PayedDay_M=@PayedDay_M  ,  April=@April ,  PayedDay_A=@PayedDay_A  , May=@May   ,   PayedDay_Ma=@PayedDay_Ma , June=@June  ,  PayedDay_Ju=@PayedDay_Ju  , July=@July  , PayedDay_Jul=@PayedDay_Jul  ,August=@August , PayedDay_Au=@PayedDay_Au ,  September=@September ,  PayedDay_Se=@PayedDay_Se  , October=@October  , PayedDay_Oct=@PayedDay_Oct  , November=@November  , PayedDay_No=@PayedDay_No  ,  December=@December ,  PayedDay_De=@PayedDay_De                            WHERE Reg_Number=@Reg_Number  AND Full_Name=@Full_Name AND Year=@Year", con);
                cmd.Parameters.AddWithValue("@Reg_Number", int.Parse(txtragn.Text));
                cmd.Parameters.AddWithValue("@Full_Name", txtname.Text);
                cmd.Parameters.AddWithValue("@Year", txtyear.Text);

                cmd.Parameters.AddWithValue("@January", comobojanu.Text);
                cmd.Parameters.AddWithValue("@PayedDay_J", txtpaydayj.Text);

                cmd.Parameters.AddWithValue("@February", combofeb.Text);
                cmd.Parameters.AddWithValue("@PayedDay_F", txtpaydayf.Text);

                cmd.Parameters.AddWithValue("@March", combomarch.Text);
                cmd.Parameters.AddWithValue("@PayedDay_M", txtpaydaym.Text);

                cmd.Parameters.AddWithValue("@April", comboapril.Text);
                cmd.Parameters.AddWithValue("@PayedDay_A", txtpaydayA.Text);

                cmd.Parameters.AddWithValue("@May", combomay.Text);
                cmd.Parameters.AddWithValue("@PayedDay_Ma", txtpaydayMm.Text);

                cmd.Parameters.AddWithValue("@June", combojune.Text);
                cmd.Parameters.AddWithValue("@PayedDay_Ju", txtpaydayjju.Text);

                cmd.Parameters.AddWithValue("@July", combojuly.Text);
                cmd.Parameters.AddWithValue("@PayedDay_Jul", txtpaydayjly.Text);

                cmd.Parameters.AddWithValue("@August", comboaugets.Text);
                cmd.Parameters.AddWithValue("@PayedDay_Au", txtpaydayAa.Text);

                cmd.Parameters.AddWithValue("@September", combosept.Text);
                cmd.Parameters.AddWithValue("@PayedDay_Se", txtpaydaySe.Text);

                cmd.Parameters.AddWithValue("@October", combooct.Text);
                cmd.Parameters.AddWithValue("@PayedDay_Oct", txtpaydayOc.Text);

                cmd.Parameters.AddWithValue("@November", combonovem.Text);
                cmd.Parameters.AddWithValue("@PayedDay_No", txtpaydayNo.Text);

                cmd.Parameters.AddWithValue("@December", combodec.Text);
                cmd.Parameters.AddWithValue("@PayedDay_De", txtpaydayDe.Text);

                cmd.ExecuteNonQuery();
                DialogResult d1 = MessageBox.Show("Teachers Month Salery Update  Successful ", "Message", MessageBoxButtons.OK, MessageBoxIcon.Information);
                if (d1 == DialogResult.OK)
                {
                    comobojanu.Text = " ";
                    combofeb.Text = " ";
                    combomarch.Text = " ";
                    comboapril.Text = " ";
                    combomay.Text = " ";
                    combojune.Text = " ";
                    combojuly.Text = " ";
                    comboaugets.Text = " ";
                    combosept.Text = " ";
                    combooct.Text = " ";
                    combonovem.Text = " ";
                    txtpaydayDe.Text = " ";

                    txtragn.Clear();
                    txtname.Clear();
                    txtyear.Clear();
                    txtpaydayj.Clear();
                    txtpaydayf.Clear();
                    txtpaydaym.Clear();
                    txtpaydayA.Clear();
                    txtpaydayMm.Clear();
                    txtpaydayjju.Clear();
                    txtpaydayjly.Clear();
                    txtpaydayAa.Clear();
                    txtpaydaySe.Clear();
                    txtpaydayOc.Clear();
                    txtpaydayNo.Clear();
                    txtpaydayDe.Clear();
                    txtragn.Focus();

                }
                con.Close();
            }
            else
            {
                DialogResult d2 = MessageBox.Show(" Please Fill the Empty Textbox ", "Message", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void pictureBox11_Click(object sender, EventArgs e)
        {
            comobojanu.Text = " ";
            combofeb.Text = " ";
            combomarch.Text = " ";
            comboapril.Text = " ";
            combomay.Text = " ";
            combojune.Text = " ";
            combojuly.Text = " ";
            comboaugets.Text = " ";
            combosept.Text = " ";
            combooct.Text = " ";
            combonovem.Text = " ";
            txtpaydayDe.Text = " ";

            txtragn.Clear();
            txtname.Clear();
            txtyear.Clear();
            txtpaydayj.Clear();
            txtpaydayf.Clear();
            txtpaydaym.Clear();
            txtpaydayA.Clear();
            txtpaydayMm.Clear();
            txtpaydayjju.Clear();
            txtpaydayjly.Clear();
            txtpaydayAa.Clear();
            txtpaydaySe.Clear();
            txtpaydayOc.Clear();
            txtpaydayNo.Clear();
            txtpaydayDe.Clear();
            txtragn.Focus();

            SqlConnection conn = new SqlConnection("Data Source=DESKTOP-J0M2Q6A\\SQLEXPRESS;Initial Catalog=nalandacollege;Integrated Security=True");
            conn.Open();
            SqlDataAdapter sqlda = new SqlDataAdapter("SELECT * FROM teachersSalery ", conn);
            DataTable dt = new DataTable();
            sqlda.Fill(dt);
            dataGridView1.DataSource = dt;
        }

        private void pictureBox10_Click(object sender, EventArgs e)
        {
            if( txtragn.Text != "" && txtname.Text != "" && txtyear.Text != "")
            {
                SqlConnection conn = new SqlConnection("Data Source=DESKTOP-J0M2Q6A\\SQLEXPRESS;Initial Catalog=nalandacollege;Integrated Security=True");
                conn.Open();
                SqlCommand cmd = new SqlCommand("Delete teachersSalery where Reg_Number=@Reg_Number AND Full_Name=@Full_Name AND Year=@Year", conn);
                cmd.Parameters.AddWithValue("@Reg_Number", txtragn.Text);
                cmd.Parameters.AddWithValue("@Full_Name", txtname.Text);
                cmd.Parameters.AddWithValue("@Year", txtyear.Text);
                cmd.ExecuteNonQuery();
                conn.Close();
                MessageBox.Show("Delete the Student Data Successful", "Message", MessageBoxButtons.OK, MessageBoxIcon.Information);
                txtragn.Clear();
                txtragn.Focus();
            }
            else
            {
                DialogResult d2 = MessageBox.Show(" Please Fill the Reg Number Textbox ", "Message", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {
           
        }

        private void pictureBox12_Click(object sender, EventArgs e)
        {
            if (txtragn.Text != "" && txtname.Text != "" && txtyear.Text != "")
            {
                SqlConnection conn = new SqlConnection("Data Source=DESKTOP-J0M2Q6A\\SQLEXPRESS;Initial Catalog=nalandacollege;Integrated Security=True");
                conn.Open();
                SqlCommand cmd = new SqlCommand("Select * from teachersSalery where Reg_Number=@Reg_Number AND Full_Name=@Full_Name AND Year=@Year", conn);
                cmd.Parameters.AddWithValue("@Reg_Number", int.Parse(txtragn.Text));
                cmd.Parameters.AddWithValue("@Full_Name", txtname.Text);
                cmd.Parameters.AddWithValue("@Year", txtyear.Text);
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);
                dataGridView1.DataSource = dt;
            }
            else
            {
                DialogResult d2 = MessageBox.Show(" Please Fill the Reg Number , Full name And Year ", "Message", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
             // all textbox thu

            if (txtragn.Text != "" && txtname.Text != "" && txtyear.Text != "")
            {
                string Readregnumber = txtragn.Text.Trim();

                string constring = "Data Source=DESKTOP-J0M2Q6A\\SQLEXPRESS;Initial Catalog=nalandacollege;Integrated Security=True";
                string qury = "SELECT    January,    PayedDay_J,   February,   PayedDay_F,     March,    PayedDay_M,   April,   PayedDay_A,   May,   PayedDay_Ma,   June,   PayedDay_Ju,  July,   PayedDay_Jul,    August,  PayedDay_Au,  September,  PayedDay_Se,   October,  PayedDay_Oct,  November,   PayedDay_No,  December,  PayedDay_De FROM teachersSalery WHERE Reg_Number=@Reg_Number AND Full_Name=@Full_Name AND Year=@Year";
                using (SqlConnection con = new SqlConnection(constring))
                {
                    SqlCommand cmd = new SqlCommand(qury, con);
                    cmd.Parameters.AddWithValue("@Reg_Number", int.Parse(txtragn.Text));
                    cmd.Parameters.AddWithValue("@Full_Name", txtname.Text);
                    cmd.Parameters.AddWithValue("@Year", txtyear.Text);
                    con.Open();
                    SqlDataReader readre = cmd.ExecuteReader();
                    if (readre.Read())
                    {
                        comobojanu.Text = readre["January"].ToString();
                        txtpaydayj.Text = readre["PayedDay_J"].ToString();

                        combofeb.Text = readre["February"].ToString();
                        txtpaydayf.Text = readre["PayedDay_F"].ToString();

                        combomarch.Text = readre["March"].ToString();
                        txtpaydaym.Text = readre["PayedDay_M"].ToString();

                        comboapril.Text = readre["April"].ToString();
                        txtpaydayA.Text = readre["PayedDay_A"].ToString();

                        combomay.Text = readre["May"].ToString();
                        txtpaydayMm.Text = readre["PayedDay_Ma"].ToString();

                        combojune.Text = readre["June"].ToString();
                        txtpaydayjju.Text = readre["PayedDay_Ju"].ToString();

                        combojuly.Text = readre["July"].ToString();
                        txtpaydayjly.Text = readre["PayedDay_Jul"].ToString();

                        comboaugets.Text = readre["August"].ToString();
                        txtpaydayAa.Text = readre["PayedDay_Au"].ToString();

                        combosept.Text = readre["September"].ToString();
                        txtpaydaySe.Text = readre["PayedDay_Se"].ToString();

                        combooct.Text = readre["October"].ToString();
                        txtpaydayOc.Text = readre["PayedDay_Oct"].ToString();

                        combonovem.Text = readre["November"].ToString();
                        txtpaydayNo.Text = readre["PayedDay_No"].ToString();

                        combodec.Text = readre["December"].ToString();
                        txtpaydayDe.Text = readre["PayedDay_De"].ToString();




                    }
                    else
                    {
                        txtname.Text = string.Empty;
                        txtyear.Text = string.Empty;

                        comobojanu.Text = string.Empty;
                        txtpaydayj.Text = string.Empty;

                        combofeb.Text = string.Empty;
                        txtpaydayf.Text = string.Empty;

                        combomarch.Text = string.Empty;
                        txtpaydaym.Text = string.Empty;

                        comboapril.Text = string.Empty;
                        txtpaydayA.Text = string.Empty;

                        combomay.Text = string.Empty;
                        txtpaydayMm.Text = string.Empty;

                        combojune.Text = string.Empty;
                        txtpaydayjju.Text = string.Empty;

                        combojuly.Text = string.Empty;
                        txtpaydayjly.Text = string.Empty;

                        comboaugets.Text = string.Empty;
                        txtpaydayAa.Text = string.Empty;

                        combosept.Text = string.Empty;
                        txtpaydaySe.Text = string.Empty;

                        combooct.Text = string.Empty;
                        txtpaydayOc.Text = string.Empty;

                        combonovem.Text = string.Empty;
                        txtpaydayNo.Text = string.Empty;

                        combodec.Text = string.Empty;
                        txtpaydayDe.Text = string.Empty;

                        MessageBox.Show("No Matching Date Found", "Message", MessageBoxButtons.OK, MessageBoxIcon.Error);

                    }
                }
            }
            else
            {
                DialogResult d2 = MessageBox.Show(" Please Fill the Reg Number , Full name and Year ", "Message", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void FormTachersSalery_Load(object sender, EventArgs e)
        {
            SqlConnection conn = new SqlConnection("Data Source=DESKTOP-J0M2Q6A\\SQLEXPRESS;Initial Catalog=nalandacollege;Integrated Security=True");
            conn.Open();
            SqlDataAdapter sqlda = new SqlDataAdapter("SELECT * FROM teachersSalery ", conn);
            DataTable dt = new DataTable();
            sqlda.Fill(dt);
            dataGridView1.DataSource = dt;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            SqlConnection conn = new SqlConnection("Data Source=DESKTOP-J0M2Q6A\\SQLEXPRESS;Initial Catalog=nalandacollege;Integrated Security=True");
            conn.Open();
            SqlDataAdapter sqlda = new SqlDataAdapter("SELECT * FROM teachersSalery ", conn);
            DataTable dt = new DataTable();
            sqlda.Fill(dt);
            dataGridView1.DataSource = dt;
        }
    }
}
