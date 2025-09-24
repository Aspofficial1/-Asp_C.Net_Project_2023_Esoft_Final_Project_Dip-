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
    public partial class FormRegisterstudent : Form
    {
        public FormRegisterstudent()
        {
            InitializeComponent();
        }

        private void pictureBox19_Click(object sender, EventArgs e)
        {
            FormStudent studentselectform = new FormStudent();
            studentselectform.Show();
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

        private void pictureBox7_Click(object sender, EventArgs e)
        {
            DialogResult d1 = MessageBox.Show("Do You Need  To Exit ? ", "Message", MessageBoxButtons.YesNo, MessageBoxIcon.Error);
            if (d1 == DialogResult.Yes)
            {
                Application.Exit();
            }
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

        private void pictureBox20_Click(object sender, EventArgs e)
        {
            FormStudent6to9 student6to11 = new FormStudent6to9();
            student6to11.Show();
            this.Hide();
        }

        private void pictureBox13_Click(object sender, EventArgs e)
        {
            Formstudent12to13 student12to13 = new Formstudent12to13();
            student12to13.Show();
            this.Hide();
        }
    }
}
