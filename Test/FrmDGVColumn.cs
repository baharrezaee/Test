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
    public partial class FrmDGVColumn : Form
    {
        TeacherManager teachermanager;
        public FrmDGVColumn()
        {
            InitializeComponent();
            if(teachermanager==null)
                teachermanager=new TeacherManager();
        }

        private void FrmDGVColumn_Load(object sender, EventArgs e)
        {
            dataGridView1.DataSource = teachermanager.GetTeacher().ToList();
            dataGridView1.BuildDgvColumn<Teacher>();
        }
         
    }
}
