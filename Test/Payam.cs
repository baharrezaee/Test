using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Test
{
    public static class Payam
    {
        public static DialogResult SendPayam(string message)
        {
            return MessageBox.Show(message, "Warning", MessageBoxButtons.OK,MessageBoxIcon.Warning);
        }

    }
}
