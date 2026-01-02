using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Test
{
    public static class Message
    {
        public static string NameIsEmpty{ get{/*if(eng) */ return "نام خالی است!";}}
        public static string SucssusfullySaved{ get{/*if(eng) */ return "با موفقیت ثبت شد"; }}
        public static string SucssusfullySearch{ get{/*if(eng) */ return "با موفقیت بافت شد"; }}
        public static string UnSucssusfullySearch{ get{/*if(eng) */ return "  بافت نشد"; }}
        public static string UnSuccusfullySaved{ get{/*if(eng) */ return "با موفقیت حذف شد"; }}
        public static string DuplicateTelAndNaionalCode{ get{/*if(eng) */ return " کد ملی و شماره موبایل تکراری است.    !"; }}
        public static string DuplicateStudentCode{ get{/*if(eng) */ return "کد دانش آموزی تکراری است."; }}
        public static string DuplicateNationalCode{ get{/*if(eng) */ return "کد ملی تکراری است."; }}
        public static string UnvalidStudentCode{ get{/*if(eng) */ return "کد دانش آموزی نامعتبر است"; }}
        public static string UnvalidNationalCode{ get{/*if(eng) */ return "کد ملی نامعتبر است."; }}
        public static string SelectRow{ get{/*if(eng) */ return "سطر مورد نظر را النخاب کنید"; }}
        public static string UpDateError{ get{/*if(eng) */ return "مشکلی در به روزرسانی اطلاعات رخ داده است"; }}
        public static string EmptyList{ get{/*if(eng) */ return "لیست خالی است"; }}
        public static string Exception{ get{/*if(eng) */ return "  خطای سیستمی "; }}
        public static string TxtboxIsEmpty{ get{/*if(eng) */ return "کادرمتن خالی است"; }}


    }
}
