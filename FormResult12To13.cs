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
    public partial class FormResult12To13 : Form
    {
        public FormResult12To13()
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
            FormResultDas resultdash = new FormResultDas();
            resultdash.Show();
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

        private void pictureBox9_Click(object sender, EventArgs e)
        {
            if (txtregNo.Text != "" && comobclass.Text != "" && combomedium.Text != "" && comobtrem.Text != "" &&txtfullname.Text!="")
            {
                SqlConnection conn = new SqlConnection("Data Source=DESKTOP-J0M2Q6A\\SQLEXPRESS;Initial Catalog=nalandacollege;Integrated Security=True");
                conn.Open();
                SqlCommand cmd = new SqlCommand("UPDATE ResultofStudent12to13 SET    Year_and_Day=@Year_and_Day , Subject_01=@Subject_01 , Subject_02=@Subject_02  , Subject_03=@Subject_03 ,  Git=@Git ,  G_Englsih=@G_Englsih WHERE  Reg_Number=@Reg_Number  AND Full_name=@Full_name AND Class=@Class AND Medium=@Medium AND Term=@Term ", conn);
                cmd.Parameters.AddWithValue("@Reg_Number", int.Parse(txtregNo.Text));
                cmd.Parameters.AddWithValue("@Full_name", txtfullname.Text);
                cmd.Parameters.AddWithValue("@Class", comobclass.Text);
                cmd.Parameters.AddWithValue("@Medium", combomedium.Text);
                cmd.Parameters.AddWithValue("@Year_and_Day", dateTimePicker1.Text);
                cmd.Parameters.AddWithValue("@Term", comobtrem.Text);

                cmd.Parameters.AddWithValue("@Subject_01", txtsub01.Text);
                cmd.Parameters.AddWithValue("@Subject_02", txtsub2.Text);
                cmd.Parameters.AddWithValue("@Subject_03", txtsub3.Text);
                cmd.Parameters.AddWithValue("@Git", txtgit.Text);
                cmd.Parameters.AddWithValue("@G_Englsih", txtge.Text);
                DialogResult d1 = MessageBox.Show(" Student Reuslt update Done", "Message", MessageBoxButtons.OK, MessageBoxIcon.Information);
                if (d1 == DialogResult.OK)
                {
                    txtregNo.Clear();
                    txtfullname.Clear();
                    comobclass.Text = "  ";
                    combomedium.Text = "  ";
                    comobtrem.Text = "  ";
                    txtsub01.Clear();
                    txtsub2.Clear();
                    txtsub3.Clear();
                    txtgit.Clear();
                    txtge.Clear();
                    txtregNo.Focus();

                }
                cmd.ExecuteNonQuery();
                conn.Close();

            }
            else
            {
                DialogResult d2 = MessageBox.Show(" Please Fill the Empty Textbox ", "Message", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void pictureBox12_Click(object sender, EventArgs e)
        {
            if (txtregNo.Text != "" && comobclass.Text!="" && comobtrem.Text!="" &&txtfullname.Text!="")
            {
                SqlConnection conn = new SqlConnection("Data Source=DESKTOP-J0M2Q6A\\SQLEXPRESS;Initial Catalog=nalandacollege;Integrated Security=True");
                conn.Open();
                SqlCommand cmd = new SqlCommand("Select * from ResultofStudent12to13 where Reg_Number=@Reg_Number AND Class=@Class AND Medium=@Medium AND Term=@Term", conn);
                cmd.Parameters.AddWithValue("@Reg_Number", int.Parse(txtregNo.Text));
                cmd.Parameters.AddWithValue("@Class", comobclass.Text);
                cmd.Parameters.AddWithValue("@Medium", combomedium.Text);
                cmd.Parameters.AddWithValue("@Term", comobtrem.Text);
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);
                dataGridView1.DataSource = dt;
            }
            else
            {
                DialogResult d2 = MessageBox.Show(" Please Fill the Reg Number Class And Medium Textbox ", "Message", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            

            if (txtregNo.Text != "" && comobclass.Text != "" && combomedium.Text != "" && comobtrem.Text != "" &&txtfullname.Text!="")
            {
            // all textbox thu
            string Readregnumber = txtregNo.Text.Trim();

            string constring = "Data Source=DESKTOP-J0M2Q6A\\SQLEXPRESS;Initial Catalog=nalandacollege;Integrated Security=True";
            string qury = "SELECT      Year_and_Day, Subject_01,  Subject_02,   Subject_03,   Git,  G_Englsih  FROM ResultofStudent12to13 WHERE Reg_Number=@Reg_Number And Full_Name=@Full_Name AND Class=@Class AND Medium=@Medium AND Term=@Term";
            using (SqlConnection con = new SqlConnection(constring))
            {
                SqlCommand cmd = new SqlCommand(qury, con);
                cmd.Parameters.AddWithValue("@Reg_Number", int.Parse(txtregNo.Text));
                cmd.Parameters.AddWithValue("@Full_Name", txtfullname.Text);
                cmd.Parameters.AddWithValue("@Class", comobclass.Text);
                cmd.Parameters.AddWithValue("@Medium", combomedium.Text);
                cmd.Parameters.AddWithValue("@Term", comobtrem.Text);
                con.Open();
                SqlDataReader readre = cmd.ExecuteReader();
                if (readre.Read())
                {
                    dateTimePicker1.Text = readre["Year_and_Day"].ToString();
                    txtsub01.Text = readre["Subject_01"].ToString();
                    txtsub2.Text = readre["Subject_02"].ToString();
                    txtsub3.Text = readre["Subject_03"].ToString();
                    txtgit.Text = readre["Git"].ToString();
                    txtge.Text = readre["G_Englsih"].ToString();

                }
                else
                {
                    comobclass.Text = string.Empty;
                    combomedium.Text = string.Empty;
                    dateTimePicker1.Text = string.Empty;
                    comobtrem.Text = string.Empty;

                    txtsub01.Text = string.Empty;
                    txtsub2.Text = string.Empty;
                    txtsub3.Text = string.Empty;
                    txtgit.Text = string.Empty;
                    txtge.Text = string.Empty;

                    MessageBox.Show("No Matching Date Found", "Message", MessageBoxButtons.OK, MessageBoxIcon.Error);

                }

            }

            }
            else
            {
                DialogResult d2 = MessageBox.Show(" Please Fill the Reg Number , Full Name , Class , Medium and Term ", "Message", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                if (d2 == DialogResult.OK)
                {
                    txtregNo.Focus();
                }
            }
        }

        private void pictureBox8_Click(object sender, EventArgs e)
        {
            if (txtregNo.Text != "" && comobclass.Text != "" && combomedium.Text != "" && comobtrem.Text != "")
            {
                SqlConnection con = new SqlConnection("Data Source=DESKTOP-J0M2Q6A\\SQLEXPRESS;Initial Catalog=nalandacollege;Integrated Security=True");
                con.Open();
                SqlCommand cmd = new SqlCommand("INSERT INTO ResultofStudent12to13  VALUES (@Reg_Number,@Full_name,@Class,@Medium , @Year_and_Day , @Term , @Subject_01 , @Subject_02 , @Subject_03 , @Git , @G_Englsih) ", con);
                cmd.Parameters.AddWithValue("@Reg_Number", int.Parse(txtregNo.Text));
                cmd.Parameters.AddWithValue("@Full_name", txtfullname.Text);
                cmd.Parameters.AddWithValue("@Class", comobclass.Text);
                cmd.Parameters.AddWithValue("@Medium", combomedium.Text);
                cmd.Parameters.AddWithValue("@Year_and_Day", dateTimePicker1.Text);
                cmd.Parameters.AddWithValue("@Term", comobtrem.Text);

                cmd.Parameters.AddWithValue("@Subject_01", txtsub01.Text);
                cmd.Parameters.AddWithValue("@Subject_02", txtsub2.Text);
                cmd.Parameters.AddWithValue("@Subject_03", txtsub3.Text);
                cmd.Parameters.AddWithValue("@Git", txtgit.Text);
                cmd.Parameters.AddWithValue("@G_Englsih", txtge.Text);
                DialogResult d1 = MessageBox.Show(" Student Reuslt Adding Done", "Message", MessageBoxButtons.OK, MessageBoxIcon.Information);
                if (d1 == DialogResult.OK)
                {
                    txtregNo.Clear();
                    txtfullname.Clear();
                    comobclass.Text = "  ";
                    combomedium.Text = "  ";
                    comobtrem.Text = "  ";
                    txtsub01.Clear();
                    txtsub2.Clear();
                    txtsub3.Clear();
                    txtgit.Clear();
                    txtge.Clear();
                    txtregNo.Focus();

                }
                cmd.ExecuteNonQuery();
                con.Close();
            }
            else
            {
                DialogResult d2 = MessageBox.Show(" Please Fill the Empty Textbox ", "Message", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }


        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {
           
        }

        private void pictureBox10_Click(object sender, EventArgs e)
        {
            if (txtregNo.Text != "" && txtfullname.Text != "" && comobclass.Text != "" && combomedium.Text != "" && comobtrem.Text!="")
            {
                SqlConnection conn = new SqlConnection("Data Source=DESKTOP-J0M2Q6A\\SQLEXPRESS;Initial Catalog=nalandacollege;Integrated Security=True");
                conn.Open();
                SqlCommand cmd = new SqlCommand("Delete ResultofStudent12to13 where Reg_Number=@Reg_Number AND Full_name=@Full_name AND Class=@Class AND Medium=@Medium AND Term=@Term  ", conn);
                cmd.Parameters.AddWithValue("@Reg_Number", int.Parse(txtregNo.Text));
                cmd.Parameters.AddWithValue("@Full_name", txtfullname.Text);
                cmd.Parameters.AddWithValue("@Class", comobclass.Text);
                cmd.Parameters.AddWithValue("@Medium", combomedium.Text);
                cmd.Parameters.AddWithValue("@Term", comobtrem.Text);
                cmd.ExecuteNonQuery();
                conn.Close();
                MessageBox.Show("Delete the Student result Successful", "Message", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                DialogResult d2 = MessageBox.Show("Please Fill the Reg Number,Full Name , Class , Medium and Term ", "Message", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void pictureBox11_Click(object sender, EventArgs e)
        {
            txtregNo.Clear();
            comobclass.Text = "  ";
            combomedium.Text = "  ";
            comobtrem.Text = "  ";
            txtsub01.Clear();
            txtsub2.Clear();
            txtsub3.Clear();
            txtgit.Clear();
            txtfullname.Clear();
            txtge.Clear();
            txtregNo.Focus();
            SqlConnection conn = new SqlConnection("Data Source=DESKTOP-J0M2Q6A\\SQLEXPRESS;Initial Catalog=nalandacollege;Integrated Security=True");
            conn.Open();
            SqlDataAdapter sqlda = new SqlDataAdapter("SELECT * FROM ResultofStudent12to13 ", conn);
            DataTable dt = new DataTable();
            sqlda.Fill(dt);
            dataGridView1.DataSource = dt;
        }

        private void FormResult12To13_Load(object sender, EventArgs e)
        {
            SqlConnection conn = new SqlConnection("Data Source=DESKTOP-J0M2Q6A\\SQLEXPRESS;Initial Catalog=nalandacollege;Integrated Security=True");
            conn.Open();
            SqlDataAdapter sqlda = new SqlDataAdapter("SELECT * FROM ResultofStudent12to13 ", conn);
            DataTable dt = new DataTable();
            sqlda.Fill(dt);
            dataGridView1.DataSource = dt;
        }

        private void btnsahowT_Click(object sender, EventArgs e)
        {
            SqlConnection conn = new SqlConnection("Data Source=DESKTOP-J0M2Q6A\\SQLEXPRESS;Initial Catalog=nalandacollege;Integrated Security=True");
            conn.Open();
            SqlDataAdapter sqlda = new SqlDataAdapter("SELECT * FROM ResultofStudent12to13 ", conn);
            DataTable dt = new DataTable();
            sqlda.Fill(dt);
            dataGridView1.DataSource = dt;
        }
    }
}
