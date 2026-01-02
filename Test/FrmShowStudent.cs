using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Linq;
using static System.Runtime.CompilerServices.RuntimeHelpers;

namespace Test
{
    public partial class FrmShowStudent : Form
    {
        StudentManager studentList;
        public FrmShowStudent()
        {
            InitializeComponent();
            if (studentList == null)
                studentList = new StudentManager();
            StudentManager.Reload_DataGridView += ReloadDGV;
        }

        private void btnadd_Click(object sender, EventArgs e)
        {
            var frmstudent = new frmStudent();
            frmstudent.ShowDialog();
        }
        private void ReloadDGV()
        {
            studentdgv.DataSource = studentList.GetStudent().ToList();
        }

        private void btnremove_Click(object sender, EventArgs e)
        {
            if (studentdgv.SelectedRows.Count > 0)
            {
                int index = studentdgv.SelectedRows[0].Index;
                StudentManager stmanager = new StudentManager();
                stmanager.Remove(index);
            }
            else
                Payam.SendPayam(Message.SelectRow);

        }

        private void FrmShowStudent_Load(object sender, EventArgs e)
        {
            ReloadDGV();
        }

        private void btngetall_Click(object sender, EventArgs e)
        {
            if (studentdgv.Rows.Count == 0)
                Payam.SendPayam(Message.EmptyList);
            else
                ReloadDGV();
        }

        private void btnedit_Click(object sender, EventArgs e)
        {
            if (studentdgv.SelectedRows.Count > 0)
            {
                int index = studentdgv.SelectedRows[0].Index;
                var rowedit = studentdgv.SelectedRows[0];
                Student student = rowedit.DataBoundItem as Student;
                if (student != null)
                {
                    frmStudent editSt = new frmStudent(student, index);
                    editSt.btnsave_newsave.Enabled = false;
                    editSt.btnsave_newsave.Text = "ذخیره";
                    editSt.ShowDialog();
                    editSt.btnsave_newsave.Text = "ذخیره و بازگشت";
                    editSt.btnsave_newsave.Enabled = true;
                }
                else
                    Payam.SendPayam(Message.UpDateError);/////////
            }
            else
                Payam.SendPayam(Message.SelectRow);/////////////

        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (String.IsNullOrEmpty(txtsearch.Text))
                Payam.SendPayam(Message.TxtboxIsEmpty);
            else
            {
                var result = studentList.GetByStudentCode(txtsearch.Text);
                if (!result.IsValide)
                {
                    Payam.SendPayam(result.ErrorMessage);
                    return;
                }
                var studentSerach = result.Data;
                MessageBox.Show(studentSerach.FullName);
            }
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
