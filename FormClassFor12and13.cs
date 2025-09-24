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
    public partial class FormClassFor12and13 : Form
    {
        public FormClassFor12and13()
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
            FormRegisterstudent studentreg = new FormRegisterstudent();
            studentreg.Show();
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

        private void pictureBox8_Click(object sender, EventArgs e)
        {
            Formstudent12and13SBio bio = new Formstudent12and13SBio();
            bio.Show();
            this.Hide();
        }

        private void label12_Click(object sender, EventArgs e)
        {

        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void pictureBox9_Click(object sender, EventArgs e)
        {
            FormmathsSinhala12 maths = new FormmathsSinhala12();
            maths.Show();
            this.Hide();
        }

        private void pictureBox10_Click(object sender, EventArgs e)
        {
            Formart12sinhala art = new Formart12sinhala();
            art.Show();
            this.Hide();
        }

        private void pictureBox11_Click(object sender, EventArgs e)
        {
            Formcommeac12Sinhala comz = new Formcommeac12Sinhala();
            comz.Show();
            this.Hide();
        }
    }
}
