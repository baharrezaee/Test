using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Linq;

namespace Test
{
    public class Student : Person
    {
        [Required(ErrorMessage = "کد دانش آموزی خالی است.")]
        public string StudentCode { get; set; }
        public string Grade { get; set; }
        public override string FullName { get => $"{Name} {LastName} :{Grade}"; }

        public override string ToString()
        {
            string text = $"{Name} {LastName} : {CodeNationality} - {Grade} => {StudentCode}";
            return text;
            //todo:show and send to payam class
        }
        public override bool Equals(object st)
        {
            Student student = (Student)st;
            if (this.StudentCode == student.StudentCode)
                return true;
            else
                return false;
        }
        public override OperationResult Validation() //todo codestu
        {
            var validate = base.Validation();
            if (!StudentCode.IsValidCode())
            {
                validate.IsValide = false;
                validate.ErrorMessage = Message.UnvalidStudentCode;
            }

            return validate;
        }
    }
}
