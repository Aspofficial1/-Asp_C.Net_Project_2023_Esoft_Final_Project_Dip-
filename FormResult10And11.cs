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
    public partial class FormResult10And11 : Form
    {
        public FormResult10And11()
        {
            InitializeComponent();
        }

        private void pictureBox7_Click(object sender, EventArgs e)
        {
            DialogResult d1 = MessageBox.Show("Do You Need To Exit ? ", "Message", MessageBoxButtons.YesNo, MessageBoxIcon.Error);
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

        private void pictureBox12_Click(object sender, EventArgs e)
        {
            if (txtrNo.Text != "")
            {
                SqlConnection conn = new SqlConnection("Data Source=DESKTOP-J0M2Q6A\\SQLEXPRESS;Initial Catalog=nalandacollege;Integrated Security=True");
                conn.Open();
                SqlCommand cmd = new SqlCommand("Select * from Result10to11 where Reg_Number=@Reg_Number", conn);
                cmd.Parameters.AddWithValue("@Reg_Number", int.Parse(txtrNo.Text));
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
            string Readregnumber = txtrNo.Text.Trim();

            string constring = "Data Source=DESKTOP-J0M2Q6A\\SQLEXPRESS;Initial Catalog=nalandacollege;Integrated Security=True";
            string qury = "SELECT    Class,    Medium,   Year_and_Day,  Term,    Sinhala,  English,   Maths,   History,  Buddhism ,Sciencs , Bacut_01 ,Bacut_02 ,Bacut_03     FROM Result10to11 WHERE Reg_Number=@Reg_Number";
            using (SqlConnection con = new SqlConnection(constring))
            {
                SqlCommand cmd = new SqlCommand(qury, con);
                cmd.Parameters.AddWithValue("@Reg_Number", int.Parse(txtrNo.Text));
                con.Open();
                SqlDataReader readre = cmd.ExecuteReader();
                if (readre.Read())
                {

                    comboBoxgrade.Text = readre["Class"].ToString();
                    comboBoxMedium.Text = readre["Medium"].ToString();
                    dateTimePicker1.Text = readre["Year_and_Day"].ToString();
                    comboBoxterm.Text = readre["Term"].ToString();

                    txtsinhala.Text = readre["Sinhala"].ToString();
                    txtenglish.Text = readre["English"].ToString();
                    txtmaths.Text = readre["Maths"].ToString();
                    txthistory.Text = readre["History"].ToString();
                    txtbuddism.Text = readre["Buddhism"].ToString();
                    txtsciencs.Text = readre["Sciencs"].ToString();
                    txtb1.Text = readre["Bacut_01"].ToString();
                    txtb2.Text = readre["Bacut_02"].ToString();
                    txt3.Text = readre["Bacut_03"].ToString();




                }
                else
                {

                    comboBoxgrade.Text = string.Empty;
                    comboBoxMedium.Text = string.Empty;
                    dateTimePicker1.Text = string.Empty;
                    comboBoxterm.Text = string.Empty;

                    txtsinhala.Text = string.Empty;
                    txtenglish.Text = string.Empty;
                    txtmaths.Text = string.Empty;
                    txthistory.Text = string.Empty;
                    txtbuddism.Text = string.Empty;
                    txtsciencs.Text = string.Empty;
                    txtb1.Text = string.Empty;
                    txtb2.Text = string.Empty;
                    txt3.Text = string.Empty;

                    MessageBox.Show("No Matching Date Found", "Message", MessageBoxButtons.OK, MessageBoxIcon.Error);

                }



            }
        }

        private void pictureBox8_Click(object sender, EventArgs e)
        {
            if (txtrNo.Text != "" && comboBoxgrade.Text != "" && comboBoxMedium.Text != "" && comboBoxterm.Text != "")
            {
                SqlConnection con = new SqlConnection("Data Source=DESKTOP-J0M2Q6A\\SQLEXPRESS;Initial Catalog=nalandacollege;Integrated Security=True");
                con.Open();
                SqlCommand cmd = new SqlCommand("INSERT INTO Result10to11  VALUES (@Reg_Number ,@Class ,@Medium , @Year_and_Day , @Term ,@Sinhala ,@English ,  @Maths ,@History , @Buddhism , @Sciencs ,@Bacut_01  ,@Bacut_02 , @Bacut_03) ", con);
                cmd.Parameters.AddWithValue("@Reg_Number", int.Parse(txtrNo.Text));
                cmd.Parameters.AddWithValue("@Class", comboBoxgrade.Text);
                cmd.Parameters.AddWithValue("@Medium", comboBoxMedium.Text);
                cmd.Parameters.AddWithValue("@Year_and_Day", dateTimePicker1.Text);
                cmd.Parameters.AddWithValue("@Term", comboBoxterm.Text);

                cmd.Parameters.AddWithValue("@Sinhala", txtsinhala.Text);
                cmd.Parameters.AddWithValue("@English", txtenglish.Text);
                cmd.Parameters.AddWithValue("@Maths", txtmaths.Text);
                cmd.Parameters.AddWithValue("@History", txthistory.Text);
                cmd.Parameters.AddWithValue("@Buddhism", txtbuddism.Text);
                cmd.Parameters.AddWithValue("@Sciencs", txtsciencs.Text);
                cmd.Parameters.AddWithValue("@Bacut_01", txtb1.Text);
                cmd.Parameters.AddWithValue("@Bacut_02", txtb2.Text);
                cmd.Parameters.AddWithValue("@Bacut_03", txt3.Text);
                DialogResult d1 = MessageBox.Show(" Student Reuslt Adding Done", "Message", MessageBoxButtons.OK, MessageBoxIcon.Information);
                if (d1 == DialogResult.OK)
                {
                    txtrNo.Clear();
                    comboBoxgrade.Text = "  ";
                    comboBoxMedium.Text = "  ";
                    comboBoxterm.Text = "  ";
                    txtsinhala.Clear();
                    txtenglish.Clear();
                    txtmaths.Clear();
                    txthistory.Clear();
                    txtsciencs.Clear();
                    txtb1.Clear();
                    txtb2.Clear();
                    txt3.Clear();
                    txtrNo.Focus();
                }
                cmd.ExecuteNonQuery();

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
            if (txtrNo.Text != "")
            {
                SqlConnection conn = new SqlConnection("Data Source=DESKTOP-J0M2Q6A\\SQLEXPRESS;Initial Catalog=nalandacollege;Integrated Security=True");
                conn.Open();
                SqlCommand cmd = new SqlCommand("Delete Result10to11 where Reg_Number=@Reg_Number", conn);
                cmd.Parameters.AddWithValue("@Reg_Number", int.Parse(txtrNo.Text));
                cmd.ExecuteNonQuery();
                conn.Close();
                MessageBox.Show("Delete the Student result Successful", "Message", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                DialogResult d2 = MessageBox.Show(" Please Fill the Reg Number Textbox ", "Message", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void pictureBox9_Click(object sender, EventArgs e)
        {
            if (txtrNo.Text != "" && comboBoxgrade.Text != "" && comboBoxMedium.Text != "" && comboBoxterm.Text != "")
            {
                SqlConnection conn = new SqlConnection("Data Source=DESKTOP-J0M2Q6A\\SQLEXPRESS;Initial Catalog=nalandacollege;Integrated Security=True");
                conn.Open();
                SqlCommand cmd = new SqlCommand("UPDATE Result10to11 SET  Class=@Class , Medium=@Medium , Year_and_Day=@Year_and_Day  ,Term=@Term  , Sinhala=@Sinhala , English=@English  , Maths=@Maths  ,History=@History , Buddhism=@Buddhism  , Sciencs=@Sciencs  ,  Bacut_01=@Bacut_01 ,Bacut_02=@Bacut_02 , Bacut_03=@Bacut_03         WHERE Reg_Number=@Reg_Number  ", conn);
                cmd.Parameters.AddWithValue("@Reg_Number", int.Parse(txtrNo.Text));
                cmd.Parameters.AddWithValue("@Class", comboBoxgrade.Text);
                cmd.Parameters.AddWithValue("@Medium", comboBoxMedium.Text);
                cmd.Parameters.AddWithValue("@Year_and_Day", dateTimePicker1.Text);
                cmd.Parameters.AddWithValue("@Term", comboBoxterm.Text);

                cmd.Parameters.AddWithValue("@Sinhala", txtsinhala.Text);
                cmd.Parameters.AddWithValue("@English", txtenglish.Text);
                cmd.Parameters.AddWithValue("@Maths", txtmaths.Text);
                cmd.Parameters.AddWithValue("@History", txthistory.Text);
                cmd.Parameters.AddWithValue("@Buddhism", txtbuddism.Text);
                cmd.Parameters.AddWithValue("@Sciencs", txtsciencs.Text);
                cmd.Parameters.AddWithValue("@Bacut_01", txtb1.Text);
                cmd.Parameters.AddWithValue("@Bacut_02", txtb2.Text);
                cmd.Parameters.AddWithValue("@Bacut_03", txt3.Text);
                DialogResult d1 = MessageBox.Show(" Student Reuslt update Done", "Message", MessageBoxButtons.OK, MessageBoxIcon.Information);
                if (d1 == DialogResult.OK)
                {
                    txtrNo.Clear();
                    comboBoxgrade.Text = "  ";
                    comboBoxMedium.Text = "  ";
                    comboBoxterm.Text = "  ";
                    txtsinhala.Clear();
                    txtenglish.Clear();
                    txtmaths.Clear();
                    txthistory.Clear();
                    txtsciencs.Clear();
                    txtb1.Clear();
                    txtb2.Clear();
                    txt3.Clear();
                    txtrNo.Focus();
                }
                cmd.ExecuteNonQuery();
            }
            else
            {
                DialogResult d2 = MessageBox.Show(" Please Fill the Empty Textbox ", "Message", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void pictureBox11_Click(object sender, EventArgs e)
        {
            txtrNo.Clear();
            comboBoxgrade.Text = "  ";
            comboBoxMedium.Text = "  ";
            comboBoxterm.Text = "  ";
            txtsinhala.Clear();
            txtenglish.Clear();
            txtmaths.Clear();
            txthistory.Clear();
            txtsciencs.Clear();
            txtb1.Clear();
            txtb2.Clear();
            txt3.Clear();
            txtrNo.Focus();
            SqlConnection conn = new SqlConnection("Data Source=DESKTOP-J0M2Q6A\\SQLEXPRESS;Initial Catalog=nalandacollege;Integrated Security=True");
            conn.Open();
            SqlDataAdapter sqlda = new SqlDataAdapter("SELECT * FROM Result10to11 ", conn);
            DataTable dt = new DataTable();
            sqlda.Fill(dt);
            dataGridView1.DataSource = dt;
            txtrNo.Focus();
        }

        private void FormResult10And11_Load(object sender, EventArgs e)
        {
            SqlConnection conn = new SqlConnection("Data Source=DESKTOP-J0M2Q6A\\SQLEXPRESS;Initial Catalog=nalandacollege;Integrated Security=True");
            conn.Open();
            SqlDataAdapter sqlda = new SqlDataAdapter("SELECT * FROM Result10to11 ", conn);
            DataTable dt = new DataTable();
            sqlda.Fill(dt);
            dataGridView1.DataSource = dt;
            txtrNo.Focus();
        }
    }
}
