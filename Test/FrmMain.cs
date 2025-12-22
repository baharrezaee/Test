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
    public partial class FrmMain : Form
    {
        public FrmMain()
        {
            InitializeComponent();
        }

        private void btnteacher_Click(object sender, EventArgs e)
        {
            frmShowTeacher frm = new frmShowTeacher();
            frm.ShowDialog();
        }

        private void btnstudent_Click(object sender, EventArgs e)
        {
            FrmShowStudent frm = new FrmShowStudent();
            frm.ShowDialog();
        }
    }
}
