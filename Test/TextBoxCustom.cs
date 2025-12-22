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
    public partial class TextBoxCustom : TextBox
    {
        public TextBoxCustom()
        {
            InitializeComponent();
        }
        protected override void OnEnter(EventArgs e)
        {
            base.OnEnter(e);
            this.BackColor = Color.LightYellow;
        }
        protected override void OnLeave(EventArgs e)
        {
            base.OnLeave(e);
            this.BackColor = Color.White;
        }
        protected override void OnKeyDown(KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                this.Parent?.SelectNextControl(this, true, true, true, true);//ارسال به کنترل بعدی 
            }
            if (e.KeyCode == Keys.Tab)
            {
                e.SuppressKeyPress = true;
            }

            base.OnKeyDown(e);
        }

      
    }
}