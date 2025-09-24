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
    public partial class FormDashboard : Form
    {
        public FormDashboard()
        {
            InitializeComponent();
        }

        private void pictureBox3_Click(object sender, EventArgs e)
        {

        }

        private void pictureBox5_Click(object sender, EventArgs e)
        {
           
        }

        private void pictureBox6_Click(object sender, EventArgs e)
        {
            
        }

        private void pictureBox4_Click(object sender, EventArgs e)
        {
           
        }

        private void pictureBox7_Click(object sender, EventArgs e)
        {
            
        }

        private void pictureBox5_Click_1(object sender, EventArgs e)
        {
            FormStudent student = new FormStudent();
            student.Show();
            this.Hide();
        }

        private void pictureBox6_Click_1(object sender, EventArgs e)
        {
            FormTacherDashboard teacherdahboard = new FormTacherDashboard();
            teacherdahboard.Show();
            this.Hide();
        }

        private void pictureBox4_Click_1(object sender, EventArgs e)
        {
            FormAdminDashboard admindashboard = new FormAdminDashboard();
            admindashboard.Show();
            this.Hide();
        }

        private void pictureBox7_Click_1(object sender, EventArgs e)
        {
            DialogResult d1 = MessageBox.Show("Do You Need  To Exit ? ", "Message", MessageBoxButtons.YesNo, MessageBoxIcon.Error);
            if (d1 == DialogResult.Yes)
            {
                Application.Exit();
            }
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            timer1.Enabled = true;
            progressBar1.Increment(1);
            if (progressBar1.Value == 50)
            {
                timer1.Enabled = false;
                panel3.Visible = false;
            }
        }

        private void FormDashboard_Load(object sender, EventArgs e)
        {
            panel3.Visible = true;
            txtSSM.Visible = false;
            btnSSM.Visible = false;
            radioButton1.Checked = false;


            // count 6 to 9 sinhala

            SqlConnection conn = new SqlConnection("Data Source=DESKTOP-J0M2Q6A\\SQLEXPRESS;Initial Catalog=nalandacollege;Integrated Security=True");
            conn.Open();
            SqlCommand cmd = new SqlCommand("SELECT Count(Reg_Number)  FROM StudentResgister6to11 ", conn);
            var count = cmd.ExecuteScalar();
            label26.Text = count.ToString();
            conn.Close();

            // count 6 to 9 englsih

            SqlConnection connE = new SqlConnection("Data Source=DESKTOP-J0M2Q6A\\SQLEXPRESS;Initial Catalog=nalandacollege;Integrated Security=True");
            connE.Open();
            SqlCommand cmdE = new SqlCommand("SELECT Count(Reg_Number)  FROM student6to11E ", connE);
            var countE = cmdE.ExecuteScalar();
            label32.Text = countE.ToString();
            connE.Close();

            // count 12 bio sinhala

            SqlConnection Cbios = new SqlConnection("Data Source=DESKTOP-J0M2Q6A\\SQLEXPRESS;Initial Catalog=nalandacollege;Integrated Security=True");
            Cbios.Open();
            SqlCommand Cmdbios = new SqlCommand("SELECT Count(Reg_Number)  FROM Student12and13bioSinhala ", Cbios);
            var Countbios = Cmdbios.ExecuteScalar();
            label36.Text = Countbios.ToString();
            Cbios.Close();

            // count 12 bio English

            SqlConnection Cbioe = new SqlConnection("Data Source=DESKTOP-J0M2Q6A\\SQLEXPRESS;Initial Catalog=nalandacollege;Integrated Security=True");
            Cbioe.Open();
            SqlCommand Cmdbioe = new SqlCommand("SELECT Count(Reg_Number)  FROM student12and13bioEnglish ", Cbioe);
            var Countbioe = Cmdbioe.ExecuteScalar();
            label40.Text = Countbioe.ToString();
            Cbioe.Close();


            //count maths sinhala 

            SqlConnection cmathSS = new SqlConnection("Data Source=DESKTOP-J0M2Q6A\\SQLEXPRESS;Initial Catalog=nalandacollege;Integrated Security=True");
            cmathSS.Open();
            SqlCommand cmdmathss = new SqlCommand("SELECT Count(Reg_Number)  FROM Studentmaths12to13Sinhala ", cmathSS);
            var countmahtss = cmdmathss.ExecuteScalar();
            label44.Text = countmahtss.ToString();
            cmathSS.Close();

            //count maths english 

            SqlConnection cmathSe = new SqlConnection("Data Source=DESKTOP-J0M2Q6A\\SQLEXPRESS;Initial Catalog=nalandacollege;Integrated Security=True");
            cmathSe.Open();
            SqlCommand cmdmathse = new SqlCommand("SELECT Count(Reg_Number)  FROM Studentmaths12to13Sinhala ", cmathSe);
            var countmahtse = cmdmathse.ExecuteScalar();
            label48.Text = countmahtse.ToString();
            cmathSe.Close();

            //count commrece sinhala

            SqlConnection ConCorS = new SqlConnection("Data Source=DESKTOP-J0M2Q6A\\SQLEXPRESS;Initial Catalog=nalandacollege;Integrated Security=True");
            ConCorS.Open();
            SqlCommand CmdConzrS = new SqlCommand("SELECT Count(Reg_Number)  FROM Studentcommaerx12to13englsih ", ConCorS);
            var CountConzS = CmdConzrS.ExecuteScalar();
            label58.Text = CountConzS.ToString();
            ConCorS.Close();

            //count commrece english

            SqlConnection ConCorE = new SqlConnection("Data Source=DESKTOP-J0M2Q6A\\SQLEXPRESS;Initial Catalog=nalandacollege;Integrated Security=True");
            ConCorE.Open();
            SqlCommand CmdConzrE = new SqlCommand("SELECT Count(Reg_Number)  FROM StudentCommerz12to13Englsih ", ConCorE);
            var CountConzE = CmdConzrE.ExecuteScalar();
            label62.Text = CountConzE.ToString();
            ConCorE.Close();



            //count art english

            SqlConnection conArtE = new SqlConnection("Data Source=DESKTOP-J0M2Q6A\\SQLEXPRESS;Initial Catalog=nalandacollege;Integrated Security=True");
            conArtE.Open();
            SqlCommand CmdArte = new SqlCommand("SELECT Count(Reg_Number)  FROM StudentsArt12to13Englsih ", conArtE);
            var CountAetE = CmdArte.ExecuteScalar();
            label54.Text = CountAetE.ToString();
            conArtE.Close();

            //count art sinhla

            SqlConnection conArtS = new SqlConnection("Data Source=DESKTOP-J0M2Q6A\\SQLEXPRESS;Initial Catalog=nalandacollege;Integrated Security=True");
            conArtS.Open();
            SqlCommand CmdArtS = new SqlCommand("SELECT Count(Reg_Number)  FROM StudentsArt12to13Sinhala ", conArtS);
            var CountAetS = CmdArtS.ExecuteScalar();
            label65.Text = CountAetS.ToString();
            conArtS.Close();



            //teachers

            SqlConnection ConTea = new SqlConnection("Data Source=DESKTOP-J0M2Q6A\\SQLEXPRESS;Initial Catalog=nalandacollege;Integrated Security=True");
            ConTea.Open();
            SqlCommand cmdteac = new SqlCommand("SELECT Count(Reg_Number)  FROM TeachersRegister ", ConTea);
            var countteac = cmdteac.ExecuteScalar();
            label72.Text = countteac.ToString();
            ConTea.Close();

            //empollyee

            SqlConnection ConEp = new SqlConnection("Data Source=DESKTOP-J0M2Q6A\\SQLEXPRESS;Initial Catalog=nalandacollege;Integrated Security=True");
            ConEp.Open();
            SqlCommand cmdep = new SqlCommand("SELECT Count(Reg_Number)  FROM WokersResgister ", ConEp);
            var countepc = cmdep.ExecuteScalar();
            label74.Text = countepc.ToString();
            ConEp.Close();



            //free

            SqlConnection confee = new SqlConnection("Data Source=DESKTOP-J0M2Q6A\\SQLEXPRESS;Initial Catalog=nalandacollege;Integrated Security=True");
            confee.Open();
            SqlCommand cmdfee = new SqlCommand("SELECT Count(Reg_Number)  FROM studentFee ", confee);
            var countfee = cmdfee.ExecuteScalar();
            label81.Text = countfee.ToString();
            confee.Close();



        }

        private void pictureBox10_Click(object sender, EventArgs e)
        {
            panel3.Visible = false;
        }

        private void radioButton1_CheckedChanged(object sender, EventArgs e)
        {
            txtEEM.Visible = false;
            btnEEM.Visible = false;
            btnSSM.Visible = true;
            txtSSM.Visible = true;
            txtEEM.Clear();
            txtSSM.Clear();
            panel11.Visible = false;
        }

        private void btnback_Click(object sender, EventArgs e)
        {
            panel9.Visible = false;
        }

        private void radioButton2_CheckedChanged(object sender, EventArgs e)
        {
            txtEEM.Visible = true;
            btnEEM.Visible = true;
            btnSSM.Visible = false;
            txtSSM.Visible = false;
            txtEEM.Clear();
            txtSSM.Clear();
            panel9.Visible = false;
        }

        private void btnSSM_Click(object sender, EventArgs e)
        {
            // sinhala
            panel9.Visible = true;
            SqlConnection conn = new SqlConnection("Data Source=DESKTOP-J0M2Q6A\\SQLEXPRESS;Initial Catalog=nalandacollege;Integrated Security=True");
            conn.Open();
            SqlCommand cmd = new SqlCommand("Select * from StudentResgister6to11 where Reg_Number=@Reg_Number", conn);
            cmd.Parameters.AddWithValue("@Reg_Number", int.Parse(txtSSM.Text));
            SqlDataAdapter da = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            da.Fill(dt);
            dataGridView1.DataSource = dt;
            txtSSM.Clear();
        }

        private void panel10_Paint(object sender, PaintEventArgs e)
        {
            
        }

        private void button1_Click(object sender, EventArgs e)
        {
            panel11.Visible = false;
        }

        private void btnEEM_Click(object sender, EventArgs e)
        {
            // englsih
            panel11.Visible = true;
            SqlConnection conn = new SqlConnection("Data Source=DESKTOP-J0M2Q6A\\SQLEXPRESS;Initial Catalog=nalandacollege;Integrated Security=True");
            conn.Open();
            SqlCommand cmd = new SqlCommand("Select * from student6to11E where Reg_Number=@Reg_Number", conn);
            cmd.Parameters.AddWithValue("@Reg_Number", int.Parse(txtEEM.Text));
            SqlDataAdapter da = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            da.Fill(dt);
            dataGridView2.DataSource = dt;
            txtEEM.Clear();
        }

        private void panel12_Paint(object sender, PaintEventArgs e)
        {
            
        }

        private void btnBIO_Click(object sender, EventArgs e)
        {
            // sinhala bio
            panel9.Visible = true;
            SqlConnection conn = new SqlConnection("Data Source=DESKTOP-J0M2Q6A\\SQLEXPRESS;Initial Catalog=nalandacollege;Integrated Security=True");
            conn.Open();
            SqlCommand cmd = new SqlCommand("Select * from Student12and13bioSinhala where Reg_Number=@Reg_Number", conn);
            cmd.Parameters.AddWithValue("@Reg_Number", int.Parse(txtBIO.Text));
            SqlDataAdapter da = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            da.Fill(dt);
            dataGridView1.DataSource = dt;
            txtBIO.Clear();
        }

        private void radioButton4_CheckedChanged(object sender, EventArgs e)
        {
            txtEBIO.Visible = false;
            btnEBIO.Visible = false;
            txtBIO.Visible = true;
            btnBIO.Visible = true;
            txtEBIO.Clear();
            txtBIO.Clear();
            panel11.Visible = false;
        }

        private void radioButton3_CheckedChanged(object sender, EventArgs e)
        {
            txtBIO.Visible = false;
            btnBIO.Visible = false;
            txtEBIO.Visible = true;
            btnEBIO.Visible = true;
            txtEBIO.Clear();
            txtBIO.Clear();
            panel9.Visible = false;

        }

        private void btnEBIO_Click(object sender, EventArgs e)
        {
            // englsih
            panel11.Visible = true;
            SqlConnection conn = new SqlConnection("Data Source=DESKTOP-J0M2Q6A\\SQLEXPRESS;Initial Catalog=nalandacollege;Integrated Security=True");
            conn.Open();
            SqlCommand cmd = new SqlCommand("Select * from student12and13bioEnglish where Reg_Number=@Reg_Number", conn);
            cmd.Parameters.AddWithValue("@Reg_Number", int.Parse(txtEBIO.Text));
            SqlDataAdapter da = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            da.Fill(dt);
            dataGridView2.DataSource = dt;
            txtEBIO.Clear();
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {
            radioButton1.Checked = false;
        }

        private void txtEBIO_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnSmaths_Click(object sender, EventArgs e)
        {
            // sinhala math
            panel9.Visible = true;
            SqlConnection conn = new SqlConnection("Data Source=DESKTOP-J0M2Q6A\\SQLEXPRESS;Initial Catalog=nalandacollege;Integrated Security=True");
            conn.Open();
            SqlCommand cmd = new SqlCommand("Select * from Studentmaths12to13Sinhala where Reg_Number=@Reg_Number", conn);
            cmd.Parameters.AddWithValue("@Reg_Number", int.Parse(txtSmaths.Text));
            SqlDataAdapter da = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            da.Fill(dt);
            dataGridView1.DataSource = dt;
            txtBIO.Clear();
        }

        private void radioButton6_CheckedChanged(object sender, EventArgs e)
        {
            //sinhala
            txtEmaths.Visible = false;
            btnEmaths.Visible = false;
            txtSmaths.Visible = true;
            btnSmaths.Visible = true;
            txtSmaths.Clear();
            txtEmaths.Clear();
            panel11.Visible = false;
        }

        private void radioButton5_CheckedChanged(object sender, EventArgs e)
        {
            // english
            txtEmaths.Visible = true;
            btnEmaths.Visible = true;
            txtSmaths.Visible = false;
            btnSmaths.Visible = false;
            txtSmaths.Clear();
            txtEmaths.Clear();
            panel9.Visible = false;
        }

        private void btnEmaths_Click(object sender, EventArgs e)
        {
            // englsih
            panel11.Visible = true;
            SqlConnection conn = new SqlConnection("Data Source=DESKTOP-J0M2Q6A\\SQLEXPRESS;Initial Catalog=nalandacollege;Integrated Security=True");
            conn.Open();
            SqlCommand cmd = new SqlCommand("Select * from StudentMaths12to13english where Reg_Number=@Reg_Number", conn);
            cmd.Parameters.AddWithValue("@Reg_Number", int.Parse(txtEmaths.Text));
            SqlDataAdapter da = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            da.Fill(dt);
            dataGridView2.DataSource = dt;
            txtEBIO.Clear();
        }

        private void btnScomz_Click(object sender, EventArgs e)
        {
            // sinhala comz
            panel9.Visible = true;
            SqlConnection conn = new SqlConnection("Data Source=DESKTOP-J0M2Q6A\\SQLEXPRESS;Initial Catalog=nalandacollege;Integrated Security=True");
            conn.Open();
            SqlCommand cmd = new SqlCommand("Select * from Studentcommaerx12to13englsih where Reg_Number=@Reg_Number", conn);
            cmd.Parameters.AddWithValue("@Reg_Number", int.Parse(txtScomz.Text));
            SqlDataAdapter da = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            da.Fill(dt);
            dataGridView1.DataSource = dt;
            txtBIO.Clear();
        }

        private void radioButton8_CheckedChanged(object sender, EventArgs e)
        {
            txtScomz.Visible = true;
            btnScomz.Visible = true;
            txtEcomz.Visible = false;
            btnEcomz.Visible = false;
            txtEcomz.Clear();
            txtScomz.Clear();
            panel11.Visible = false;
        }

        private void radioButton7_CheckedChanged(object sender, EventArgs e)
        {
            txtScomz.Visible = false;
            btnScomz.Visible = false;
            txtEcomz.Visible = true;
            btnEcomz.Visible = true;
            txtEcomz.Clear();
            txtScomz.Clear();
            panel9.Visible = false;
        }

        private void btnEcomz_Click(object sender, EventArgs e)
        {
            // englsih
            panel11.Visible = true;
            SqlConnection conn = new SqlConnection("Data Source=DESKTOP-J0M2Q6A\\SQLEXPRESS;Initial Catalog=nalandacollege;Integrated Security=True");
            conn.Open();
            SqlCommand cmd = new SqlCommand("Select * from StudentCommerz12to13Englsih where Reg_Number=@Reg_Number", conn);
            cmd.Parameters.AddWithValue("@Reg_Number", int.Parse(txtEcomz.Text));
            SqlDataAdapter da = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            da.Fill(dt);
            dataGridView2.DataSource = dt;
            txtEBIO.Clear();
        }

        private void BtnEart_Click(object sender, EventArgs e)
        {
            // englsih
            panel11.Visible = true;
            SqlConnection conn = new SqlConnection("Data Source=DESKTOP-J0M2Q6A\\SQLEXPRESS;Initial Catalog=nalandacollege;Integrated Security=True");
            conn.Open();
            SqlCommand cmd = new SqlCommand("Select * from StudentsArt12to13Englsih where Reg_Number=@Reg_Number", conn);
            cmd.Parameters.AddWithValue("@Reg_Number", int.Parse(TxtEart.Text));
            SqlDataAdapter da = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            da.Fill(dt);
            dataGridView2.DataSource = dt;
            txtEBIO.Clear();
        }

        private void btnSart_Click(object sender, EventArgs e)
        {
            // sinhala art
            panel9.Visible = true;
            SqlConnection conn = new SqlConnection("Data Source=DESKTOP-J0M2Q6A\\SQLEXPRESS;Initial Catalog=nalandacollege;Integrated Security=True");
            conn.Open();
            SqlCommand cmd = new SqlCommand("Select * from StudentsArt12to13Sinhala where Reg_Number=@Reg_Number", conn);
            cmd.Parameters.AddWithValue("@Reg_Number", int.Parse(txtSart.Text));
            SqlDataAdapter da = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            da.Fill(dt);
            dataGridView1.DataSource = dt;
            txtBIO.Clear();
        }

        private void radioButton10_CheckedChanged(object sender, EventArgs e)
        {
            TxtEart.Visible = false;
            BtnEart.Visible = false;
            txtSart.Visible = true;
            btnSart.Visible = true;
            TxtEart.Clear();
            txtSart.Clear();
            panel11.Visible = false;
        }

        private void radioButton9_CheckedChanged(object sender, EventArgs e)
        {
            TxtEart.Visible = true;
            BtnEart.Visible = true;
            txtSart.Visible = false;
            btnSart.Visible = false;
            TxtEart.Clear();
            txtSart.Clear();
            panel9.Visible = false;
        }

        private void pictureBox17_Click(object sender, EventArgs e)
        {
            panel43.Visible = true;
        }

        private void panel50_Paint(object sender, PaintEventArgs e)
        {
        }

        private void label66_Click(object sender, EventArgs e)
        {
           
        }

        private void pictureBox22_Click(object sender, EventArgs e)
        {
            panel43.Visible = false;
        }

        private void radioButton12_CheckedChanged(object sender, EventArgs e)
        {
            Btnteacher.Visible = true;
            btnEmpolyee.Visible = false;
            txtTandE.Clear();
        }

        private void radioButton11_CheckedChanged(object sender, EventArgs e)
        {
            Btnteacher.Visible = false;
            btnEmpolyee.Visible = true;
            txtTandE.Clear();
        }

        private void Btnteacher_Click(object sender, EventArgs e)
        {
            // teachers
            panel62.Visible = true;
            SqlConnection conn = new SqlConnection("Data Source=DESKTOP-J0M2Q6A\\SQLEXPRESS;Initial Catalog=nalandacollege;Integrated Security=True");
            conn.Open();
            SqlCommand cmd = new SqlCommand("Select * from TeachersRegister where Reg_Number=@Reg_Number", conn);
            cmd.Parameters.AddWithValue("@Reg_Number", int.Parse(txtTandE.Text));
            SqlDataAdapter da = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            da.Fill(dt);
            dataGridView3.DataSource = dt;
        }

        private void button2_Click(object sender, EventArgs e)
        {
            panel62.Visible = false;
        }

        private void btnEmpolyee_Click(object sender, EventArgs e)
        {
            // employee
            panel62.Visible = true;
            SqlConnection conn = new SqlConnection("Data Source=DESKTOP-J0M2Q6A\\SQLEXPRESS;Initial Catalog=nalandacollege;Integrated Security=True");
            conn.Open();
            SqlCommand cmd = new SqlCommand("Select * from WokersResgister where Reg_Number=@Reg_Number", conn);
            cmd.Parameters.AddWithValue("@Reg_Number",txtTandE.Text);
            SqlDataAdapter da = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            da.Fill(dt);
            dataGridView3.DataSource = dt;
        }

        private void pictureBox3_Click_1(object sender, EventArgs e)
        {

        }

        private void panel63_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}
