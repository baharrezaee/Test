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
        public string Gender { get; set; }

        public Validate validation()
        {
            Validate validate = new Validate();
            if (Name == "")
            {
                validate.IsValide = false;
                validate.ErrorMessage = "نام خالی ست.";
            }
            if (LastName == "")
            {
                validate.IsValide = false;
                validate.ErrorMessage = "نام خانوادگی خالی ست.";
            }

            if (Gender != "زن" && Gender != "مرد")
            {
                validate.IsValide = false;
                validate.ErrorMessage = "جنسیت نامعتبر است";
            }
            if (!CodeNationality.ToValidateNationalityCode())
            {
                validate.IsValide = false;
                validate.ErrorMessage = "کد ملی نامعتبر است.";
            }
            return validate;
        }
    }
}
