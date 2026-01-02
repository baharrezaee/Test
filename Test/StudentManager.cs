using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace Test
{
    public class StudentManager
    {
        private static List<Student> Students;
        public static event Action Reload_DataGridView;
        public StudentManager()
        {
            if (Students == null)
                Students = new List<Student>();
        }
        public List<Student> GetStudent()
        {
            return Students;
        }
        public void Add(Student student)
        {
            Students.Add(student);
            Payam.SendPayam(Message.SucssusfullySaved);
            MyEvent();
        }
        public void Remove(int index)
        {
            Students.RemoveAt(index);
            Payam.SendPayam(Message.UnSuccusfullySaved);
            MyEvent();
        }
        public void Edit(int index)
        {
            Students.RemoveAt(index);
            MyEvent();
        }
        public void GetAll(Student student)
        {
            MyEvent();
        }
        public OperationResult<Student> GetByStudentCode(string studentCode)
        {
            try
            {
                var st = Students.FirstOrDefault(t => t.StudentCode == studentCode);
                if (st == null)
                {

                    return OperationResult<Student>.fail(Message.UnSucssusfullySearch);
                }
                return OperationResult<Student>.Success(Message.SucssusfullySearch, st);
            }
            catch { return OperationResult<Student>.fail(Message.UnSucssusfullySearch); }
        }
        private void MyEvent()
        {
            if (Reload_DataGridView != null)
                Reload_DataGridView();
        }

        public OperationResult IsDuplicate(string nationalcode, string studentCode)
        {
            OperationResult Validate = new OperationResult();
            if (Students.Count != 0)
                foreach (var OneStudent in Students)
                {
                    if (OneStudent.CodeNationality == nationalcode)
                    {
                        Validate.IsValide = false;
                        Validate.ErrorMessage = Message.DuplicateNationalCode;
                    }
                    else if (OneStudent.StudentCode == studentCode)
                    {
                        Validate.IsValide = false;
                        Validate.ErrorMessage = Message.DuplicateStudentCode;
                    }
                    else
                        Validate.IsValide = true;
                }
            else
                Validate.IsValide = true;
            return Validate;
        }
    }
}
