using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Linq;
using Test;
using static System.Net.Mime.MediaTypeNames;

namespace Test
{
    public partial class frmStudent : Form
    {
        Student student;
        int index = -1;
        StudentManager studentManager = new StudentManager();
        public frmStudent(Student student1, int index)
        {
            this.student = student1;
            this.index = index;
            InitializeComponent();
        }
        public frmStudent()
        {
            InitializeComponent();
        }
        private void btnsave_newsave_Click(object sender, EventArgs e)
        {
            if (index != -1)
            {
                StudentManager st = new StudentManager();
                st.Edit(index);
            }
            Button btn = sender as Button;
            Student student = StudentData();
            Isvalid(student, btn);
        }
        private Student StudentData()
        {
            Student studentData = new Student();
            studentData.Name = txtname.Text;
            studentData.LastName = txtlastname.Text;
            studentData.CodeNationality = txtnationcode.Text;
            studentData.StudentCode = txtstucode.Text;

            if (rdbman.Checked)
                studentData.Gender = Gendar.man;
            else if (rdbwoman.Checked)
                studentData.Gender = Gendar.woman;
            else
                studentData.Gender = Gendar.perferNotToSay;

            if (rdbelemntary.Checked)
                studentData.Grade = "ابندایی";
            else if (rdnhigh.Checked)
                studentData.Grade = "راهنمایی";
            else if (rdbdiploma.Checked)
                studentData.Grade = "دیپلم";
            else if (rdbdiploma2.Checked)
                studentData.Grade = "فوق دیپلم";
            else if (rdblicence.Checked)
                studentData.Grade = "لیسانس";
            else if (rdblicence2.Checked)
                studentData.Grade = "فوق لیسانس";
            else if (rdbdoctor.Checked)
                studentData.Grade = "ذکترا";
            else
                studentData.Grade = "نامشخص";

            return studentData;
        }
        private void Isvalid(Student student, Button btn) // data vlidation
        {
            var validate = student.Validation();
            StudentManager st = new StudentManager();
            var OpDuplicate = st.IsDuplicate(txtnationcode.Text, txtstucode.Text);
            if (OpDuplicate.IsValide)
                if (validate.IsValide)
                {
                    st.Add(student);
                    if (btn.Text == "ذخیره و ثبت جدید")
                    {
                        txtstucode.Text = "";
                        txtnationcode.Text = "";
                        txtname.Text = "";
                        txtlastname.Text = "";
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
               if (char.IsDigit(e.KeyChar))
                   e.Handled = true;
        }

        private void txtnationcode_KeyPress(object sender, KeyPressEventArgs e)
        {
              if (!(char.IsDigit(e.KeyChar)))
                  e.Handled = true;
        }

        private void frmStudent_Load(object sender, EventArgs e)
        {
            if (student != null)
            {
                txtlastname.Text = student.LastName;
                txtname.Text = student.Name;
                txtnationcode.Text = student.CodeNationality;
                txtstucode.Text = student.StudentCode;
                switch (student.Grade)
                {
                    case "ابندایی":
                        rdbelemntary.Checked = true;
                        break;
                    case "راهنمایی":
                        rdnhigh.Checked = true;
                        break;
                    case "دیپلم":
                        rdbdiploma.Checked = true;
                        break;
                    case "فوق دیپلم":
                        rdbdiploma2.Checked = true;
                        break;
                    case "لیسانس":
                        rdblicence.Checked = true;
                        break;
                    case "فوق لیسانس":
                        rdblicence2.Checked = true;
                        break;
                    case "ذکترا":
                        rdbdoctor.Checked = true;
                        break;
                    case "نامشخص":
                        rdbunkown.Checked = true;
                        break;
                }
                switch (student.Gender)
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