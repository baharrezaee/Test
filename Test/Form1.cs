using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics.Eventing.Reader;
using System.Drawing;
using System.Linq;
using System.Management.Instrumentation;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Test
{
    public partial class Form1 : Form
    {
        List<Person> persons = new List<Person>();
        public Form1()
        {
            InitializeComponent();
        }
        private void button1_Click(object sender, EventArgs e)
        {
            pnl.Visible = true;
            btnadd.Enabled = false;
            btnupdate.Visible = false;
            btnsave.Visible = true;
            txtCode.Text = "";
            txtLastname.Text = "";
            txtName.Text = "";
        }

        private void btnsave_Click(object sender, EventArgs e)// add user
        {
            Person Person = new Person();
            Add(Person);
            Isvalid(Person);
        }
        public void Isvalid(Person Person) // data vlidation
        {
            var validate = Person.validation();
            if (validate.IsValide)
            {
                persons.Add(Person);
                dgv();
                pnl.Visible = false;
                btnadd.Enabled = true;
                btnchange.Enabled = true;
                btnremove.Enabled = true;
            }
            else
                MessageBox.Show(validate.ErrorMessage);
        }
        public void Add(Person Person)//add txt to instance person
        {
            Person.Name = txtName.Text;
            Person.LastName = txtLastname.Text;
            Person.CodeNationality = txtCode.Text;
            Person.Gender = cmbgender.Text;
            Person.Id += 1;
        }
        private void Form1_Load(object sender, EventArgs e)
        {
            dgv();
            btnchange.Enabled = false;
            btnremove.Enabled = false;
        }

        private void dgv()
        {
            dataGridView1.DataSource = persons.ToList();
        }

        private void button1_Click_1(object sender, EventArgs e)//remove items
        {
            if (dataGridView1.SelectedRows.Count > 0)
            {
                int index = dataGridView1.SelectedRows[0].Index;
                persons.RemoveAt(index);
                dgv();
            }
        }

        private void button2_Click(object sender, EventArgs e)// edit button
        {
            pnl.Visible = true;
            btnsave.Visible = false;
            btnupdate.Visible = true;
            edit();
        }
        public void edit()//fill out textbox
        {
            if (dataGridView1.SelectedRows.Count > 0)
            {
                int index = dataGridView1.SelectedRows[0].Index;
                txtName.Text = persons[index].Name;
                txtLastname.Text = persons[index].LastName;
                txtCode.Text = persons[index].CodeNationality;
                cmbgender.Text = persons[index].Gender;

            }
            else
                MessageBox.Show("select a row to edit");

        }
        private void txtName_KeyPress(object sender, KeyPressEventArgs e)
        {
            if ((char.IsDigit(e.KeyChar)))
                e.Handled = true;
        }

        private void txtLastname_KeyPress(object sender, KeyPressEventArgs e)
        {
            if ((char.IsDigit(e.KeyChar)))
                e.Handled = true;
        }

        private void txtCode_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!(char.IsDigit(e.KeyChar)))
                e.Handled = true;
        }

        private void button1_Click_2(object sender, EventArgs e)//validation for update
        {
            Person person = new Person();
            Add(person);
              var validate = person.validation();
              if (validate.IsValide)
              {
                  int index = dataGridView1.SelectedRows[0].Index;
                  persons[index].Name = txtName.Text;
                  persons[index].LastName = txtLastname.Text;
                  persons[index].CodeNationality = txtCode.Text;
                  persons[index].Gender = cmbgender.Text;
                  dgv();

                  pnl.Visible = false;
                  btnadd.Enabled = true;
                  btnchange.Enabled = true;
                  btnremove.Enabled = true;
              }
              else
                  MessageBox.Show(validate.ErrorMessage);

        }
    }
}
