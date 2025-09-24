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
using System.Text.RegularExpressions;

namespace WindowsFormsApplication13
{
    public partial class FormTeacherRegister : Form
    {
        public FormTeacherRegister()
        {
            InitializeComponent();
        }

        private void radioButton17_CheckedChanged(object sender, EventArgs e)
        {
            txtgender.Text = "Male";
        }

        private void radioButton18_CheckedChanged(object sender, EventArgs e)
        {
            txtgender.Text = "Female";
        }

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {
            
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (checkBox1.Checked == true && checkBox2.Checked == true && checkBox3.Checked==true)
            {
                txtqualification.Text = "Bachelor Degree,GCSEs at grade 4 C And Child Development Associate ";
            }

            else if (checkBox1.Checked == true && checkBox2.Checked == true)
            {
                txtqualification.Text = "Bachelor Degree And GCSEs at grade 4 C ";
            }
            else if (checkBox1.Checked == true && checkBox3.Checked == true)
            {
                txtqualification.Text = "Bachelor Degree And  Child Development";
            }
            else if (checkBox2.Checked == true && checkBox3.Checked == true)
            {
                txtqualification.Text = "GCSEs at grade 4 C And  Child Development";
            }

            else if (checkBox1.Checked == true)
            {
                txtqualification.Text = "Bachelor Degree";
            }
            else if (checkBox2.Checked == true)
            {
                txtqualification.Text = "GCSEs at grade 4 C";
            }
            else if (checkBox3.Checked == true)
            {
                txtqualification.Text = "Child Development Associate";
            }

        }

        private void radioButton1_CheckedChanged(object sender, EventArgs e)
        {
            txtsub.Text = "Sinhala";
        }

        private void radioButton2_CheckedChanged(object sender, EventArgs e)
        {
            txtsub.Text = "English";
        }

        private void radioButton8_CheckedChanged(object sender, EventArgs e)
        {
            txtsub.Text = "Commerce";
        }

        private void radioButton3_CheckedChanged(object sender, EventArgs e)
        {
            txtsub.Text = "Maths";
        }

        private void radioButton4_CheckedChanged(object sender, EventArgs e)
        {
            txtsub.Text = "History";
        }

        private void radioButton5_CheckedChanged(object sender, EventArgs e)
        {
            txtsub.Text = "Buddhism";
        }

        private void radioButton6_CheckedChanged(object sender, EventArgs e)
        {
            txtsub.Text = "Sciencs";
        }

        private void radioButton7_CheckedChanged(object sender, EventArgs e)
        {
            txtsub.Text = "Ict";
        }

        private void radioButton9_CheckedChanged(object sender, EventArgs e)
        {
            txtsub.Text = "Music";
        }

        private void radioButton10_CheckedChanged(object sender, EventArgs e)
        {
            txtsub.Text = "Tamil";
        }

        private void radioButton11_CheckedChanged(object sender, EventArgs e)
        {
            txtsub.Text = "Art";
        }

        private void radioButton12_CheckedChanged(object sender, EventArgs e)
        {
            txtsub.Text = "Health";
        }

        private void radioButton13_CheckedChanged(object sender, EventArgs e)
        {
            txtsub.Text = "Dancing";
        }

        private void radioButton14_CheckedChanged(object sender, EventArgs e)
        {
            txtsub.Text = "Drama"; 
        }

        private void radioButton15_CheckedChanged(object sender, EventArgs e)
        {
            txtsub.Text = "Citizenship Education"; 
        }

