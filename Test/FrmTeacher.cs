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
    public partial class FrmTeacher : Form
    {
        Teacher teacher;
        int index = -1;
        TeacherManager teacherManager = new TeacherManager();

        public FrmTeacher()
        {
            InitializeComponent();
        }
        public FrmTeacher(Teacher teacher, int index)
        {
            this.teacher = teacher;
            this.index = index;
            InitializeComponent();
        }

        private Teacher TeacherData()
        {
            Teacher teacherData = new Teacher();
            teacherData.Name = txtname.Text;
            teacherData.LastName = txtlastname.Text;
            teacherData.CodeNationality = txtnationcode.Text;
            teacherData.Course = txtcource.Text;
            teacherData.Address = txtaddress.Text;
            teacherData.Mobile = txtmobile.Text;

            if (rdbman.Checked)
                teacherData.Gender = Gendar.man;
            else if (rdbwoman.Checked)
                teacherData.Gender = Gendar.woman;
            else
                teacherData.Gender = Gendar.perferNotToSay;

            return teacherData;
        }
        private void Isvalid(Teacher teacher, Button btn) // data vlidation
        {
            var validate = teacher.Validation();
            TeacherManager tech = new TeacherManager();
            var OpDuplicate = tech.IsDuplicateTeacher(txtnationcode.Text, txtmobile.Text);
            if (OpDuplicate.IsValide)
                if (validate.IsValide)
                {
                    tech.Add(teacher);
                    if (btn.Text == "ذخیره و ثبت جدید")
                    {
                        txtnationcode.Text = "";
                        txtname.Text = "";
                        txtlastname.Text = "";
                        txtcource.Text = "";
                        txtaddress.Text = "";
                        txtmobile.Text = "";
                    }
                    else
                    {
                        this.Close();
                    }
                }
                else
                    Payam.SendPayam(validate.ErrorMessage);
            else
                Payam.SendPayam(OpDuplicate.ErrorMessage);
        }

        private void txtname_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (char.IsDigit(e.KeyChar) || e.KeyChar != (char)Keys.Back)
                e.Handled = true;
        }

        private void txtnationcode_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!(char.IsDigit(e.KeyChar)) || e.KeyChar != (char)Keys.Back)
                e.Handled = true;
        }

        private void btnave_return_Click(object sender, EventArgs e)
        {
            if (index != -1)
            {
                TeacherManager teachermgr = new TeacherManager();
                teachermgr.Edit(index);
            }
            Button btn = sender as Button;
            Teacher teacher = TeacherData();
            Isvalid(teacher, btn);
        }

        private void FrmTeacher_Load(object sender, EventArgs e)
        {
            if (teacher != null)
            {
                txtlastname.Text = teacher.LastName;
                txtname.Text = teacher.Name;
                txtnationcode.Text = teacher.CodeNationality;
                txtaddress.Text = teacher.Address;
                txtcource.Text = teacher.Course;
                txtmobile.Text = teacher.Mobile;
                switch (teacher.Gender)
                {
                    case Gendar.woman:
                        rdbwoman.Checked = true;
                        break;
                    case Gendar.man:
                        rdbman.Checked = true;
                        break;
                    case Gendar.perferNotToSay:
                        rdbprefer.Checked = true;
                        break;
                }
            }
        }
    }
}