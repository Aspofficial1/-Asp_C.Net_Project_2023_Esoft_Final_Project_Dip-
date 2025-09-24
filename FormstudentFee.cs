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
    public partial class FormstudentFee : Form
    {
        public FormstudentFee()
        {
            InitializeComponent();
        }
        string n1, n2, ans;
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

        private void btnviwe_Click(object sender, EventArgs e)
        {
            n1 = comboBoxgrade.Text;
            n2 = comboBoxclass.Text;
            ans = n1 + n2;
            txtfullnameofclz.Text = ans.ToString();
        }

        private void pictureBox11_Click(object sender, EventArgs e)
        {
            DialogResult d1 = MessageBox.Show("This function Is Not Working ", "Message", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            if (d1 == DialogResult.OK)
            {
                txtregno.Clear();
                txtfullnameofclz.Clear();
                comboBoxMedium.Text = " ";
                txtname.Clear();
                txtpayYear.Clear();
                comboBoxpayment.Text = " ";
                comboBoxgrade.Text = " ";
                comboBoxclass.Text = " ";
                txtregno.Focus();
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
            FormStudent stdentdas = new FormStudent();
            stdentdas.Show();
            this.Hide();
        }

        private void pictureBox9_Click(object sender, EventArgs e)
        {
            pictureBox11.Visible = false;
            pictureBox14.Visible = false;
            label31.Visible = false;
            pictureBox11.Visible = false;
            label17.Visible = false;
            pictureBox10.Visible = false;
            pictureBox13.Visible = false;
            label15.Visible = false;
            label18.Visible = false;
            label19.Visible = false;
            label20.Visible = false;
            label21.Visible = false;
            label22.Visible = false;

            label24.Visible = false;
            label25.Visible = false;
            label26.Visible = false;

            label28.Visible = false;
            label29.Visible = false;
            label30.Visible = false;

            txtregno.Clear();
            txtfullnameofclz.Clear();
            comboBoxMedium.Text = " ";
            txtname.Clear();
            txtpayYear.Clear();
            comboBoxpayment.Text = " ";
            comboBoxgrade.Text = " ";
            comboBoxclass.Text = " ";
            txtregno.Focus();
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

        private void pictureBox8_Click(object sender, EventArgs e)
        {
            pictureBox11.Visible = true;
            pictureBox14.Visible = true;
            label31.Visible = true;
            pictureBox11.Visible = true;
            label17.Visible = true;
            pictureBox10.Visible = true;
            pictureBox13.Visible = true;
            label15.Visible = true;
            label18.Visible = true;
            label19.Visible = true;
            label20.Visible = true;
            label21.Visible = true;
            label22.Visible = true;

            label24.Visible = true;
            label25.Visible = true;
            label26.Visible = true;

            label28.Visible = true;
            label29.Visible = true;
            label30.Visible = true;


            label15.Text = txtpayYear.Text;
            label20.Text = txtname.Text;
            label22.Text = txtregno.Text;
            label26.Text = comboBoxpayment.Text;
            label30.Text = dateTimePicker1.Text;


            if (txtregno.Text != "" && txtfullnameofclz.Text != "" && comboBoxMedium.Text != "" && txtname.Text != "" && txtpayYear.Text != "" && comboBoxpayment.Text != "")
            {
                SqlConnection con = new SqlConnection("Data Source=DESKTOP-J0M2Q6A\\SQLEXPRESS;Initial Catalog=nalandacollege;Integrated Security=True");
                con.Open();
                SqlCommand cmd = new SqlCommand("INSERT INTO studentFee VALUES (@Reg_Number,@Class , @Medium , @Full_Name , @Payment_Year , @Payment , @Payed_Day)", con);
                cmd.Parameters.AddWithValue("@Reg_Number", int.Parse(txtregno.Text));
                cmd.Parameters.AddWithValue("@Class", txtfullnameofclz.Text);
                cmd.Parameters.AddWithValue("@Medium", comboBoxMedium.Text);
                cmd.Parameters.AddWithValue("@Full_Name", txtname.Text);
                cmd.Parameters.AddWithValue("@Payment_Year", txtpayYear.Text);
                cmd.Parameters.AddWithValue("@Payment", comboBoxpayment.Text);
                cmd.Parameters.AddWithValue("@Payed_Day", dateTimePicker1.Text);
                cmd.ExecuteNonQuery();
                DialogResult d1 = MessageBox.Show("This Student Payment Done Successful", "Payment Done", MessageBoxButtons.OK, MessageBoxIcon.Information);
                if (d1 == DialogResult.OK)
                {
                    DialogResult d2 = MessageBox.Show("Have Next Student ? ", "Next Payment", MessageBoxButtons.YesNo, MessageBoxIcon.Information);
                    if (d2 == DialogResult.Yes)
                    {
                        txtregno.Clear();
                        txtfullnameofclz.Clear();
                        comboBoxMedium.Text = " ";
                        txtname.Clear();
                        txtpayYear.Clear();
                        comboBoxpayment.Text = " ";
                        comboBoxgrade.Text = " ";
                        comboBoxclass.Text = " ";
                        txtregno.Focus();
                    }

                }
                con.Close();
            }
            else
            {
                DialogResult d2 = MessageBox.Show(" Please Fill the Empty Textbox ", "Message", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void FormstudentFee_Load(object sender, EventArgs e)
        {
            txtregno.Focus();
            panel8.Visible = true;
            // table
            SqlConnection conn = new SqlConnection("Data Source=DESKTOP-J0M2Q6A\\SQLEXPRESS;Initial Catalog=nalandacollege;Integrated Security=True");
            conn.Open();
            SqlDataAdapter sqlda = new SqlDataAdapter("SELECT * FROM studentFee ", conn);
            DataTable dt = new DataTable();
            sqlda.Fill(dt);
            dataGridView1.DataSource = dt;
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            timer1.Enabled = true;
            progressBar1.Increment(1);
            if (progressBar1.Value == 20)
            {

                timer1.Enabled = false;
                panel8.Visible = false;
                txtregno.Focus();
            }
        }

        private void pictureBox24_Click(object sender, EventArgs e)
        {
            panel8.Visible = false;
            txtregno.Focus();
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {
            
        }

        private void pictureBox12_Click(object sender, EventArgs e)
        {
            if (txtregno.Text != "")
            {
                SqlConnection conn = new SqlConnection("Data Source=DESKTOP-J0M2Q6A\\SQLEXPRESS;Initial Catalog=nalandacollege;Integrated Security=True");
                conn.Open();
                SqlCommand cmd = new SqlCommand("Select * from studentFee where Reg_Number=@Reg_Number", conn);
                cmd.Parameters.AddWithValue("@Reg_Number", int.Parse(txtregno.Text));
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

            string Readregnumber = txtregno.Text.Trim();

            string constring = "Data Source=DESKTOP-J0M2Q6A\\SQLEXPRESS;Initial Catalog=nalandacollege;Integrated Security=True";
            string qury = "SELECT   Class,   Medium,   Full_Name,    Payment_Year,   Payment,   Payed_Day FROM studentFee WHERE Reg_Number=@Reg_Number";
            using (SqlConnection con = new SqlConnection(constring))
            {
                SqlCommand cmd = new SqlCommand(qury, con);
                cmd.Parameters.AddWithValue("@Reg_Number", int.Parse(txtregno.Text));
                con.Open();
                SqlDataReader readre = cmd.ExecuteReader();
                if (readre.Read())
                {

                    txtfullnameofclz.Text = readre["Class"].ToString();
                    comboBoxMedium.Text = readre["Medium"].ToString();
                    txtname.Text = readre["Full_Name"].ToString();
                    txtpayYear.Text = readre["Payment_Year"].ToString();
                    comboBoxpayment.Text = readre["Payment"].ToString();
                    dateTimePicker1.Text = readre["Payed_Day"].ToString();
                  


                }
                else
                {
                    txtfullnameofclz.Text = string.Empty;
                    comboBoxMedium.Text = string.Empty;
                    txtname.Text = string.Empty;
                    txtpayYear.Text = string.Empty;
                    comboBoxpayment.Text = string.Empty;
                    dateTimePicker1.Text = string.Empty;

                    MessageBox.Show("No Matching Date Found", "Message", MessageBoxButtons.OK, MessageBoxIcon.Error);

                }

            }

        }

        private void btnShow_Click(object sender, EventArgs e)
        {
            SqlConnection conn = new SqlConnection("Data Source=DESKTOP-J0M2Q6A\\SQLEXPRESS;Initial Catalog=nalandacollege;Integrated Security=True");
            conn.Open();
            SqlDataAdapter sqlda = new SqlDataAdapter("SELECT * FROM studentFee ", conn);
            DataTable dt = new DataTable();
            sqlda.Fill(dt);
            dataGridView1.DataSource = dt;
        }

        private void label15_Click(object sender, EventArgs e)
        {

        }
    }
}
