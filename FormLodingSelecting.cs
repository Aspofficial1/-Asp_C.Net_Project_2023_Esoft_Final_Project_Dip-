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
    public partial class FormLodingSelecting : Form
    {
        public FormLodingSelecting()
        {
            InitializeComponent();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            DialogResult d1 = MessageBox.Show("Do You Need Exit ? ", "Message", MessageBoxButtons.YesNo, MessageBoxIcon.Error);
            if (d1 == DialogResult.Yes)
            {
                Application.Exit();
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Form1 systemlogin = new Form1();
            systemlogin.Show();
            this.Hide();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            FormAdminPassWord admindatabass = new FormAdminPassWord();
            admindatabass.Show();
            this.Hide();
        }

        private void radioButton1_CheckedChanged(object sender, EventArgs e)
        {
            panel2.Visible = true;
            panel4.Visible = false;
        }

        private void radioButton2_CheckedChanged(object sender, EventArgs e)
        {
            panel2.Visible = false;
            panel4.Visible = true;
        }

        private void FormLodingSelecting_Load(object sender, EventArgs e)
        {
            panel2.Visible = false;
            panel4.Visible = false;
            
        }
    }
}
