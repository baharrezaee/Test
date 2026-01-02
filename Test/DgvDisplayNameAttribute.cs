using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Test
{
    public class DgvDisplayNameAttribute:Attribute
    {
        public string DisplayName { get; set; }
        public DgvDisplayNameAttribute(string displayName)
        {
            DisplayName = displayName;
        }
    }
}
