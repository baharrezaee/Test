using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Test;

namespace Test
{
    public static class DgvDisplayExtension
    {
        public static void BuildDgvColumn<T>(this DataGridView dgv)
        {
            try
            {
                dgv.AutoGenerateColumns = false;
                dgv.Columns.Clear();
                var properties = typeof(T).GetProperties();
                foreach (var property in properties)
                {
                    var pAttribute = property.GetCustomAttribute<DgvDisplayNameAttribute>(true);
                    if (pAttribute != null)
                        dgv.Columns.Add(new DataGridViewTextBoxColumn
                        {
                            Name = property.Name,
                            HeaderText = pAttribute.DisplayName,
                            Visible = true,
                        });
                }
            }
            catch
            {
                Payam.SendPayam(Message.Exception);
            }
        }
    }
}