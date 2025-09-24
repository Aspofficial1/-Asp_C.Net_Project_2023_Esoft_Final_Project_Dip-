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
    public partial class FormStudentAddFor6S : Form
    {
        public FormStudentAddFor6S()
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

        private void pictureBox19_Click(object sender, EventArgs e)
        {
            FormStudent6to9 student6to9dash = new FormStudent6to9();
            student6to9dash.Show();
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

        private void radioButton1_CheckedChanged(object sender, EventArgs e)
        {
            txtgender.Text = "Male";
        }

        private void radioButton2_CheckedChanged(object sender, EventArgs e)
        {
            txtgender.Text = "Female";
        }

        private void radioButton3_CheckedChanged(object sender, EventArgs e)
        {
            txtgrade.Text = "Grade 6";
        }

        private void radioButton4_CheckedChanged(object sender, EventArgs e)
        {
            txtgrade.Text = "Grade 7";
        }

        private void radioButton5_CheckedChanged(object sender, EventArgs e)
        {
            txtgrade.Text = "Grade 8";
        }

        private void radioButton6_CheckedChanged(object sender, EventArgs e)
        {
            txtgrade.Text = "Grade 9";
        }

        private void radioButton7_CheckedChanged(object sender, EventArgs e)
        {
            txtgrade.Text = "Grade 10";
        }

        private void radioButton8_CheckedChanged(object sender, EventArgs e)
        {
            txtgrade.Text = "Grade 11";
        }

        private void pictureBox8_Click(object sender, EventArgs e)
        {
            if (txtragn.Text != "" && txtfullname1.Text != "" && txtfullname2.Text != "" && txtgender.Text != "" && txtstmn.Text != "" && txtwn.Text != "" && txtAddress.Text != "" && txtemail.Text != "" && comboGuardian.Text != "" && txtGuardianname.Text != "" && txtgnic.Text != "" && txtguardiannumber.Text != "" && txthomn.Text != "" && txtgrade.Text != "")
            {
                SqlConnection con = new SqlConnection("Data Source=DESKTOP-J0M2Q6A\\SQLEXPRESS;Initial Catalog=nalandacollege;Integrated Security=True");
                con.Open();
                SqlCommand cmdtochack = new SqlCommand("Select Convert(Varchar(10),Reg_Number) from StudentResgister6to11 where Convert(Varchar(10),Reg_Number)='" + txtragn.Text + "' ", con);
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
                    SqlCommand cmd = new SqlCommand("INSERT INTO StudentResgister6to11 VALUES (@Reg_Number,@Name,@Full_Name,@Date_Of_Birth,@Student_Gender,@Student_Mobile_Number,@Student_WhatsApp_Number,@Address,@Email,@Guardian,@Guardian_Full_Name,@NIC,@Mobile_Number,@Home_Number,@Grade,@Entery_Day) ", con);
                    cmd.Parameters.AddWithValue("@Reg_Number", int.Parse(txtragn.Text));
                    cmd.Parameters.AddWithValue("@Name", txtfullname1.Text);
                    cmd.Parameters.AddWithValue("@Full_Name", txtfullname2.Text);
                    cmd.Parameters.AddWithValue("@Date_Of_Birth", dateTimePicker1.Text);
                    cmd.Parameters.AddWithValue("@Student_Gender", txtgender.Text);
                    cmd.Parameters.AddWithValue("@Student_Mobile_Number", int.Parse(txtstmn.Text));
                    cmd.Parameters.AddWithValue("@Student_WhatsApp_Number", int.Parse(txtwn.Text));
                    cmd.Parameters.AddWithValue("@Address", txtAddress.Text);
                    cmd.Parameters.AddWithValue("@Email", txtemail.Text);
                    cmd.Parameters.AddWithValue("@Guardian", comboGuardian.Text);
                    cmd.Parameters.AddWithValue("@Guardian_Full_Name", txtGuardianname.Text);
                    cmd.Parameters.AddWithValue("@NIC", txtgnic.Text);
                    cmd.Parameters.AddWithValue("@Mobile_Number", int.Parse(txtguardiannumber.Text));
                    cmd.Parameters.AddWithValue("@Home_Number", int.Parse(txthomn.Text));
                    cmd.Parameters.AddWithValue("@Grade", txtgrade.Text);
                    cmd.Parameters.AddWithValue("@Entery_Day", dateTimePicker2.Text);
                    cmd.ExecuteNonQuery();
                    DialogResult d1 = MessageBox.Show("New Student adding Successful ", "Resgistration Complete", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    if (d1 == DialogResult.OK)
                    {
                        txtragn.Clear();
                        txtfullname1.Clear();
                        txtfullname2.Clear();
                        txtgender.Clear();
                        txtstmn.Clear();
                        txtwn.Clear();
                        txtAddress.Clear();
                        txtemail.Clear();
                        comboGuardian.Text = " ";
                        txtGuardianname.Clear();
                        txtgnic.Clear();
                        txtguardiannumber.Clear();
                        txthomn.Clear();
                        txtgrade.Clear();
                        radioButton1.Checked = false;
                        radioButton2.Checked = false;
                        radioButton3.Checked = false;
                        radioButton4.Checked = false;
                        radioButton5.Checked = false;
                        radioButton6.Checked = false;
                        radioButton7.Checked = false;
                        radioButton8.Checked = false;
                        txtragn.Focus();

                    }
                    con.Close();
                }
            
            }
            else 
            {
                DialogResult d2 = MessageBox.Show(" Please Fill the Empty Textbox " , "Message" , MessageBoxButtons.OK , MessageBoxIcon.Warning);
            }
            

        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            timer1.Enabled = true;
            progressBar1.Increment(1);
            if (progressBar1.Value == 20)
            {
                timer1.Enabled = false;
                panel7.Visible = false;
            }
        }

        private void pictureBox24_Click(object sender, EventArgs e)
        {
            panel7.Visible = false;
        }

        private void pictureBox12_Click(object sender, EventArgs e)
        {
            if (txtragn.Text != "")
            {
                SqlConnection conn = new SqlConnection("Data Source=DESKTOP-J0M2Q6A\\SQLEXPRESS;Initial Catalog=nalandacollege;Integrated Security=True");
                conn.Open();
                SqlCommand cmd = new SqlCommand("Select * from StudentResgister6to11 where Reg_Number=@Reg_Number", conn);
                cmd.Parameters.AddWithValue("@Reg_Number", int.Parse(txtragn.Text));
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
            string Readregnumber = txtragn.Text.Trim();

            string constring = "Data Source=DESKTOP-J0M2Q6A\\SQLEXPRESS;Initial Catalog=nalandacollege;Integrated Security=True";
            string qury = "SELECT Name,Full_Name,Date_Of_Birth,Student_Gender,Student_Mobile_Number,Student_WhatsApp_Number,Address,Email,Guardian,Guardian_Full_Name,NIC,Mobile_Number,Home_Number,Grade,Entery_Day  FROM StudentResgister6to11 WHERE Reg_Number=@Reg_Number";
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
                    txtgender.Text = readre["Student_Gender"].ToString();
                    txtstmn.Text = readre["Student_Mobile_Number"].ToString();
                    txtwn.Text = readre["Student_WhatsApp_Number"].ToString();
                    txtAddress.Text = readre["Address"].ToString();
                    txtemail.Text = readre["Email"].ToString();

                    comboGuardian.Text = readre["Guardian"].ToString();
                    txtGuardianname.Text = readre["Guardian_Full_Name"].ToString();
                    txtgnic.Text = readre["NIC"].ToString();
                    txtguardiannumber.Text = readre["Mobile_Number"].ToString();
                    txthomn.Text = readre["Home_Number"].ToString();
                    txtgrade.Text = readre["Grade"].ToString();
                    dateTimePicker2.Text = readre["Entery_Day"].ToString();

                }
                else
                {
                    txtfullname1.Text = string.Empty;
                    txtfullname2.Text = string.Empty;
                    dateTimePicker1.Text = string.Empty;
                    txtgender.Text = string.Empty;
                    txtstmn.Text = string.Empty;
                    txtwn.Text = string.Empty;
                    txtAddress.Text = string.Empty;
                    txtemail.Text = string.Empty;

                    comboGuardian.Text = string.Empty;
                    txtGuardianname.Text = string.Empty;
                    txtgnic.Text = string.Empty;
                    txtguardiannumber.Text = string.Empty;
                    txthomn.Text = string.Empty;
                    txtgrade.Text = string.Empty;
                    dateTimePicker2.Text = string.Empty;

                    MessageBox.Show("No Matching Date Found","Message" , MessageBoxButtons.OK , MessageBoxIcon.Error);

                }

            }

        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {
            
        }

        private void pictureBox11_Click(object sender, EventArgs e)
        {
            // claer
            SqlConnection conn = new SqlConnection("Data Source=DESKTOP-J0M2Q6A\\SQLEXPRESS;Initial Catalog=nalandacollege;Integrated Security=True");
            conn.Open();
            SqlDataAdapter sqlda = new SqlDataAdapter("SELECT * FROM StudentResgister6to11 ", conn);
            DataTable dt = new DataTable();
            sqlda.Fill(dt);
            dataGridView1.DataSource = dt;
            txtragn.Clear();
            txtfullname1.Clear();
            txtfullname2.Clear();
            txtgender.Clear();
            txtstmn.Clear();
            txtwn.Clear();
            txtAddress.Clear();
            txtemail.Clear();
            comboGuardian.Text = " ";
            txtGuardianname.Clear();
            txtgnic.Clear();
            txtguardiannumber.Clear();
            txthomn.Clear();
            txtgrade.Clear();
            radioButton1.Checked = false;
            radioButton2.Checked = false;
            radioButton3.Checked = false;
            radioButton4.Checked = false;
            radioButton5.Checked = false;
            radioButton6.Checked = false;
            radioButton7.Checked = false;
            radioButton8.Checked = false;
            txtragn.Focus();

            txtstmn.BackColor = System.Drawing.Color.White;
            txtwn.BackColor = System.Drawing.Color.White;
            txtgnic.BackColor = System.Drawing.Color.White;
            txtguardiannumber.BackColor = System.Drawing.Color.White;
            txthomn.BackColor = System.Drawing.Color.White;
        }

        private void pictureBox10_Click(object sender, EventArgs e)
        {
            if (txtragn.Text != "")
            {
                SqlConnection conn = new SqlConnection("Data Source=DESKTOP-J0M2Q6A\\SQLEXPRESS;Initial Catalog=nalandacollege;Integrated Security=True");
                conn.Open();
                SqlCommand cmd = new SqlCommand("Delete StudentResgister6to11 where Reg_Number=@Reg_Number", conn);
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

        private void pictureBox9_Click(object sender, EventArgs e)
        {
            if (txtragn.Text != "" && txtfullname1.Text != "" && txtfullname2.Text != "" && txtgender.Text != "" && txtstmn.Text != "" && txtwn.Text != "" && txtAddress.Text != "" && txtemail.Text != "" && comboGuardian.Text != "" && txtGuardianname.Text != "" && txtgnic.Text != "" && txtguardiannumber.Text != "" && txthomn.Text != "" && txtgrade.Text != "")
            {
                SqlConnection con = new SqlConnection("Data Source=DESKTOP-J0M2Q6A\\SQLEXPRESS;Initial Catalog=nalandacollege;Integrated Security=True");
                con.Open();
                SqlCommand cmd = new SqlCommand("UPDATE StudentResgister6to11 SET   Name=@Name , Full_Name=@Full_Name , Date_Of_Birth=@Date_Of_Birth ,Student_Gender=@Student_Gender , Student_Mobile_Number=@Student_Mobile_Number , Student_WhatsApp_Number=@Student_WhatsApp_Number ,Address=@Address , Email=@Email , Guardian=@Guardian , Guardian_Full_Name=@Guardian_Full_Name , NIC=@NIC , Mobile_Number=@Mobile_Number , Home_Number=@Home_Number ,Grade=@Grade , Entery_Day=@Entery_Day  WHERE  Reg_Number=@Reg_Number ", con);
                cmd.Parameters.AddWithValue("@Reg_Number", int.Parse(txtragn.Text));
                cmd.Parameters.AddWithValue("@Name", txtfullname1.Text);
                cmd.Parameters.AddWithValue("@Full_Name", txtfullname2.Text);
                cmd.Parameters.AddWithValue("@Date_Of_Birth", dateTimePicker1.Text);
                cmd.Parameters.AddWithValue("@Student_Gender", txtgender.Text);
                cmd.Parameters.AddWithValue("@Student_Mobile_Number", int.Parse(txtstmn.Text));
                cmd.Parameters.AddWithValue("@Student_WhatsApp_Number", int.Parse(txtwn.Text));
                cmd.Parameters.AddWithValue("@Address", txtAddress.Text);
                cmd.Parameters.AddWithValue("@Email", txtemail.Text);
                cmd.Parameters.AddWithValue("@Guardian", comboGuardian.Text);
                cmd.Parameters.AddWithValue("@Guardian_Full_Name", txtGuardianname.Text);
                cmd.Parameters.AddWithValue("@NIC", txtgnic.Text);
                cmd.Parameters.AddWithValue("@Mobile_Number", int.Parse(txtguardiannumber.Text));
                cmd.Parameters.AddWithValue("@Home_Number", int.Parse(txthomn.Text));
                cmd.Parameters.AddWithValue("@Grade", txtgrade.Text);
                cmd.Parameters.AddWithValue("@Entery_Day", dateTimePicker2.Text);
                cmd.ExecuteNonQuery();
                DialogResult d1 = MessageBox.Show("Student Updata Successful ", "Resgistration Complete", MessageBoxButtons.OK, MessageBoxIcon.Information);
                if (d1 == DialogResult.OK)
                {
                    txtragn.Clear();
                    txtfullname1.Clear();
                    txtfullname2.Clear();
                    txtgender.Clear();
                    txtstmn.Clear();
                    txtwn.Clear();
                    txtAddress.Clear();
                    txtemail.Clear();
                    comboGuardian.Text = " ";
                    txtGuardianname.Clear();
                    txtgnic.Clear();
                    txtguardiannumber.Clear();
                    txthomn.Clear();
                    txtgrade.Clear();
                    txtragn.Focus();

                }
                con.Close();
            
            }
            else 
            {
                DialogResult d2 = MessageBox.Show(" Please Fill the Empty Textbox ", "Message", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void FormStudentAddFor6S_Load(object sender, EventArgs e)
        {
            SqlConnection conn = new SqlConnection("Data Source=DESKTOP-J0M2Q6A\\SQLEXPRESS;Initial Catalog=nalandacollege;Integrated Security=True");
            conn.Open();
            SqlDataAdapter sqlda = new SqlDataAdapter("SELECT * FROM StudentResgister6to11 ", conn);
            DataTable dt = new DataTable();
            sqlda.Fill(dt);
            dataGridView1.DataSource = dt;
            panel7.Visible = true;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            SqlConnection conn = new SqlConnection("Data Source=DESKTOP-J0M2Q6A\\SQLEXPRESS;Initial Catalog=nalandacollege;Integrated Security=True");
            conn.Open();
            SqlDataAdapter sqlda = new SqlDataAdapter("SELECT * FROM StudentResgister6to11 ", conn);
            DataTable dt = new DataTable();
            sqlda.Fill(dt);
            dataGridView1.DataSource = dt;
        }

        private void panel4_Paint(object sender, PaintEventArgs e)
        {

        }

        private void txtstmn_TextChanged(object sender, EventArgs e)
        {
            //student number
            Regex r = new Regex(@"^[0-9]{10}$");
            if (r.IsMatch(txtstmn.Text))
            {
                txtstmn.BackColor = System.Drawing.Color.LightGreen;
            }
            else
            {
                txtstmn.BackColor = System.Drawing.Color.OrangeRed;
            }


        }

        private void txtwn_TextChanged(object sender, EventArgs e)
        {
            //student whatsapp number
            Regex wp = new Regex(@"^[0-9]{10}$");
            if (wp.IsMatch(txtwn.Text))
            {
                txtwn.BackColor = System.Drawing.Color.LightGreen;
            }
            else
            {
                txtwn.BackColor = System.Drawing.Color.OrangeRed;
            }
        }

        private void txtgnic_TextChanged(object sender, EventArgs e)
        {

            //nic number
            Regex nic = new Regex(@"^[0-9]{12}$");
            if (nic.IsMatch(txtgnic.Text))
            {
                txtgnic.BackColor = System.Drawing.Color.LightGreen;
            }
            else
            {
                txtgnic.BackColor = System.Drawing.Color.OrangeRed;
            }
        }

        private void txtguardiannumber_TextChanged(object sender, EventArgs e)
        {
            //Gnumber Number
            Regex Gnumber = new Regex(@"^[0-9]{10}$");
            if (Gnumber.IsMatch(txtguardiannumber.Text))
            {
                txtguardiannumber.BackColor = System.Drawing.Color.LightGreen;
            }
            else
            {
                txtguardiannumber.BackColor = System.Drawing.Color.OrangeRed;
            }
        }

        private void txthomn_TextChanged(object sender, EventArgs e)
        {
            //home Number
            Regex homenumber = new Regex(@"^[0-9]{10}$");
            if (homenumber.IsMatch(txthomn.Text))
            {
                txthomn.BackColor = System.Drawing.Color.LightGreen;
            }
            else
            {
                txthomn.BackColor = System.Drawing.Color.OrangeRed;
            }

        }
    }
}
