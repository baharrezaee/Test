using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Test
{
    public class Teacher:Person
    {
        [Required(ErrorMessage = " شماره موبایل خالی است.")]
        [DgvDisplayName(" موبایل")]
        public string Mobile { get; set; }
        [Required(ErrorMessage = "ادرس خالی است.")]
        [DgvDisplayName(" آدرس")]
        public string Address { get; set; }
        [DgvDisplayName(" مقطع")]
        public string Course { get; set; }
    }
}
