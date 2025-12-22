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
            panel1.Visible = true;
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
            var validate = Person.Validation();
            if (validate.IsValide)
            {
                persons.Add(Person);
                DgvReLoad();
                pnl.Visible = false;
                panel1.Visible = false;
                btnadd.Enabled = true;
                btnchange.Enabled = true;
                btnremove.Enabled = true;
            }
            else
                Payam.SendPayam(validate.ErrorMessage);
        }
        public void Add(Person Person)//add txt to instance person
        {
            Person.Name = txtName.Text;
            Person.LastName = txtLastname.Text;
            Person.CodeNationality = txtCode.Text;
            if (rdbman.Checked)
                Person.Gender = Gendar.man;
            else if (rdbwoman.Checked)
                Person.Gender = Gendar.woman;
            else
                Person.Gender = Gendar.perferNotToSay;
            Person.Id += 1;
        }
        private void Form1_Load(object sender, EventArgs e)
        {
            DgvReLoad();
            btnchange.Enabled = false;
            btnremove.Enabled = false;
        }

        private void DgvReLoad()
        {
            dataGridView1.DataSource = persons.ToList();
        }

        private void button1_Click_1(object sender, EventArgs e)//remove items
        {
            if (dataGridView1.SelectedRows.Count > 0)
            {
                int index = dataGridView1.SelectedRows[0].Index;
                persons.RemoveAt(index);
                DgvReLoad();
            }
        }

        private void button2_Click(object sender, EventArgs e)// edit butto
        {
            if (dataGridView1.SelectedRows.Count > 0)
            {
                pnl.Visible = true;
                panel1.Visible = true;
                btnsave.Visible = false;
                btnupdate.Visible = true;
                edit();
            }
            else
                Payam.SendPayam("select a row to edit");

        }
        public void edit()//fill out textbox
        {

            int index = dataGridView1.SelectedRows[0].Index;
            txtName.Text = persons[index].Name;
            txtLastname.Text = persons[index].LastName;
            txtCode.Text = persons[index].CodeNationality;
            if (persons[index].Gender == Gendar.woman)
                rdbwoman.Checked = true;
            else
                if (persons[index].Gender == Gendar.man)
                rdbman.Checked = true;
            else
                rdbprefer.Checked = true;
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
            var validate = person.Validation();
            if (validate.IsValide)
            {
                int index = dataGridView1.SelectedRows[0].Index;
                persons[index].Name = txtName.Text;
                persons[index].LastName = txtLastname.Text;
                persons[index].CodeNationality = txtCode.Text;
                if (rdbman.Checked)
                    persons[index].Gender = Gendar.man;
                else if (rdbwoman.Checked)
                    persons[index].Gender = Gendar.woman;
                else
                    persons[index].Gender = Gendar.perferNotToSay;
                DgvReLoad();

                pnl.Visible = false;
                panel1.Visible = false;
                btnadd.Enabled = true;
                btnchange.Enabled = true;
                btnremove.Enabled = true;
            }
            else
                MessageBox.Show(validate.ErrorMessage);

        }
    }
}
