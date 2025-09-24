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
    public partial class FormResult6to9 : Form
    {
        public FormResult6to9()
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
            if (txtrNo.Text != "" && comboBoxclass.Text != "" && comboBoxmesium.Text != "" && txtfullname.Text != "" && comboBoxTerm.Text!="")
            {
                SqlConnection conn = new SqlConnection("Data Source=DESKTOP-J0M2Q6A\\SQLEXPRESS;Initial Catalog=nalandacollege;Integrated Security=True");
                conn.Open();
                SqlCommand cmd = new SqlCommand("Select * from Result6to9 where Reg_Number=@Reg_Number AND Class=@Class AND Medium=@Medium AND Term=@Term ", conn);
                cmd.Parameters.AddWithValue("@Reg_Number", int.Parse(txtrNo.Text));
                cmd.Parameters.AddWithValue("@Full_Name", txtfullname.Text);
                cmd.Parameters.AddWithValue("@Class", comboBoxclass.Text);
                cmd.Parameters.AddWithValue("@Medium", comboBoxmesium.Text);
                cmd.Parameters.AddWithValue("@Term", comboBoxTerm.Text);
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);
                dataGridView1.DataSource = dt;
            }
            else
            {
                DialogResult d2 = MessageBox.Show(" Please Fill the Reg Number , Full Name , Class ,Medium And Term  ", "Message", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                if (d2 == DialogResult.OK)
                {
                    txtrNo.Focus();
                }
            }


            if (txtrNo.Text != "" && comboBoxclass.Text != "" && comboBoxmesium.Text != "" && txtfullname.Text != "" && comboBoxTerm.Text!="")
            {
                // all textbox thu
                string Readregnumber = txtrNo.Text.Trim();

                string constring = "Data Source=DESKTOP-J0M2Q6A\\SQLEXPRESS;Initial Catalog=nalandacollege;Integrated Security=True";
                string qury = "SELECT  Year_and_Day, Sinhala,  English,   Maths,   History,  Buddhism , Sciencs , Ict,  Tamil , Bacut_01 , Citizenship_Education ,Geography ,Health           FROM Result6to9 WHERE Reg_Number=@Reg_Number AND Full_Name=@Full_Name AND Class=@Class AND Medium=@Medium  And Term=@Term";
                using (SqlConnection con = new SqlConnection(constring))
                {
                    SqlCommand cmd = new SqlCommand(qury, con);
                    cmd.Parameters.AddWithValue("@Reg_Number", int.Parse(txtrNo.Text));
                    cmd.Parameters.AddWithValue("@Full_Name", txtfullname.Text);
                    cmd.Parameters.AddWithValue("@Class", comboBoxclass.Text);
                    cmd.Parameters.AddWithValue("@Medium", comboBoxmesium.Text);
                    cmd.Parameters.AddWithValue("@Term", comboBoxTerm.Text);
                    con.Open();
                    SqlDataReader readre = cmd.ExecuteReader();
                    if (readre.Read())
                    {


                        dateTimePicker1.Text = readre["Year_and_Day"].ToString();

                        txtsinhala.Text = readre["Sinhala"].ToString();
                        txtenglish.Text = readre["English"].ToString();
                        txtmaths.Text = readre["Maths"].ToString();
                        txthistory.Text = readre["History"].ToString();
                        txtbuddism.Text = readre["Buddhism"].ToString();

                        txtsciencs.Text = readre["Sciencs"].ToString();
                        txtict.Text = readre["Ict"].ToString();
                        txttamil.Text = readre["Tamil"].ToString();
                        txtgo1.Text = readre["Bacut_01"].ToString();
                        txtche.Text = readre["Citizenship_Education"].ToString();
                        txtgeo.Text = readre["Geography"].ToString();
                        txthealth.Text = readre["Health"].ToString();



                    }
                    else
                    {


                        dateTimePicker1.Text = string.Empty;
                        txtsinhala.Text = string.Empty;
                        txtenglish.Text = string.Empty;
                        txtmaths.Text = string.Empty;
                        txthistory.Text = string.Empty;
                        txtbuddism.Text = string.Empty;

                        txtsciencs.Text = string.Empty;
                        txtict.Text = string.Empty;
                        txttamil.Text = string.Empty;
                        txtgo1.Text = string.Empty;
                        txtche.Text = string.Empty;
                        txtgeo.Text = string.Empty;
                        txthealth.Text = string.Empty;

                        MessageBox.Show("No Matching Date Found", "Message", MessageBoxButtons.OK, MessageBoxIcon.Error);

                    }
                }
            }
            else
            {
                DialogResult d2 = MessageBox.Show(" Please Fill the Reg Number , Full Name , Class , Medium and Term ", "Message", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                if (d2 == DialogResult.OK)
                {
                    txtrNo.Focus();
                }
            }
        }

        private void pictureBox8_Click(object sender, EventArgs e)
        {
            if (txtrNo.Text != "" && comboBoxclass.Text != "" && comboBoxmesium.Text != "" && comboBoxTerm.Text != "")
            {
                SqlConnection conn = new SqlConnection("Data Source=DESKTOP-J0M2Q6A\\SQLEXPRESS;Initial Catalog=nalandacollege;Integrated Security=True");
                conn.Open();
                SqlCommand cmd = new SqlCommand("INSERT INTO Result6to9 VALUES (@Reg_Number , @Full_Name , @Class , @Medium ,@Year_and_Day , @Term , @Sinhala ,@English , @Maths ,@History ,@Buddhism ,  @Sciencs , @Ict ,@Tamil ,@Bacut_01 ,  @Citizenship_Education , @Geography  , @Health )  ", conn);
                cmd.Parameters.AddWithValue("@Reg_Number", int.Parse(txtrNo.Text));
                cmd.Parameters.AddWithValue("@Full_Name", txtfullname.Text);
                cmd.Parameters.AddWithValue("@Class", comboBoxclass.Text);
                cmd.Parameters.AddWithValue("@Medium", comboBoxmesium.Text);
                cmd.Parameters.AddWithValue("@Year_and_Day", dateTimePicker1.Text);
                cmd.Parameters.AddWithValue("@Term", comboBoxTerm.Text);

                cmd.Parameters.AddWithValue("@Sinhala", txtsinhala.Text);
                cmd.Parameters.AddWithValue("@English", txtenglish.Text);
                cmd.Parameters.AddWithValue("@Maths", txtmaths.Text);
                cmd.Parameters.AddWithValue("@History", txthistory.Text);
                cmd.Parameters.AddWithValue("@Buddhism", txtbuddism.Text);
                cmd.Parameters.AddWithValue("@Sciencs", txtsciencs.Text);
                cmd.Parameters.AddWithValue("@Ict", txtict.Text);
                cmd.Parameters.AddWithValue("@Tamil", txttamil.Text);
                cmd.Parameters.AddWithValue("@Bacut_01", txtgo1.Text);
                cmd.Parameters.AddWithValue("@Citizenship_Education", txtche.Text);
                cmd.Parameters.AddWithValue("@Geography", txtgeo.Text);
                cmd.Parameters.AddWithValue("@Health", txthealth.Text);
                DialogResult d1 = MessageBox.Show(" Student Reuslt Adding Done", "Message", MessageBoxButtons.OK, MessageBoxIcon.Information);
                if (d1 == DialogResult.OK)
                {
                    txtrNo.Clear();
                    comboBoxclass.Text = "  ";
                    comboBoxmesium.Text = "  ";
                    comboBoxTerm.Text = "  ";
                    txtsinhala.Clear();
                    txtenglish.Clear();
                    txtmaths.Clear();
                    txthistory.Clear();
                    txtbuddism.Clear();
                    txtsciencs.Clear();
                    txtict.Clear();
                    txttamil.Clear();
                    txtgo1.Clear();
                    txtfullname.Clear();
                    txtche.Clear();
                    txtgeo.Clear();
                    txthealth.Clear();
                    txtrNo.Focus();

                }
                cmd.ExecuteNonQuery();
                conn.Close();
            }
            else
            {
                DialogResult d2 = MessageBox.Show(" Please Fill the Reg Number , Full Name , Class ,Medium And Term ", "Message", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {


        }

        private void FormResult6to9_Load(object sender, EventArgs e)
        {
            txtrNo.Focus();
            SqlConnection conn = new SqlConnection("Data Source=DESKTOP-J0M2Q6A\\SQLEXPRESS;Initial Catalog=nalandacollege;Integrated Security=True");
            conn.Open();
            SqlDataAdapter sqlda = new SqlDataAdapter("SELECT * FROM Result6to9 ", conn);
            DataTable dt = new DataTable();
            sqlda.Fill(dt);
            dataGridView1.DataSource = dt;
        }

        private void pictureBox11_Click(object sender, EventArgs e)
        {
            txtrNo.Clear();
            comboBoxclass.Text = "  ";
            comboBoxmesium.Text = "  ";
            comboBoxTerm.Text = "  ";
            txtsinhala.Clear();
            txtenglish.Clear();
            txtmaths.Clear();
            txthistory.Clear();
            txtbuddism.Clear();
            txtsciencs.Clear();
            txtict.Clear();
            txttamil.Clear();
            txtgo1.Clear();
            txtche.Clear();
            txtfullname.Clear();
            txtgeo.Clear();
            txthealth.Clear();
            txtrNo.Focus();
            SqlConnection conn = new SqlConnection("Data Source=DESKTOP-J0M2Q6A\\SQLEXPRESS;Initial Catalog=nalandacollege;Integrated Security=True");
            conn.Open();
            SqlDataAdapter sqlda = new SqlDataAdapter("SELECT * FROM Result6to9 ", conn);
            DataTable dt = new DataTable();
            sqlda.Fill(dt);
            dataGridView1.DataSource = dt;
        }

        private void pictureBox9_Click(object sender, EventArgs e)
        {
            if (txtrNo.Text != "" && comboBoxclass.Text != "" && comboBoxmesium.Text != "" && comboBoxTerm.Text != "")
            {
                SqlConnection conn = new SqlConnection("Data Source=DESKTOP-J0M2Q6A\\SQLEXPRESS;Initial Catalog=nalandacollege;Integrated Security=True");
                conn.Open();
                SqlCommand cmd = new SqlCommand("UPDATE Result6to9 SET  Year_and_Day=@Year_and_Day , Sinhala=@Sinhala , English=@English , Maths=@Maths  , History=@History  , Buddhism=@Buddhism  , Sciencs=@Sciencs  , Ict=@Ict  , Tamil=@Tamil  , Bacut_01=@Bacut_01 , Citizenship_Education=@Citizenship_Education  ,  Geography=@Geography  ,  Health=@Health  WHERE Reg_Number=@Reg_Number AND Full_Name=@Full_Name AND Class=@Class AND Medium=@Medium AND  Term=@Term ", conn);
                cmd.Parameters.AddWithValue("@Reg_Number", int.Parse(txtrNo.Text));
                cmd.Parameters.AddWithValue("@Full_Name", txtfullname.Text);
                cmd.Parameters.AddWithValue("@Class", comboBoxclass.Text);
                cmd.Parameters.AddWithValue("@Medium", comboBoxmesium.Text);
                cmd.Parameters.AddWithValue("@Year_and_Day", dateTimePicker1.Text);
                cmd.Parameters.AddWithValue("@Term", comboBoxTerm.Text);

                cmd.Parameters.AddWithValue("@Sinhala", txtsinhala.Text);
                cmd.Parameters.AddWithValue("@English", txtenglish.Text);
                cmd.Parameters.AddWithValue("@Maths", txtmaths.Text);
                cmd.Parameters.AddWithValue("@History", txthistory.Text);
                cmd.Parameters.AddWithValue("@Buddhism", txtbuddism.Text);
                cmd.Parameters.AddWithValue("@Sciencs", txtsciencs.Text);
                cmd.Parameters.AddWithValue("@Ict", txtict.Text);
                cmd.Parameters.AddWithValue("@Tamil", txttamil.Text);
                cmd.Parameters.AddWithValue("@Bacut_01", txtgo1.Text);
                cmd.Parameters.AddWithValue("@Citizenship_Education", txtche.Text);
                cmd.Parameters.AddWithValue("@Geography", txtgeo.Text);
                cmd.Parameters.AddWithValue("@Health", txthealth.Text);
                DialogResult d1 = MessageBox.Show(" Student Reuslt Update Done", "Message", MessageBoxButtons.OK, MessageBoxIcon.Information);
                if (d1 == DialogResult.OK)
                {
                    txtrNo.Clear();
                    comboBoxclass.Text = "  ";
                    comboBoxmesium.Text = "  ";
                    comboBoxTerm.Text = "  ";
                    txtsinhala.Clear();
                    txtenglish.Clear();
                    txtmaths.Clear();
                    txthistory.Clear();
                    txtbuddism.Clear();
                    txtsciencs.Clear();
                    txtict.Clear();
                    txtfullname.Clear();
                    txttamil.Clear();
                    txtgo1.Clear();
                    txtche.Clear();
                    txtgeo.Clear();
                    txthealth.Clear();
                    txtrNo.Focus();

                }
                cmd.ExecuteNonQuery();
                conn.Close();
            }
            else
            {
                DialogResult d2 = MessageBox.Show(" Please Fill the Empty Textboxs ", "Message", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void pictureBox10_Click(object sender, EventArgs e)
        {
            if (txtrNo.Text != "" && comboBoxclass.Text != "" && comboBoxmesium.Text != "" && comboBoxTerm.Text != "")
            {
                SqlConnection conn = new SqlConnection("Data Source=DESKTOP-J0M2Q6A\\SQLEXPRESS;Initial Catalog=nalandacollege;Integrated Security=True");
                conn.Open();
                SqlCommand cmd = new SqlCommand("Delete Result6to9 where Reg_Number=@Reg_Number AND Full_Name=@Full_Name AND Class=@Class AND Medium=@Medium AND Term=@Term ", conn);
                cmd.Parameters.AddWithValue("@Reg_Number", int.Parse(txtrNo.Text));
                cmd.Parameters.AddWithValue("@Full_Name", txtfullname.Text);
                cmd.Parameters.AddWithValue("@Class", comboBoxclass.Text);
                cmd.Parameters.AddWithValue("@Medium", comboBoxmesium.Text);
                cmd.Parameters.AddWithValue("@Term", comboBoxTerm.Text);
                cmd.ExecuteNonQuery();
                conn.Close();
                MessageBox.Show("Delete the Student result Successful", "Message", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                DialogResult d2 = MessageBox.Show(" Please Fill the Reg Number,Full Name , Class , Medium and Term ", "Message", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            SqlConnection conn = new SqlConnection("Data Source=DESKTOP-J0M2Q6A\\SQLEXPRESS;Initial Catalog=nalandacollege;Integrated Security=True");
            conn.Open();
            SqlDataAdapter sqlda = new SqlDataAdapter("SELECT * FROM Result6to9 ", conn);
            DataTable dt = new DataTable();
            sqlda.Fill(dt);
            dataGridView1.DataSource = dt;
        }
    }
}
