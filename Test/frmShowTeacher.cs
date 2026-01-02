using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Test;

namespace Test
{
    public partial class frmShowTeacher : Form
    {

        TeacherManager TeacherList;
        public frmShowTeacher()
        {
            InitializeComponent();
            if (TeacherList == null)
                TeacherList = new TeacherManager();
            TeacherManager.Reload_DGVTeacher += ReloadDGV;
        }
        private void ReloadDGV()
        {
            Teacherdgv.DataSource = TeacherList.GetTeacher().ToList();
        }

        private void btnadd_Click(object sender, EventArgs e)
        {
            var frmteacher = new FrmTeacher();
            frmteacher.ShowDialog();
        }
        private void btnremove_Click(object sender, EventArgs e)
        {
            if (Teacherdgv.SelectedRows.Count > 0)
            {
                int index = Teacherdgv.SelectedRows[0].Index;
                TeacherManager techmanager = new TeacherManager();
                techmanager.Remove(index);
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
            if (Teacherdgv.Rows.Count == 0)
                Payam.SendPayam(Message.EmptyList);
            else
                ReloadDGV();// not sure
        }
        private void btnedit_Click(object sender, EventArgs e)
        {
            if (Teacherdgv.SelectedRows.Count > 0)
            {
                int index = Teacherdgv.SelectedRows[0].Index;
                var rowedit = Teacherdgv.SelectedRows[0];
                Teacher teacher = rowedit.DataBoundItem as Teacher;
                if (teacher != null)
                {
                    FrmTeacher edit_tch = new FrmTeacher(teacher, index);
                    edit_tch.btnsave_newsave.Enabled = false;
                    edit_tch.btnsave_newsave.Text = "ذخیره";
                    edit_tch.ShowDialog();
                    edit_tch.btnsave_newsave.Text = "ذخیره و بازگشت";
                    edit_tch.btnsave_newsave.Enabled = true;
                }
                else
                    Payam.SendPayam(Message.UpDateError);
            }
            else
                Payam.SendPayam(Message.SelectRow);
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (String.IsNullOrEmpty(txtsearch.Text))
                Payam.SendPayam(Message.TxtboxIsEmpty);
            else
            {
                var result = TeacherList.GetByMobile(txtsearch.Text);
                if (!result.IsValide)
                {
                    Payam.SendPayam(result.ErrorMessage);
                    return;
                }
                var studentSerach = result.Data;
                MessageBox.Show(studentSerach.FullName);
            }
        }
    }
}
