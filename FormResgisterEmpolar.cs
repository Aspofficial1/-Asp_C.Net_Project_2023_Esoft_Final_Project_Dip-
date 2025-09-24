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
    public partial class FormResgisterEmpolar : Form
    {
        public FormResgisterEmpolar()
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

        private void button1_Click(object sender, EventArgs e)
        {
            if (checkBox1.Checked == true && checkBox2.Checked == true && checkBox3.Checked == true)
            {
                txtqualification.Text = "ICT Degree , Photoshop Degree and Microft 360 Degree";
            }
            else if (checkBox1.Checked == true && checkBox3.Checked == true)
            {
                txtqualification.Text = "ICT Degree and Microft 360 Degree";
            }
            else if (checkBox1.Checked == true && checkBox2.Checked == true)
            {
                txtqualification.Text = "ICT Degree and Photoshop Degree";
            }
            else if (checkBox3.Checked == true && checkBox2.Checked == true)
            {
                txtqualification.Text = "Microft 360 Degree And Photoshop Degree ";
            }
            else if (checkBox3.Checked == true && checkBox1.Checked == true)
            {
                txtqualification.Text = "Microft 360 Degree And ICT Degree ";
            }
            else if (checkBox2.Checked == true && checkBox3.Checked == true)
            {
                txtqualification.Text = "Photoshop Degree And Microft 360 Degree ";
            }

            
            else if (checkBox1.Checked == true)
            {
                txtqualification.Text = "Only ICT Degree";
            }
            else if (checkBox2.Checked == true)
            {
                txtqualification.Text = "Only Photoshop Degree";
            }
            else if (checkBox3.Checked == true)
            {
                txtqualification.Text = "Only Microft 360 Degree";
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

        private void pictureBox19_Click(object sender, EventArgs e)
        {
            FormAdminDashboard addmindash = new FormAdminDashboard();
            addmindash.Show();
            this.Hide();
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
            FormAdminDashboard admindash = new FormAdminDashboard();
            admindash.Show();
            this.Hide();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            if (checkBox11.Checked == true && checkBox12.Checked == true && checkBox13.Checked == true)
            {
                txtts.Text = "Knowlege of Microsft Office , Knowlege of PhotoShop and Knowlege of It";
            }
            else if (checkBox11.Checked == true && checkBox12.Checked == true)
            {
                txtts.Text = "Knowlege of Microsft Office and Knowlege of PhotoShop";
            }
            else if (checkBox11.Checked == true && checkBox13.Checked == true)
            {
                txtts.Text = "Knowlege of Microsft Office and Knowlege of It";
            }
            else if (checkBox12.Checked == true && checkBox13.Checked == true)
            {
                txtts.Text = "Knowlege of PhotoShop and Knowlege of It";
            }
            else if (checkBox11.Checked == true)
            {
                txtts.Text = "Knowlege of Microsft Office";
            }
            else if (checkBox12.Checked == true)
            {
                txtts.Text = "Knowlege of PhotoShop";
            }
            else if (checkBox13.Checked == true)
            {
                txtts.Text = "Knowlege of It";
            }

        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (checkBox5.Checked == true && checkBox6.Checked == true && checkBox8.Checked == true)
            {
                txtskils.Text = "Communication skills , Leadership skills And Problem-solving";
            }
            else if (checkBox5.Checked == true && checkBox6.Checked == true)
            {
                 txtskils.Text = "Communication skills And Leadership skills";
            }
            else if (checkBox5.Checked == true && checkBox8.Checked == true)
            {
                txtskils.Text = "Communication skills And Problem-solving";
            }
            else if (checkBox8.Checked == true && checkBox6.Checked == true)
            {
                txtskils.Text = "Problem-solving And Leadership skills";
            }
            else if (checkBox5.Checked == true)
            {
                txtskils.Text = "Communication skills";
            }
            else if (checkBox6.Checked == true)
            {
                txtskils.Text = "Problem-solving";
            }
            else if (checkBox8.Checked == true)
            {
                txtskils.Text = "Leadership skills";
            }
        }

        private void txtpwp_TextChanged(object sender, EventArgs e)
        {

        }

        private void pictureBox8_Click(object sender, EventArgs e)
        {
            if (txtragn.Text != "" && txtfullname1.Text != "" && txtfullname2.Text != "" && txtnic.Text != "" && txtstmn.Text != "" && txtpwp.Text != "")
            {
                SqlConnection con = new SqlConnection("Data Source=DESKTOP-J0M2Q6A\\SQLEXPRESS;Initial Catalog=nalandacollege;Integrated Security=True");
                con.Open();
                SqlCommand cmdtochack = new SqlCommand("Select Convert(Varchar(10),Reg_Number) from WokersResgister where Convert(Varchar(10),Reg_Number)='" + txtragn.Text + "' ", con);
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
                    SqlCommand cmd = new SqlCommand("INSERT INTO WokersResgister VALUES ( @Reg_Number , @Name ,@Full_Name , @Date_Of_Birth ,@NIC ,@Gender  ,  @Mobile_Number , @Address , @Email , @Previously_Worked_Place  ,@Work_Experience  , @Position ,  @Qualifications  , @Technology_Skills , @Soft_Skills , @Entery_Day )  ", con);
                    cmd.Parameters.AddWithValue("@Reg_Number", txtragn.Text);
                    cmd.Parameters.AddWithValue("@Name", txtfullname1.Text);
                    cmd.Parameters.AddWithValue("@Full_Name", txtfullname2.Text);
                    cmd.Parameters.AddWithValue("@Date_Of_Birth", dateTimePicker1.Text);
                    cmd.Parameters.AddWithValue("@NIC", txtnic.Text);
                    cmd.Parameters.AddWithValue("@Gender", txtgender.Text);
                    cmd.Parameters.AddWithValue("@Mobile_Number", txtstmn.Text);
                    cmd.Parameters.AddWithValue("@Address", txtAddress.Text);
                    cmd.Parameters.AddWithValue("@Email", txtemail.Text);
                    cmd.Parameters.AddWithValue("@Previously_Worked_Place", txtpwp.Text);
                    cmd.Parameters.AddWithValue("@Work_Experience", txtworkex.Text);
                    cmd.Parameters.AddWithValue("@Position", txtpostion.Text);
                    cmd.Parameters.AddWithValue("@Qualifications", txtqualification.Text);
                    cmd.Parameters.AddWithValue("@Technology_Skills", txtts.Text);
                    cmd.Parameters.AddWithValue("@Soft_Skills", txtskils.Text);
                    cmd.Parameters.AddWithValue("@Entery_Day", dateTimePicker2.Text);
                    cmd.ExecuteNonQuery();
                    DialogResult d1 = MessageBox.Show("Employee Adding Successful", "Message", MessageBoxButtons.OK, MessageBoxIcon.Information);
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
                        txtworkex.Clear();
                        txtpostion.Clear();
                        txtts.Clear();
                        txtskils.Clear();
                        txtpwp.Clear();
                        txtqualification.Clear();
                        checkBox1.Checked = false;
                        checkBox2.Checked = false;
                        checkBox3.Checked = false;
                       
                        checkBox5.Checked = false;
                        checkBox6.Checked = false;
                        checkBox11.Checked = false;
                        checkBox8.Checked = false;
                        checkBox12.Checked = false;
                        checkBox13.Checked = false;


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
            txtworkex.Clear();
            txtpostion.Clear();
            txtts.Clear();
            txtskils.Clear();
            txtpwp.Clear();
            txtqualification.Clear();
            checkBox1.Checked = false;
            checkBox2.Checked = false;
            checkBox3.Checked = false;
            
            checkBox5.Checked = false;
            checkBox6.Checked = false;
            checkBox11.Checked = false;
            checkBox8.Checked = false;
            checkBox12.Checked = false;
            checkBox13.Checked = false;

            txtnic.BackColor = System.Drawing.Color.White;
            txtstmn.BackColor = System.Drawing.Color.White;


            SqlConnection conn = new SqlConnection("Data Source=DESKTOP-J0M2Q6A\\SQLEXPRESS;Initial Catalog=nalandacollege;Integrated Security=True");
            conn.Open();
            SqlDataAdapter sqlda = new SqlDataAdapter("SELECT * FROM WokersResgister ", conn);
            DataTable dt = new DataTable();
            sqlda.Fill(dt);
            dataGridView1.DataSource = dt;
        }

        private void pictureBox9_Click(object sender, EventArgs e)
        {
            if (txtragn.Text != "" && txtfullname1.Text != "" && txtfullname2.Text != "" && txtnic.Text != "" && txtstmn.Text != "" && txtpwp.Text != "")
            {
                SqlConnection con = new SqlConnection("Data Source=DESKTOP-J0M2Q6A\\SQLEXPRESS;Initial Catalog=nalandacollege;Integrated Security=True");
                con.Open();
                SqlCommand cmd = new SqlCommand(" UPDATE WokersResgister SET Name=@Name ,Full_Name=@Full_Name , Date_Of_Birth=@Date_Of_Birth , NIC=@NIC ,Gender=@Gender ,Mobile_Number=@Mobile_Number ,Address=@Address ,Email=@Email ,Previously_Worked_Place=@Previously_Worked_Place ,Work_Experience=@Work_Experience, Position=@Position ,Qualifications=@Qualifications , Technology_Skills=@Technology_Skills ,Soft_Skills=@Soft_Skills ,  Entery_Day=@Entery_Day          WHERE Reg_Number=@Reg_Number ", con);
                cmd.Parameters.AddWithValue("@Reg_Number", txtragn.Text);
                cmd.Parameters.AddWithValue("@Name", txtfullname1.Text);
                cmd.Parameters.AddWithValue("@Full_Name", txtfullname2.Text);
                cmd.Parameters.AddWithValue("@Date_Of_Birth", dateTimePicker1.Text);
                cmd.Parameters.AddWithValue("@NIC", txtnic.Text);
                cmd.Parameters.AddWithValue("@Gender", txtgender.Text);
                cmd.Parameters.AddWithValue("@Mobile_Number", txtstmn.Text);
                cmd.Parameters.AddWithValue("@Address", txtAddress.Text);
                cmd.Parameters.AddWithValue("@Email", txtemail.Text);
                cmd.Parameters.AddWithValue("@Previously_Worked_Place", txtpwp.Text);
                cmd.Parameters.AddWithValue("@Work_Experience", txtworkex.Text);
                cmd.Parameters.AddWithValue("@Position", txtpostion.Text);
                cmd.Parameters.AddWithValue("@Qualifications", txtqualification.Text);
                cmd.Parameters.AddWithValue("@Technology_Skills", txtts.Text);
                cmd.Parameters.AddWithValue("@Soft_Skills", txtskils.Text);
                cmd.Parameters.AddWithValue("@Entery_Day", dateTimePicker2.Text);
                cmd.ExecuteNonQuery();
                DialogResult d1 = MessageBox.Show("Employee Data Update Successful", "Message", MessageBoxButtons.OK, MessageBoxIcon.Information);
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
                    txtworkex.Clear();
                    txtpostion.Clear();
                    txtts.Clear();
                    txtskils.Clear();
                    txtpwp.Clear();
                    txtqualification.Clear();
                    checkBox1.Checked = false;
                    checkBox2.Checked = false;
                    checkBox3.Checked = false;
                   
                    checkBox5.Checked = false;
                    checkBox6.Checked = false;
                    checkBox11.Checked = false;
                    checkBox8.Checked = false;
                    checkBox12.Checked = false;
                    checkBox13.Checked = false;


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
                SqlCommand cmd = new SqlCommand("Delete WokersResgister where Reg_Number=@Reg_Number", conn);
                cmd.Parameters.AddWithValue("@Reg_Number", txtragn.Text);
                cmd.ExecuteNonQuery();
                conn.Close();
                MessageBox.Show("Delete the Employee Data Successful", "Message", MessageBoxButtons.OK, MessageBoxIcon.Information);
                txtragn.Clear();
                txtragn.Focus();
            }
            else
            {
                DialogResult d2 = MessageBox.Show(" Please Fill the Reg Number ", "Message", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void FormResgisterEmpolar_Load(object sender, EventArgs e)
        {
            panel9.Visible = true;

            SqlConnection conn = new SqlConnection("Data Source=DESKTOP-J0M2Q6A\\SQLEXPRESS;Initial Catalog=nalandacollege;Integrated Security=True");
            conn.Open();
            SqlDataAdapter sqlda = new SqlDataAdapter("SELECT * FROM WokersResgister ", conn);
            DataTable dt = new DataTable();
            sqlda.Fill(dt);
            dataGridView1.DataSource = dt;

        }

        private void pictureBox24_Click(object sender, EventArgs e)
        {
            panel9.Enabled = false;
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            timer1.Enabled = true;
            progressBar1.Increment(1);
            if(progressBar1.Value == 20)
            {
                panel9.Visible = false;

            }
        }

        private void pictureBox12_Click(object sender, EventArgs e)
        {
            if (txtragn.Text != "")
            {
                SqlConnection conn = new SqlConnection("Data Source=DESKTOP-J0M2Q6A\\SQLEXPRESS;Initial Catalog=nalandacollege;Integrated Security=True");
                conn.Open();
                SqlCommand cmd = new SqlCommand("Select*FROM WokersResgister WHERE Reg_Number=@Reg_Number", conn);
                cmd.Parameters.AddWithValue("@Reg_Number",int.Parse(txtragn.Text));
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
            string qury = "SELECT  Name,   Full_Name,  Date_Of_Birth, NIC ,Gender , Mobile_Number , Address, Email ,Previously_Worked_Place, Work_Experience,Position ,  Qualifications, Technology_Skills,  Soft_Skills, Entery_Day                   FROM  WokersResgister WHERE Reg_Number=@Reg_Number   ";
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

                    txtpwp.Text = readre["Previously_Worked_Place"].ToString();
                    txtworkex.Text = readre["Work_Experience"].ToString();
                    txtpostion.Text = readre["Position"].ToString();

                    txtqualification.Text = readre["Qualifications"].ToString();
                    txtts.Text = readre["Technology_Skills"].ToString();
                    txtskils.Text = readre["Soft_Skills"].ToString();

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

                    txtpwp.Text = string.Empty;
                    txtworkex.Text = string.Empty;
                    txtpostion.Text = string.Empty;

                    txtqualification.Text = string.Empty;
                    txtts.Text = string.Empty;
                    txtskils.Text = string.Empty;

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
                txtstmn.BackColor = System.Drawing.Color.LightGreen;
            }
            else 
            {
                txtstmn.BackColor = System.Drawing.Color.OrangeRed;
            }
        }

        private void dateTimePicker2_ValueChanged(object sender, EventArgs e)
        {

            SqlConnection conn = new SqlConnection("Data Source=DESKTOP-J0M2Q6A\\SQLEXPRESS;Initial Catalog=nalandacollege;Integrated Security=True");
            conn.Open();
            SqlDataAdapter sqlda = new SqlDataAdapter("SELECT * FROM WokersResgister ", conn);
            DataTable dt = new DataTable();
            sqlda.Fill(dt);
            dataGridView1.DataSource = dt;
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

        private void button4_Click(object sender, EventArgs e)
        {
           
            SqlConnection conn = new SqlConnection("Data Source=DESKTOP-J0M2Q6A\\SQLEXPRESS;Initial Catalog=nalandacollege;Integrated Security=True");
            conn.Open();
            SqlDataAdapter sqlda = new SqlDataAdapter("SELECT * FROM WokersResgister ", conn);
            DataTable dt = new DataTable();
            sqlda.Fill(dt);
            dataGridView1.DataSource = dt;
        }
    }
}
