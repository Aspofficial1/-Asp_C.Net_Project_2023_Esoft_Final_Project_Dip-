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
    public partial class FormTacherDashboard : Form
    {
        public FormTacherDashboard()
        {
            InitializeComponent();
        }

        private void pictureBox7_Click(object sender, EventArgs e)
        {
           
        }

        private void pictureBox3_Click(object sender, EventArgs e)
        {
            
        }

        private void pictureBox5_Click(object sender, EventArgs e)
        {
            
        }

        private void pictureBox4_Click(object sender, EventArgs e)
        {
            FormAdminDashboard admindashboard = new FormAdminDashboard();
            admindashboard.Show();
            this.Hide();
        }

        private void pictureBox3_Click_1(object sender, EventArgs e)
        {
            FormDashboard dashboard = new FormDashboard();
            dashboard.Show();
            this.Hide();
        }

        private void pictureBox5_Click_1(object sender, EventArgs e)
        {
            FormStudent student = new FormStudent();
            student.Show();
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

        private void pictureBox21_Click(object sender, EventArgs e)
        {
            FormTeacherRegister teacheradd = new FormTeacherRegister();
            teacheradd.Show();
            this.Hide();
        }

        private void pictureBox19_Click(object sender, EventArgs e)
        {
            FormTeachersAttdance teacherAdddacen = new FormTeachersAttdance();
            teacherAdddacen.Show();
            this.Hide();
        }

        private void pictureBox23_Click(object sender, EventArgs e)
        {
            FormTachersSalery teachersSalery = new FormTachersSalery();
            teachersSalery.Show();
            this.Hide();
        }

        private void FormTacherDashboard_Load(object sender, EventArgs e)
        {
            panel3.Visible = true;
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

        private void pictureBox11_Click(object sender, EventArgs e)
        {
            FormTeacherTable table = new FormTeacherTable();
            table.Show();
            this.Hide();
        }
    }
}
