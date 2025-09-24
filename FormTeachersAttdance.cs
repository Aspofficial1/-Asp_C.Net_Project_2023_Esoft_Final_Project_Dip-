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
    public partial class FormTeachersAttdance : Form
    {
        public FormTeachersAttdance()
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

        private void pictureBox20_Click(object sender, EventArgs e)
        {
            label33.Visible = true;
            comobojanu.Visible = true;

            label32.Visible = true;
            combofeb.Visible = true;

            label29.Visible = true;
            combomarch.Visible = true;

            label26.Visible = true;
            comboapril.Visible = true;

            label25.Visible = true;
            combomay.Visible = true;

            label17.Visible = true;
            combojune.Visible = true;

            label16.Visible = true;
            combojuly.Visible = true;

            label14.Visible = true;
            comboaugets.Visible = true;

            label21.Visible = true;
            combosept.Visible = true;

            label22.Visible = true;
            combooct.Visible = true;

            label28.Visible = true;
            combonovem.Visible = true;

            label30.Visible = true;
            combodec.Visible = true;

            btnback.Visible = true;
        }

        private void btnback_Click(object sender, EventArgs e)
        {
            label33.Visible = false;
            comobojanu.Visible = false;

            label32.Visible = false;
            combofeb.Visible = false;

            label29.Visible = false;
            combomarch.Visible = false;

            label26.Visible = false;
            comboapril.Visible = false;

            label25.Visible = false;
            combomay.Visible = false;

            label17.Visible = false;
            combojune.Visible = false;

            label16.Visible = false;
            combojuly.Visible = false;

            label14.Visible = false;
            comboaugets.Visible = false;

            label21.Visible = false;
            combosept.Visible = false;

            label22.Visible = false;
            combooct.Visible = false;

            label28.Visible = false;
            combonovem.Visible = false;

            label30.Visible = false;
            combodec.Visible = false;

            btnback.Visible = false;

            combodec.Text = " ";
            combonovem.Text = " ";
            combooct.Text = " ";
            combosept.Text = " ";
            comboaugets.Text = " ";
            combojuly.Text = " ";
            combojune.Text = " ";
            combomay.Text = " ";
            comboapril.Text = " ";
            combomarch.Text = " ";
            combofeb.Text = " ";
            comobojanu.Text = " ";
        }

        private void pictureBox19_Click(object sender, EventArgs e)
        {
            FormTacherDashboard teacherdashboard = new FormTacherDashboard();
            teacherdashboard.Show();
            this.Hide();
        }

        private void pictureBox8_Click(object sender, EventArgs e)
        {
            if (txtrgenumber.Text != "" && txtfullname.Text != "" && txtyear.Text != "")
            {
                SqlConnection con = new SqlConnection("Data Source=DESKTOP-J0M2Q6A\\SQLEXPRESS;Initial Catalog=nalandacollege;Integrated Security=True");
                con.Open();
                SqlCommand cmd = new SqlCommand("INSERT INTO TeachetAttedace VALUES (@Reg_Number ,@Full_Name , @Year , @January , @February , @March , @April , @May ,@June ,@July , @August , @September , @October ,@November ,@December) ", con);
                cmd.Parameters.AddWithValue("@Reg_Number", int.Parse(txtrgenumber.Text));
                cmd.Parameters.AddWithValue("@Full_Name", txtfullname.Text);
                cmd.Parameters.AddWithValue("@Year", txtyear.Text);

                cmd.Parameters.AddWithValue("@January", comobojanu.Text);
                cmd.Parameters.AddWithValue("@February", combofeb.Text);
                cmd.Parameters.AddWithValue("@March", combomarch.Text);
                cmd.Parameters.AddWithValue("@April", comboapril.Text);
                cmd.Parameters.AddWithValue("@May", combomay.Text);
                cmd.Parameters.AddWithValue("@June", combojune.Text);
                cmd.Parameters.AddWithValue("@July", combojuly.Text);
                cmd.Parameters.AddWithValue("@August", comboaugets.Text);
                cmd.Parameters.AddWithValue("@September", combosept.Text);
                cmd.Parameters.AddWithValue("@October", combooct.Text);
                cmd.Parameters.AddWithValue("@November", combonovem.Text);
                cmd.Parameters.AddWithValue("@December", combodec.Text);

                cmd.ExecuteNonQuery();
                DialogResult d1 = MessageBox.Show("Attendance Adding Successful", "Message", MessageBoxButtons.OK, MessageBoxIcon.Information);
                if (d1 == DialogResult.OK)
                {
                    txtrgenumber.Clear();
                    txtfullname.Clear();
                    txtyear.Clear();

                    comobojanu.Text = "  ";
                    combofeb.Text = "  ";
                    combomarch.Text = "  ";
                    comboapril.Text = "  ";
                    combomay.Text = "  ";
                    combojune.Text = "  ";
                    combojuly.Text = "  ";
                    comboaugets.Text = "  ";
                    combosept.Text = "  ";
                    combooct.Text = "  ";
                    combonovem.Text = "  ";
                    combodec.Text = "  ";

                }
                con.Close();
            }
            else
            {
                DialogResult d2 = MessageBox.Show(" Please Fill the Empty Textboxs ", "Message", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void pictureBox9_Click(object sender, EventArgs e)
        {
            if (txtrgenumber.Text != "" && txtfullname.Text != "" && txtyear.Text != "" )
            {
                SqlConnection conn = new SqlConnection("Data Source=DESKTOP-J0M2Q6A\\SQLEXPRESS;Initial Catalog=nalandacollege;Integrated Security=True");
                conn.Open();
                SqlCommand cmd = new SqlCommand("UPDATE TeachetAttedace SET January=@January  ,February=@February , March=@March  ,  April=@April  , May=@May  ,  June=@June  , July=@July , August=@August , September=@September , October=@October , November=@November , December=@December        WHERE Reg_Number=@Reg_Number AND Full_Name=@Full_Name AND  Year=@Year", conn);
                cmd.Parameters.AddWithValue("@Reg_Number", int.Parse(txtrgenumber.Text));
                cmd.Parameters.AddWithValue("@Full_Name", txtfullname.Text);
                cmd.Parameters.AddWithValue("@Year", txtyear.Text);

                cmd.Parameters.AddWithValue("@January", comobojanu.Text);
                cmd.Parameters.AddWithValue("@February", combofeb.Text);
                cmd.Parameters.AddWithValue("@March", combomarch.Text);
                cmd.Parameters.AddWithValue("@April", comboapril.Text);
                cmd.Parameters.AddWithValue("@May", combomay.Text);
                cmd.Parameters.AddWithValue("@June", combojune.Text);
                cmd.Parameters.AddWithValue("@July", combojuly.Text);
                cmd.Parameters.AddWithValue("@August", comboaugets.Text);
                cmd.Parameters.AddWithValue("@September", combosept.Text);
                cmd.Parameters.AddWithValue("@October", combooct.Text);
                cmd.Parameters.AddWithValue("@November", combonovem.Text);
                cmd.Parameters.AddWithValue("@December", combodec.Text);

                cmd.ExecuteNonQuery();
                DialogResult d1 = MessageBox.Show("Attendance Update Successful", "Message", MessageBoxButtons.OK, MessageBoxIcon.Information);
                if (d1 == DialogResult.OK)
                {
                    txtrgenumber.Clear();
                    txtfullname.Clear();
                    txtyear.Clear();

                    comobojanu.Text = "  ";
                    combofeb.Text = "  ";
                    combomarch.Text = "  ";
                    comboapril.Text = "  ";
                    combomay.Text = "  ";
                    combojune.Text = "  ";
                    combojuly.Text = "  ";
                    comboaugets.Text = "  ";
                    combosept.Text = "  ";
                    combooct.Text = "  ";
                    combonovem.Text = "  ";
                    combodec.Text = "  ";

                }
                conn.Close();
            }
            else
            {
                DialogResult d2 = MessageBox.Show(" Please Fill the Empty Textbox ", "Message", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {
         
        }

        private void pictureBox12_Click(object sender, EventArgs e)
        {
            if (txtrgenumber.Text != "" && txtfullname.Text != "" && txtyear.Text != "" )
            {
                SqlConnection conn = new SqlConnection("Data Source=DESKTOP-J0M2Q6A\\SQLEXPRESS;Initial Catalog=nalandacollege;Integrated Security=True");
                conn.Open();
                SqlCommand cmd = new SqlCommand("Select * from TeachetAttedace where Reg_Number=@Reg_Number AND Full_Name=@Full_Name AND Year=@Year", conn);
                cmd.Parameters.AddWithValue("@Reg_Number", int.Parse(txtrgenumber.Text));
                cmd.Parameters.AddWithValue("@Full_Name", txtfullname.Text);
                cmd.Parameters.AddWithValue("@Year", txtyear.Text);
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);
                dataGridView1.DataSource = dt;
            }
            else
            {
                DialogResult d2 = MessageBox.Show(" Please Fill the Reg Number , Full name and Year ", "Message", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }

            if (txtrgenumber.Text != "" && txtfullname.Text != "" && txtyear.Text != "")
            {
                // all textbox thu
                string Readregnumber = txtrgenumber.Text.Trim();
                string yearreadrer = txtyear.Text.Trim();

                string constring = "Data Source=DESKTOP-J0M2Q6A\\SQLEXPRESS;Initial Catalog=nalandacollege;Integrated Security=True";
                string qury = "SELECT  January,    February,   March,   April,     May,    June,   July,   August,   September,   October,   November,   December FROM TeachetAttedace WHERE Reg_Number=@Reg_Number AND Full_Name=@Full_Name AND Year=@Year";
                using (SqlConnection con = new SqlConnection(constring))
                {
                    SqlCommand cmd = new SqlCommand(qury, con);
                    cmd.Parameters.AddWithValue("@Reg_Number", int.Parse(txtrgenumber.Text));
                    cmd.Parameters.AddWithValue("@Full_Name", txtfullname.Text);
                    cmd.Parameters.AddWithValue("@Year", txtyear.Text);
                    con.Open();
                    SqlDataReader readre = cmd.ExecuteReader();
                    if (readre.Read())
                    {

                        comobojanu.Text = readre["January"].ToString();
                        combofeb.Text = readre["February"].ToString();
                        combomarch.Text = readre["March"].ToString();
                        comboapril.Text = readre["April"].ToString();
                        combomay.Text = readre["May"].ToString();
                        combojune.Text = readre["June"].ToString();

                        combojuly.Text = readre["July"].ToString();
                        comboaugets.Text = readre["August"].ToString();
                        combosept.Text = readre["September"].ToString();
                        combooct.Text = readre["October"].ToString();
                        combonovem.Text = readre["November"].ToString();
                        combodec.Text = readre["December"].ToString();



                    }
                    else
                    {

                        comobojanu.Text = string.Empty;
                        combofeb.Text = string.Empty;
                        combomarch.Text = string.Empty;
                        comboapril.Text = string.Empty;
                        combomay.Text = string.Empty;
                        combojune.Text = string.Empty;

                        combojuly.Text = string.Empty;
                        comboaugets.Text = string.Empty;
                        combosept.Text = string.Empty;
                        combooct.Text = string.Empty;
                        combonovem.Text = string.Empty;
                        combodec.Text = string.Empty;

                        MessageBox.Show("No Matching Date Found", "Message", MessageBoxButtons.OK, MessageBoxIcon.Error);

                    }

                }
            }
            else
            {
                DialogResult d2 = MessageBox.Show(" Please Fill the Reg Number , Full name and Year", "Message", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }


        }

        private void pictureBox10_Click(object sender, EventArgs e)
        {
            if (txtrgenumber.Text != "" && txtfullname.Text != "" && txtyear.Text != "")
            {
                SqlConnection conn = new SqlConnection("Data Source=DESKTOP-J0M2Q6A\\SQLEXPRESS;Initial Catalog=nalandacollege;Integrated Security=True");
                conn.Open();
                SqlCommand cmd = new SqlCommand("Delete TeachetAttedace where Reg_Number=@Reg_Number AND Full_Name=@Full_Name AND Year=@Year", conn);
                cmd.Parameters.AddWithValue("@Reg_Number", int.Parse(txtrgenumber.Text));
                cmd.Parameters.AddWithValue("@Full_Name", txtfullname.Text);
                cmd.Parameters.AddWithValue("@Year", txtyear.Text);
                cmd.ExecuteNonQuery();
                conn.Close();
                MessageBox.Show("Delete the Data Successful", "Message", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                DialogResult d2 = MessageBox.Show(" Please Fill the Reg Number", "Message", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void pictureBox11_Click(object sender, EventArgs e)
        {
            txtrgenumber.Clear();
            txtfullname.Clear();
            txtyear.Clear();

            comobojanu.Text = "  ";
            combofeb.Text = "  ";
            combomarch.Text = "  ";
            comboapril.Text = "  ";
            combomay.Text = "  ";
            combojune.Text = "  ";
            combojuly.Text = "  ";
            comboaugets.Text = "  ";
            combosept.Text = "  ";
            combooct.Text = "  ";
            combonovem.Text = "  ";
            combodec.Text = "  ";
            txtrgenumber.Focus();

            // table
            SqlConnection conn = new SqlConnection("Data Source=DESKTOP-J0M2Q6A\\SQLEXPRESS;Initial Catalog=nalandacollege;Integrated Security=True");
            conn.Open();
            SqlDataAdapter sqlda = new SqlDataAdapter("SELECT * FROM TeachetAttedace ", conn);
            DataTable dt = new DataTable();
            sqlda.Fill(dt);
            dataGridView1.DataSource = dt;
        }

        private void FormTeachersAttdance_Load(object sender, EventArgs e)
        {
            // table
            SqlConnection conn = new SqlConnection("Data Source=DESKTOP-J0M2Q6A\\SQLEXPRESS;Initial Catalog=nalandacollege;Integrated Security=True");
            conn.Open();
            SqlDataAdapter sqlda = new SqlDataAdapter("SELECT * FROM TeachetAttedace ", conn);
            DataTable dt = new DataTable();
            sqlda.Fill(dt);
            dataGridView1.DataSource = dt;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            // table
            SqlConnection conn = new SqlConnection("Data Source=DESKTOP-J0M2Q6A\\SQLEXPRESS;Initial Catalog=nalandacollege;Integrated Security=True");
            conn.Open();
            SqlDataAdapter sqlda = new SqlDataAdapter("SELECT * FROM TeachetAttedace ", conn);
            DataTable dt = new DataTable();
            sqlda.Fill(dt);
            dataGridView1.DataSource = dt;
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
    }
}
