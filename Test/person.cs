using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;
namespace Test
{
    public class Person
    {
        static public int Id { get; set; }
        [Required(ErrorMessage = "نام خالی ست.")]
        [DgvDisplayName(" نام")]
        public string Name { get; set; }
        [Required(ErrorMessage = "نام خانوادگی خالی ست.")]
        [DgvDisplayName(" نام خانوادگی")]
        public string LastName { get; set; }
        [Required(ErrorMessage = "کد ملی خالی است.")]
        [DgvDisplayName(" کدملی")]
        public string CodeNationality { get; set; }
        [DgvDisplayName(" جنسیت")]
        public Gendar Gender { get; set; }

        public virtual string FullName { get; set; }

        public virtual OperationResult Validation()
        {
            OperationResult Validate = new OperationResult();
             if (!CodeNationality.IsValidCode())
            {
                Validate.IsValide = false;
                Validate.ErrorMessage = Message.UnvalidNationalCode;
            }
            else Validate.IsValide = true;
            return Validate;
        }
    }
}
