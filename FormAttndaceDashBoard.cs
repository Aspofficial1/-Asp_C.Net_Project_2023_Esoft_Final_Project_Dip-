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
    public partial class FormAttndaceDashBoard : Form
    {
        public FormAttndaceDashBoard()
        {
            InitializeComponent();
        }

        private void pictureBox19_Click(object sender, EventArgs e)
        {
            FormStudent studnetdashboard = new FormStudent();
            studnetdashboard.Show();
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
            FormStudent studnetdashboard = new FormStudent();
            studnetdashboard.Show();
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

        private void pictureBox9_Click(object sender, EventArgs e)
        {
            FormStudentAtt moth = new FormStudentAtt();
            moth.Show();
            this.Hide();
        }

        private void pictureBox8_Click(object sender, EventArgs e)
        {
            Form2 StAttDay = new Form2();
            StAttDay.Show();
            this.Hide();
        }

        private void label5_Click(object sender, EventArgs e)
        {

        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            timer1.Enabled = true;
            progressBar1.Increment(1);
            if (progressBar1.Value == 20)
            {
                timer1.Enabled = false;
                panel3.Visible = false;

            }
        }

        private void pictureBox24_Click(object sender, EventArgs e)
        {
            panel3.Visible = false;
        }

        private void FormAttndaceDashBoard_Load(object sender, EventArgs e)
        {
            panel3.Visible = true;
        }
    }
}