        private void radioButton16_CheckedChanged(object sender, EventArgs e)
        {
            txtsub.Text = "Geography";
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (checkBox5.Checked == true && checkBox6.Checked == true && checkBox9.Checked==true)
            {
                txtskils.Text = "Communication skills , Leadership skills And Creativity";
            }
            else if (checkBox5.Checked == true && checkBox6.Checked == true)
            {
                txtskils.Text = "Communication skills And Leadership skills";
            }
            else if (checkBox5.Checked == true && checkBox9.Checked == true)
            {
                txtskils.Text = "Communication skills And Creativity";
            }
            else if (checkBox6.Checked == true && checkBox9.Checked == true)
            {
                txtskils.Text = "Leadership skills And Creativity";
            }
            else if (checkBox5.Checked == true)
            {
                txtskils.Text = "Communication skills";
            }
            else if (checkBox6.Checked == true)
            {
                txtskils.Text = "Leadership skills";
            }
            else if (checkBox9.Checked == true)
            {
                txtskils.Text = "Creativity";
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

        private void pictureBox8_Click(object sender, EventArgs e)
        {
            if (txtragn.Text != "" && txtfullname1.Text != "" && txtfullname2.Text != "" && txtnic.Text != "" && txtgender.Text != "" && txtstmn.Text != "" && txtskils.Text != "")
            {
                SqlConnection con = new SqlConnection("Data Source=DESKTOP-J0M2Q6A\\SQLEXPRESS;Initial Catalog=nalandacollege;Integrated Security=True");
                con.Open();
                SqlCommand cmdtochack = new SqlCommand("Select Convert(Varchar(10),Reg_Number) from TeachersRegister where Convert(Varchar(10),Reg_Number)='" + txtragn.Text + "' ", con);
                string Reg_Number = (string)cmdtochack.ExecuteScalar();
                con.Close();
                if (Reg_Number == txtragn.Text)
                {
                    DialogResult d2 = MessageBox.Show("This Reg Number Already Exist", "error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    if (d2 == DialogResult.OK)
                    {
                        txtragn.Clear();
                    }
                }
                else
                {

                    con.Open();
                    SqlCommand cmd = new SqlCommand("INSERT INTO TeachersRegister  VALUES (@Reg_Number , @Name , @Full_Name , @Date_Of_Birth , @NIC , @Gender , @Mobile_Number , @Address  , @Email, @Previously_Worked_School, @Your_Subject, @Skills_You_Have, @Qualifications,@Entery_Day) ", con);
                    cmd.Parameters.AddWithValue("@Reg_Number", int.Parse(txtragn.Text));
                    cmd.Parameters.AddWithValue("@Name", txtfullname1.Text);
                    cmd.Parameters.AddWithValue("@Full_Name", txtfullname2.Text);
                    cmd.Parameters.AddWithValue("@Date_Of_Birth", dateTimePicker1.Text);
                    cmd.Parameters.AddWithValue("@NIC", txtnic.Text);
                    cmd.Parameters.AddWithValue("@Gender", txtgender.Text);
                    cmd.Parameters.AddWithValue("@Mobile_Number", txtstmn.Text);
                    cmd.Parameters.AddWithValue("@Address", txtAddress.Text);
                    cmd.Parameters.AddWithValue("@Email", txtemail.Text);
                    cmd.Parameters.AddWithValue("@Previously_Worked_School", txtpws.Text);
                    cmd.Parameters.AddWithValue("@Your_Subject", txtsub.Text);
                    cmd.Parameters.AddWithValue("@Skills_You_Have", txtskils.Text);
                    cmd.Parameters.AddWithValue("@Qualifications", txtqualification.Text);
                    cmd.Parameters.AddWithValue("@Entery_Day", dateTimePicker2.Text);
                    cmd.ExecuteNonQuery();
                    DialogResult d1 = MessageBox.Show("Teacher's Detalis Adding Successful", "Message", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    if (d1 == DialogResult.OK)
                    {
                        txtragn.Clear();
                        txtfullname1.Clear();
                        txtfullname2.Clear();
                        txtnic.Clear();
                        txtgender.Clear();
                        txtstmn.Clear();
                        txtAddress.Clear();
                        txtemail.Clear();
                        txtpws.Clear();
                        txtskils.Clear();
                        txtqualification.Clear();
                        txtsub.Clear();
                        txtragn.Focus();


                        checkBox1.Checked = false;
                        checkBox2.Checked = false;
                        checkBox3.Checked = false;
                        checkBox5.Checked = false;
                        checkBox6.Checked = false;
                        checkBox9.Checked = false;

                    }
                    con.Close();
                }
            }
            else
            {
                DialogResult d2 = MessageBox.Show(" Please Fill the Empty Textbox ", "Message", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void pictureBox9_Click(object sender, EventArgs e)
        {
            if (txtragn.Text != "" && txtfullname1.Text != "" && txtfullname2.Text != "" && txtnic.Text != "" && txtgender.Text != "" && txtstmn.Text != "" && txtskils.Text != "")
            {
                SqlConnection con = new SqlConnection("Data Source=DESKTOP-J0M2Q6A\\SQLEXPRESS;Initial Catalog=nalandacollege;Integrated Security=True");
                con.Open();
                SqlCommand cmd = new SqlCommand("UPDATE TeachersRegister SET Name=@Name ,Full_Name=@Full_Name ,Date_Of_Birth=@Date_Of_Birth ,NIC=@NIC , Gender=@Gender ,Mobile_Number=@Mobile_Number ,Address=@Address ,Email=@Email , Previously_Worked_School=@Previously_Worked_School , Your_Subject=@Your_Subject ,Skills_You_Have=@Skills_You_Have ,Qualifications=@Qualifications , Entery_Day=@Entery_Day          WHERE Reg_Number=@Reg_Number ", con);
                cmd.Parameters.AddWithValue("@Reg_Number", int.Parse(txtragn.Text));
                cmd.Parameters.AddWithValue("@Name", txtfullname1.Text);
                cmd.Parameters.AddWithValue("@Full_Name", txtfullname2.Text);
                cmd.Parameters.AddWithValue("@Date_Of_Birth", dateTimePicker1.Text);
                cmd.Parameters.AddWithValue("@NIC", txtnic.Text);
                cmd.Parameters.AddWithValue("@Gender", txtgender.Text);
                cmd.Parameters.AddWithValue("@Mobile_Number", txtstmn.Text);
                cmd.Parameters.AddWithValue("@Address", txtAddress.Text);
                cmd.Parameters.AddWithValue("@Email", txtemail.Text);
                cmd.Parameters.AddWithValue("@Previously_Worked_School", txtpws.Text);
                cmd.Parameters.AddWithValue("@Your_Subject", txtsub.Text);
                cmd.Parameters.AddWithValue("@Skills_You_Have", txtskils.Text);
                cmd.Parameters.AddWithValue("@Qualifications", txtqualification.Text);
                cmd.Parameters.AddWithValue("@Entery_Day", dateTimePicker2.Text);
                cmd.ExecuteNonQuery();
                DialogResult d1 = MessageBox.Show("Teacher's Detalis Update Successful", "Message", MessageBoxButtons.OK, MessageBoxIcon.Information);
                if (d1 == DialogResult.OK)
                {
                    txtragn.Clear();
                    txtfullname1.Clear();
                    txtfullname2.Clear();
                    txtnic.Clear();
                    txtgender.Clear();
                    txtstmn.Clear();
                    txtAddress.Clear();
                    txtemail.Clear();
                    txtpws.Clear();
                    txtskils.Clear();
                    txtqualification.Clear();
                    txtsub.Clear();
                    txtragn.Focus();

                    checkBox1.Checked = false;
                    checkBox2.Checked = false;
                    checkBox3.Checked = false;
                    checkBox5.Checked = false;
                    checkBox6.Checked = false;
                    checkBox9.Checked = false;
                }
                con.Close();
            }
            else
            {
                DialogResult d2 = MessageBox.Show(" Please Fill the Empty Textbox ", "Message", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void pictureBox10_Click(object sender, EventArgs e)
        {
            if (txtragn.Text != "")
            {
                SqlConnection conn = new SqlConnection("Data Source=DESKTOP-J0M2Q6A\\SQLEXPRESS;Initial Catalog=nalandacollege;Integrated Security=True");
                conn.Open();
                SqlCommand cmd = new SqlCommand("Delete TeachersRegister where Reg_Number=@Reg_Number", conn);
                cmd.Parameters.AddWithValue("@Reg_Number", int.Parse(txtragn.Text));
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

        private void pictureBox11_Click(object sender, EventArgs e)
        {
            txtragn.Clear();
            txtfullname1.Clear();
            txtfullname2.Clear();
            txtnic.Clear();
            txtgender.Clear();
            txtstmn.Clear();
            txtAddress.Clear();
            txtemail.Clear();
            txtpws.Clear();
            txtskils.Clear();
            txtqualification.Clear();
            txtsub.Clear();
            txtragn.Focus();

            txtstmn.BackColor = System.Drawing.Color.White;
            txtnic.BackColor = System.Drawing.Color.White;

            checkBox1.Checked = false;
            checkBox2.Checked = false;
            checkBox3.Checked = false;
            checkBox5.Checked = false;
            checkBox6.Checked = false;
            checkBox9.Checked = false;

            // table
            SqlConnection conn = new SqlConnection("Data Source=DESKTOP-J0M2Q6A\\SQLEXPRESS;Initial Catalog=nalandacollege;Integrated Security=True");
            conn.Open();
            SqlDataAdapter sqlda = new SqlDataAdapter("SELECT * FROM TeachersRegister ", conn);
            DataTable dt = new DataTable();
            sqlda.Fill(dt);
            dataGridView1.DataSource = dt;
        }

        private void FormTeacherRegister_Load(object sender, EventArgs e)
        {
            panel8.Visible = true;

            // table
            SqlConnection conn = new SqlConnection("Data Source=DESKTOP-J0M2Q6A\\SQLEXPRESS;Initial Catalog=nalandacollege;Integrated Security=True");
            conn.Open();
            SqlDataAdapter sqlda = new SqlDataAdapter("SELECT * FROM TeachersRegister ", conn);
            DataTable dt = new DataTable();
            sqlda.Fill(dt);
            dataGridView1.DataSource = dt;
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

        private void pictureBox19_Click(object sender, EventArgs e)
        {
            FormTacherDashboard teachers = new FormTacherDashboard();
            teachers.Show();
            this.Hide();
        }

        private void pictureBox12_Click(object sender, EventArgs e)
        {
            if (txtragn.Text != "")
            {
                SqlConnection conn = new SqlConnection("Data Source=DESKTOP-J0M2Q6A\\SQLEXPRESS;Initial Catalog=nalandacollege;Integrated Security=True");
                conn.Open();
                SqlCommand cmd = new SqlCommand("Select * from TeachersRegister where Reg_Number=@Reg_Number", conn);
                cmd.Parameters.AddWithValue("@Reg_Number", int.Parse(txtragn.Text));
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);
                dataGridView1.DataSource = dt;
            }
            else
            {
                DialogResult d2 = MessageBox.Show(" Please Fill the Reg Number ", "Message", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }

            if (txtragn.Text != "")
            {
             // all textbox thu
            string Readregnumber = txtragn.Text.Trim();

            string constring = "Data Source=DESKTOP-J0M2Q6A\\SQLEXPRESS;Initial Catalog=nalandacollege;Integrated Security=True";
            string qury = "SELECT Name, Full_Name,   Date_Of_Birth,    NIC,   Gender,   Mobile_Number,     Address,    Email,   Previously_Worked_School,   Your_Subject,   Skills_You_Have,   Qualifications,   Entery_Day FROM TeachersRegister WHERE Reg_Number=@Reg_Number";
            using (SqlConnection con = new SqlConnection(constring))
            {
                SqlCommand cmd = new SqlCommand(qury, con);
                cmd.Parameters.AddWithValue("@Reg_Number", int.Parse(txtragn.Text));
                con.Open();
                SqlDataReader readre = cmd.ExecuteReader();
                if (readre.Read())
                {

                    txtfullname1.Text = readre["Name"].ToString();
                    txtfullname2.Text = readre["Full_Name"].ToString();
                    dateTimePicker1.Text = readre["Date_Of_Birth"].ToString();
                    txtnic.Text = readre["NIC"].ToString();
                    txtgender.Text = readre["Gender"].ToString();

                    txtstmn.Text = readre["Mobile_Number"].ToString();
                    txtAddress.Text = readre["Address"].ToString();
                    txtemail.Text = readre["Email"].ToString();

                    txtpws.Text = readre["Previously_Worked_School"].ToString();
                    txtsub.Text = readre["Your_Subject"].ToString();
                    txtskils.Text = readre["Skills_You_Have"].ToString();
                    txtqualification.Text = readre["Qualifications"].ToString();
                    dateTimePicker2.Text = readre["Entery_Day"].ToString();

                  



                }
                else
                {
                    txtfullname1.Text = string.Empty;
                    txtfullname2.Text = string.Empty;
                    dateTimePicker1.Text = string.Empty;
                    txtnic.Text = string.Empty;
                    txtgender.Text = string.Empty;

                    txtstmn.Text = string.Empty;
                    txtAddress.Text = string.Empty;
                    txtemail.Text = string.Empty;

                    txtpws.Text = string.Empty;
                    txtsub.Text = string.Empty;
                    txtskils.Text = string.Empty;
                    txtqualification.Text = string.Empty;
                    dateTimePicker2.Text = string.Empty;

                    dateTimePicker2.Text = string.Empty;

                    MessageBox.Show("No Matching Date Found", "Message", MessageBoxButtons.OK, MessageBoxIcon.Error);

                }
            }
            }
            else 
            {
                 DialogResult d2 = MessageBox.Show(" Please Fill the Reg Number ", "Message", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }

        }

        private void txtstmn_TextChanged(object sender, EventArgs e)
        {
            Regex r = new Regex(@"^[0-9]{10}$");
            if (r.IsMatch(txtstmn.Text))
            {
                txtstmn.BackColor=System.Drawing.Color.LightGreen;
            }
            else 
            {
                txtstmn.BackColor = System.Drawing.Color.OrangeRed;
            }
        }

        private void txtnic_TextChanged(object sender, EventArgs e)
        {
            Regex r = new Regex(@"^[0-9]{12}$");
            if (r.IsMatch(txtnic.Text))
            {
                txtnic.BackColor = System.Drawing.Color.LightGreen;
            }
            else
            {
                txtnic.BackColor = System.Drawing.Color.OrangeRed;
            }
        }

        private void panel6_Paint(object sender, PaintEventArgs e)
        {

        }

        private void button3_Click(object sender, EventArgs e)
        {
            // table
            SqlConnection conn = new SqlConnection("Data Source=DESKTOP-J0M2Q6A\\SQLEXPRESS;Initial Catalog=nalandacollege;Integrated Security=True");
            conn.Open();
            SqlDataAdapter sqlda = new SqlDataAdapter("SELECT * FROM TeachersRegister ", conn);
            DataTable dt = new DataTable();
            sqlda.Fill(dt);
            dataGridView1.DataSource = dt;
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

        private void pictureBox4_Click(object sender, EventArgs e)
        {
            FormAdminDashboard admindashboard = new FormAdminDashboard();
            admindashboard.Show();
            this.Hide();
        }
    }
}
