using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Test
{
    public partial class Form1 : Form
    {
        List<person> persons=new List<person>();
        public Form1()
        {
            InitializeComponent();
        }
        private void button1_Click(object sender, EventArgs e)
        {
            pnl.Visible = true;
            txtCode.Text = "";
            txtLastname.Text = "";
            txtName.Text = "";

            btnadd.Enabled = false;
        }

        private void btnsave_Click(object sender, EventArgs e)
        {
            person personC = new person();
            personC.name = txtName.Text;
            personC.lastName = txtLastname.Text;
            personC.code_n = txtCode.Text;
            personC.gender = cmbgender.Text;
            persons.Add(personC);
            dgv();
            pnl.Visible = false;
            btnadd.Enabled = true;
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            dgv();
        }

        private void dgv()
        {
            dataGridView1.DataSource = persons.ToList();
        }
    }
}
