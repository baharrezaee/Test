using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Test
{
    public class Person
    {
        static public int Id { get; set; }
        public string Name { get; set; }
        public string LastName { get; set; }
        public string CodeNationality { get; set; }
        public Gendar Gender { get; set; }
        public virtual string FullName { get; set; }

        public virtual OperationResult Validation()
        {
            OperationResult Validate = new OperationResult();
            if (string.IsNullOrEmpty(Name))
            {
                Validate.IsValide = false;
                Validate.ErrorMessage = "نام خالی ست.";
            }
            else if (string.IsNullOrEmpty(LastName))
            {
                Validate.IsValide = false;
                Validate.ErrorMessage = "نام خانوادگی خالی ست.";
            }
            else if (!CodeNationality.IsValidCode())
            {
                Validate.IsValide = false;
                Validate.ErrorMessage = "کد ملی نامعتبر است.";
            }
            else Validate.IsValide = true;
            return Validate;
        }
    }
}
