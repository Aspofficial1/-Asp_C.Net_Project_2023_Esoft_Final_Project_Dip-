using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace WindowsFormsApplication13
{
    public partial class FormStudent : Form
    {
        public FormStudent()
        {
            InitializeComponent();
        }

        private void pictureBox3_Click(object sender, EventArgs e)
        {
            FormDashboard dashboard = new FormDashboard();
            dashboard.Show();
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
            FormRegisterstudent studentresgister = new FormRegisterstudent();
            studentresgister.Show();
            this.Hide();
        }

        private void pictureBox21_Click(object sender, EventArgs e)
        {
            FormAttndaceDashBoard attadcedashboard = new FormAttndaceDashBoard();
            attadcedashboard.Show();
            this.Hide();
        }

        private void pictureBox5_Click(object sender, EventArgs e)
        {

        }

        private void pictureBox22_Click(object sender, EventArgs e)
        {
            FormResultDas resultdas = new FormResultDas();
            resultdas.Show();
            this.Hide();
        }

        private void pictureBox23_Click(object sender, EventArgs e)
        {
            FormstudentFee fee = new FormstudentFee();
            fee.Show();
            this.Hide();
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            timer1.Enabled = true;
            progressBar1.Increment(1);
            if (progressBar1.Value == 18)
            {
                timer1.Enabled = false;
                panel3.Visible = false;
            }
        }

        private void FormStudent_Load(object sender, EventArgs e)
        {
            panel3.Visible = true;
        }

        private void pictureBox24_Click(object sender, EventArgs e)
        {
            panel3.Visible = false;
        }

        private void pictureBox12_Click(object sender, EventArgs e)
        {
            formstudntlist studentlistview = new formstudntlist();
            studentlistview.Show();
            this.Hide();
        }
    }
}
