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
    public partial class Form12mathsEnglish : Form
    {
        public Form12mathsEnglish()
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
            FormClassfor12to13english dahboard = new FormClassfor12to13english();
            dahboard.Show();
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

        private void label22_Click(object sender, EventArgs e)
        {

        }

        private void label21_Click(object sender, EventArgs e)
        {

        }

        private void pictureBox12_Click(object sender, EventArgs e)
        {
            if (txtragn.Text != "")
            {
                SqlConnection conn = new SqlConnection("Data Source=DESKTOP-J0M2Q6A\\SQLEXPRESS;Initial Catalog=nalandacollege;Integrated Security=True");
                conn.Open();
                SqlCommand cmd = new SqlCommand("Select * from StudentMaths12to13english where Reg_Number=@Reg_Number", conn);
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
            string qury = "SELECT Name, Full_Name,   Date_Of_Birth,    Student_Gender,   Student_Mobile_Number,   Address,     Email,    Student_WhatsApp_Number,   Guardian,   Guardian_Full_Name,   NIC,   Mobile_Number,   Home_Number,   English,  Sinhala,   Maths,    History,  Buddhism,  Bacut_01,  Bacut_02,   Bacut_03,  Science,  Entering_Score,   Grade,  Subject_01,  Subject_02,  Subject_03,  Subject_04,   Subject_05,  Entery_Day FROM StudentMaths12to13english WHERE Reg_Number=@Reg_Number";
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
                    txtwnuber1.Text = readre["Address"].ToString();
                    txtAddress.Text = readre["Email"].ToString();
                    txtemail.Text = readre["Student_WhatsApp_Number"].ToString();

                    comboGuardian.Text = readre["Guardian"].ToString();
                    txtGuardianname.Text = readre["Guardian_Full_Name"].ToString();
                    txtgnic.Text = readre["NIC"].ToString();
                    txtguardiannumber.Text = readre["Mobile_Number"].ToString();
                    txthomn.Text = readre["Home_Number"].ToString();

                    txten.Text = readre["English"].ToString();
                    txtsin.Text = readre["Sinhala"].ToString();
                    txtmaths.Text = readre["Maths"].ToString();
                    txthis.Text = readre["History"].ToString();
                    txtbu.Text = readre["Buddhism"].ToString();

                    txtg1.Text = readre["Bacut_01"].ToString();
                    txtg2.Text = readre["Bacut_02"].ToString();
                    txtg3.Text = readre["Bacut_03"].ToString();
                    txtsc.Text = readre["Science"].ToString();

                    txtes.Text = readre["Entering_Score"].ToString();

                    txtgrade.Text = readre["Grade"].ToString();

                    comboSJ1.Text = readre["Subject_01"].ToString();
                    comboSJ2.Text = readre["Subject_02"].ToString();
                    comboSJ3.Text = readre["Subject_03"].ToString();
                    comboSJ4.Text = readre["Subject_04"].ToString();
                    comboSJ5.Text = readre["Subject_05"].ToString();

                    dateTimePicker2.Text = readre["Entery_Day"].ToString();



                }
                else
                {
                    txtfullname1.Text = string.Empty;
                    txtfullname2.Text = string.Empty;
                    dateTimePicker1.Text = string.Empty;
                    txtgender.Text = string.Empty;
                    txtstmn.Text = string.Empty;
                    txtwnuber1.Text = string.Empty;
                    txtAddress.Text = string.Empty;
                    txtemail.Text = string.Empty;

                    comboGuardian.Text = string.Empty;
                    txtGuardianname.Text = string.Empty;
                    txtgnic.Text = string.Empty;
                    txtguardiannumber.Text = string.Empty;
                    txthomn.Text = string.Empty;

                    txten.Text = string.Empty;
                    txtsin.Text = string.Empty;
                    txtmaths.Text = string.Empty;
                    txthis.Text = string.Empty;
                    txtbu.Text = string.Empty;

                    txtg1.Text = string.Empty;
                    txtg1.Text = string.Empty;
                    txtg3.Text = string.Empty;
                    txtsc.Text = string.Empty;

                    txtes.Text = string.Empty;

                    txtgrade.Text = string.Empty;

                    comboSJ1.Text = string.Empty;
                    comboSJ2.Text = string.Empty;
                    comboSJ3.Text = string.Empty;
                    comboSJ4.Text = string.Empty;
                    comboSJ5.Text = string.Empty;

                    dateTimePicker2.Text = string.Empty;

                    MessageBox.Show("No Matching Date Found", "Message", MessageBoxButtons.OK, MessageBoxIcon.Error);

                }

            }
        }

        private void label15_Click(object sender, EventArgs e)
        {

        }

        private void pictureBox11_Click(object sender, EventArgs e)
        {
            SqlConnection conn = new SqlConnection("Data Source=DESKTOP-J0M2Q6A\\SQLEXPRESS;Initial Catalog=nalandacollege;Integrated Security=True");
            conn.Open();
            SqlDataAdapter sqlda = new SqlDataAdapter("SELECT * FROM StudentMaths12to13english ", conn);
            DataTable dt = new DataTable();
            sqlda.Fill(dt);
            dataGridView1.DataSource = dt;

            txtragn.Clear();
            txtfullname1.Clear();
            txtfullname2.Clear();
            txtgender.Clear();
            txtstmn.Clear();
            txtwnuber1.Clear();
            txtAddress.Clear();
            txtemail.Clear();
            comboGuardian.Text = " ";
            txtGuardianname.Clear();
            txtgnic.Clear();
            txtguardiannumber.Clear();
            txthomn.Clear();
            txtgrade.Clear();

            txten.Clear();
            txtsin.Clear();
            txtmaths.Clear();
            txthis.Clear();
            txtbu.Clear();
            txtg1.Clear();
            txtg2.Clear();
            txtg3.Clear();
            txtes.Clear();
            txtsc.Clear();

            comboSJ1.Text = "  ";
            comboSJ2.Text = "  ";
            comboSJ3.Text = "  ";
            comboSJ4.Text = "  ";
            comboSJ5.Text = "  ";

            radioButton1.Checked = false;
            radioButton2.Checked = false;
            radioButton3.Checked = false;
            radioButton4.Checked = false;

            txtstmn.BackColor = System.Drawing.Color.White;
            txtwnuber1.BackColor = System.Drawing.Color.White;
            txtgnic.BackColor = System.Drawing.Color.White;
            txtguardiannumber.BackColor = System.Drawing.Color.White;
            txthomn.BackColor = System.Drawing.Color.White;

            txtragn.Focus();
        }

        private void label20_Click(object sender, EventArgs e)
        {

        }

        private void pictureBox10_Click(object sender, EventArgs e)
        {
            if (txtragn.Text != "")
            {
                SqlConnection conn = new SqlConnection("Data Source=DESKTOP-J0M2Q6A\\SQLEXPRESS;Initial Catalog=nalandacollege;Integrated Security=True");
                conn.Open();
                SqlCommand cmd = new SqlCommand("Delete StudentMaths12to13english where Reg_Number=@Reg_Number", conn);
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

        private void label19_Click(object sender, EventArgs e)
        {

        }

        private void pictureBox9_Click(object sender, EventArgs e)
        {
            if (txtragn.Text != "" && txtfullname1.Text != "" && txtfullname2.Text != "" && txtgender.Text != "" && txtstmn.Text != "" && txtwnuber1.Text != "" && txtguardiannumber.Text != "" && txthomn.Text != "" && comboSJ5.Text != "" && comboSJ3.Text != "" && txten.Text != "" && txthis.Text != "")
            {
                SqlConnection conn = new SqlConnection("Data Source=DESKTOP-J0M2Q6A\\SQLEXPRESS;Initial Catalog=nalandacollege;Integrated Security=True");
                conn.Open();

                SqlCommand cmd = new SqlCommand("UPDATE StudentMaths12to13english SET  Name=@Name , Full_Name=@Full_Name ,  Date_Of_Birth=@Date_Of_Birth , Student_Gender=@Student_Gender , Student_Mobile_Number=@Student_Mobile_Number , Address=@Address ,  Email=@Email ,  Student_WhatsApp_Number=@Student_WhatsApp_Number , Guardian=@Guardian ,  Guardian_Full_Name=@Guardian_Full_Name , NIC=@NIC ,Mobile_Number=@Mobile_Number ,Home_Number=@Home_Number , English=@English , Sinhala=@Sinhala , Maths=@Maths , History=@History , Buddhism=@Buddhism  , Bacut_01=@Bacut_01 , Bacut_02=@Bacut_02 , Bacut_03=@Bacut_03 ,  Science=@Science ,   Entering_Score=@Entering_Score   , Grade=@Grade , Subject_01=@Subject_01 ,  Subject_02=@Subject_02 , Subject_03=@Subject_03 ,Subject_04=@Subject_04 , Subject_05=@Subject_05 , Entery_Day=@Entery_Day WHERE Reg_Number=@Reg_Number  ", conn);
                cmd.Parameters.AddWithValue("@Reg_Number", int.Parse(txtragn.Text));
                cmd.Parameters.AddWithValue("@Name", txtfullname1.Text);
                cmd.Parameters.AddWithValue("@Full_Name", txtfullname2.Text);
                cmd.Parameters.AddWithValue("@Date_Of_Birth", dateTimePicker1.Text);
                cmd.Parameters.AddWithValue("@Student_Gender", txtgender.Text);
                cmd.Parameters.AddWithValue("@Student_Mobile_Number", txtstmn.Text);
                cmd.Parameters.AddWithValue("@Address", txtAddress.Text);
                cmd.Parameters.AddWithValue("@Email", txtemail.Text);
                cmd.Parameters.AddWithValue("@Student_WhatsApp_Number", txtwnuber1.Text);
                cmd.Parameters.AddWithValue("@Guardian", comboGuardian.Text);
                cmd.Parameters.AddWithValue("@Guardian_Full_Name", txtGuardianname.Text);
                cmd.Parameters.AddWithValue("@NIC", txtgnic.Text);
                cmd.Parameters.AddWithValue("@Mobile_Number", txtguardiannumber.Text);
                cmd.Parameters.AddWithValue("@Home_Number", txthomn.Text);

                cmd.Parameters.AddWithValue("@English", txten.Text);
                cmd.Parameters.AddWithValue("@Sinhala", txtsin.Text);
                cmd.Parameters.AddWithValue("@Maths", txtmaths.Text);
                cmd.Parameters.AddWithValue("@History", txthis.Text);
                cmd.Parameters.AddWithValue("@Buddhism", txtbu.Text);
                cmd.Parameters.AddWithValue("@Bacut_01", txtg1.Text);
                cmd.Parameters.AddWithValue("@Bacut_02", txtg2.Text);
                cmd.Parameters.AddWithValue("@Bacut_03", txtg3.Text);
                cmd.Parameters.AddWithValue("@Science", txtsc.Text);
                cmd.Parameters.AddWithValue("@Entering_Score", txtes.Text);

                cmd.Parameters.AddWithValue("@Grade", txtgrade.Text);

                cmd.Parameters.AddWithValue("@Subject_01", comboSJ1.Text);
                cmd.Parameters.AddWithValue("@Subject_02", comboSJ2.Text);
                cmd.Parameters.AddWithValue("@Subject_03", comboSJ3.Text);
                cmd.Parameters.AddWithValue("@Subject_04", comboSJ4.Text);
                cmd.Parameters.AddWithValue("@Subject_05", comboSJ5.Text);

                cmd.Parameters.AddWithValue("@Entery_Day", dateTimePicker2.Text);

                cmd.ExecuteNonQuery();
                conn.Close();
                DialogResult d1 = MessageBox.Show(" Student Data Update Successful ", "Resgistration Complete", MessageBoxButtons.OK, MessageBoxIcon.Information);
                if (d1 == DialogResult.OK)
                {
                    txtragn.Clear();
                    txtfullname1.Clear();
                    txtfullname2.Clear();
                    txtgender.Clear();
                    txtstmn.Clear();
                    txtwnuber1.Clear();
                    txtAddress.Clear();
                    txtemail.Clear();
                    comboGuardian.Text = " ";
                    txtGuardianname.Clear();
                    txtgnic.Clear();
                    txtguardiannumber.Clear();
                    txthomn.Clear();
                    txtgrade.Clear();

                    txten.Clear();
                    txtsin.Clear();
                    txtmaths.Clear();
                    txthis.Clear();
                    txtbu.Clear();
                    txtg1.Clear();
                    txtg2.Clear();
                    txtg3.Clear();
                    txtes.Clear();
                    txtsc.Clear();

                    comboSJ1.Text = "  ";
                    comboSJ2.Text = "  ";
                    comboSJ3.Text = "  ";
                    comboSJ4.Text = "  ";
                    comboSJ5.Text = "  ";

                    radioButton1.Checked = false;
                    radioButton2.Checked = false;
                    radioButton3.Checked = false;
                    radioButton4.Checked = false;

                    txtragn.Focus();

                }
            }
            else
            {
                DialogResult d2 = MessageBox.Show(" Please Fill the Empty Textbox ", "Message", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void label18_Click(object sender, EventArgs e)
        {

        }

        private void pictureBox8_Click(object sender, EventArgs e)
        {
            if (txtragn.Text != "" && txtfullname1.Text != "" && txtfullname2.Text != "" && txtgender.Text != "" && txtstmn.Text != "" && txtwnuber1.Text != "" && txtguardiannumber.Text != "" && txthomn.Text != "" && comboSJ5.Text != "" && comboSJ3.Text != "" && txten.Text != "" && txthis.Text != "")
            {
                SqlConnection con = new SqlConnection("Data Source=DESKTOP-J0M2Q6A\\SQLEXPRESS;Initial Catalog=nalandacollege;Integrated Security=True");
                con.Open();
                SqlCommand cmdtochack = new SqlCommand("Select Convert(Varchar(10),Reg_Number) from StudentMaths12to13english where Convert(Varchar(10),Reg_Number)='" + txtragn.Text + "' ", con);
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
                    SqlCommand cmd = new SqlCommand(" INSERT INTO StudentMaths12to13english  VALUES (@Reg_Number , @Name , @Full_Name , @Date_Of_Birth ,@Student_Gender ,@Student_Mobile_Number ,@Address ,@Email ,@Student_WhatsApp_Number ,@Guardian ,@Guardian_Full_Name ,@NIC ,@Mobile_Number ,@Home_Number ,@English ,@Sinhala ,@Maths ,@History ,@Buddhism ,@Bacut_01 ,@Bacut_02 ,@Bacut_03 , @Science ,@Entering_Score ,@Grade ,@Subject_01 ,@Subject_02 ,@Subject_03 ,@Subject_04 ,@Subject_05,@Entery_Day)", con);
                    cmd.Parameters.AddWithValue("@Reg_Number", int.Parse(txtragn.Text));
                    cmd.Parameters.AddWithValue("@Name", txtfullname1.Text);
                    cmd.Parameters.AddWithValue("@Full_Name", txtfullname2.Text);
                    cmd.Parameters.AddWithValue("@Date_Of_Birth", dateTimePicker1.Text);
                    cmd.Parameters.AddWithValue("@Student_Gender", txtgender.Text);
                    cmd.Parameters.AddWithValue("@Student_Mobile_Number", txtstmn.Text);
                    cmd.Parameters.AddWithValue("@Address", txtAddress.Text);
                    cmd.Parameters.AddWithValue("@Email", txtemail.Text);
                    cmd.Parameters.AddWithValue("@Student_WhatsApp_Number", txtwnuber1.Text);
                    cmd.Parameters.AddWithValue("@Guardian", comboGuardian.Text);
                    cmd.Parameters.AddWithValue("@Guardian_Full_Name", txtGuardianname.Text);
                    cmd.Parameters.AddWithValue("@NIC", txtgnic.Text);
                    cmd.Parameters.AddWithValue("@Mobile_Number", txtguardiannumber.Text);
                    cmd.Parameters.AddWithValue("@Home_Number", txthomn.Text);

                    cmd.Parameters.AddWithValue("@English", txten.Text);
                    cmd.Parameters.AddWithValue("@Sinhala", txtsin.Text);
                    cmd.Parameters.AddWithValue("@Maths", txtmaths.Text);
                    cmd.Parameters.AddWithValue("@History", txthis.Text);
                    cmd.Parameters.AddWithValue("@Buddhism", txtbu.Text);
                    cmd.Parameters.AddWithValue("@Bacut_01", txtg1.Text);
                    cmd.Parameters.AddWithValue("@Bacut_02", txtg2.Text);
                    cmd.Parameters.AddWithValue("@Bacut_03", txtg3.Text);
                    cmd.Parameters.AddWithValue("@Science", txtsc.Text);
                    cmd.Parameters.AddWithValue("@Entering_Score", txtes.Text);

                    cmd.Parameters.AddWithValue("@Grade", txtgrade.Text);

                    cmd.Parameters.AddWithValue("@Subject_01", comboSJ1.Text);
                    cmd.Parameters.AddWithValue("@Subject_02", comboSJ2.Text);
                    cmd.Parameters.AddWithValue("@Subject_03", comboSJ3.Text);
                    cmd.Parameters.AddWithValue("@Subject_04", comboSJ4.Text);
                    cmd.Parameters.AddWithValue("@Subject_05", comboSJ5.Text);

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
                        txtwnuber1.Clear();
                        txtAddress.Clear();
                        txtemail.Clear();
                        comboGuardian.Text = " ";
                        txtGuardianname.Clear();
                        txtgnic.Clear();
                        txtguardiannumber.Clear();
                        txthomn.Clear();
                        txtgrade.Clear();

                        txten.Clear();
                        txtsin.Clear();
                        txtmaths.Clear();
                        txthis.Clear();
                        txtbu.Clear();
                        txtg1.Clear();
                        txtg2.Clear();
                        txtg3.Clear();
                        txtes.Clear();
                        txtsc.Clear();

                        comboSJ1.Text = "  ";
                        comboSJ2.Text = "  ";
                        comboSJ3.Text = "  ";
                        comboSJ4.Text = "  ";
                        comboSJ5.Text = "  ";

                        radioButton1.Checked = false;
                        radioButton2.Checked = false;
                        radioButton3.Checked = false;
                        radioButton4.Checked = false;

                        txtragn.Focus();

                    }
                    con.Close();
                }
            }
            else
            {
                DialogResult d2 = MessageBox.Show(" Please Fill the Empty Textbox ", "Message", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void Form12mathsEnglish_Load(object sender, EventArgs e)
        {
            panel8.Visible = true;
            // table
            SqlConnection conn = new SqlConnection("Data Source=DESKTOP-J0M2Q6A\\SQLEXPRESS;Initial Catalog=nalandacollege;Integrated Security=True");
            conn.Open();
            SqlDataAdapter sqlda = new SqlDataAdapter("SELECT * FROM StudentMaths12to13english ", conn);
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

        private void panel1_Paint(object sender, PaintEventArgs e)
        {
           
        }

        private void btnview_Click(object sender, EventArgs e)
        {
            // table
            SqlConnection conn = new SqlConnection("Data Source=DESKTOP-J0M2Q6A\\SQLEXPRESS;Initial Catalog=nalandacollege;Integrated Security=True");
            conn.Open();
            SqlDataAdapter sqlda = new SqlDataAdapter("SELECT * FROM StudentMaths12to13english ", conn);
            DataTable dt = new DataTable();
            sqlda.Fill(dt);
            dataGridView1.DataSource = dt;
        }

        private void radioButton3_CheckedChanged(object sender, EventArgs e)
        {
            txtgrade.Text = "Grade 12";
        }

        private void radioButton4_CheckedChanged(object sender, EventArgs e)
        {
            txtgrade.Text = "Grade 13";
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

        private void txtwnuber1_TextChanged(object sender, EventArgs e)
        {
            //student whatsapp number
            Regex wp = new Regex(@"^[0-9]{10}$");
            if (wp.IsMatch(txtwnuber1.Text))
            {
                txtwnuber1.BackColor = System.Drawing.Color.LightGreen;
            }
            else
            {
                txtwnuber1.BackColor = System.Drawing.Color.OrangeRed;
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
