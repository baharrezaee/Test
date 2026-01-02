using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Test;

namespace Test
{
    public class TeacherManager
    {
        private static List<Teacher> Teachers;
        public static event Action Reload_DGVTeacher;
        public TeacherManager()
        {
            if (Teachers == null)
                Teachers = new List<Teacher>();
        }

        public List<Teacher> GetTeacher()
        {
            return Teachers;
        }
        public void Add(Teacher teacher)
        {

            Teachers.Add(teacher);
            Payam.SendPayam(Message.SucssusfullySaved);
            MyEvent();
        }
        public void Remove(int index)
        {
            Teachers.RemoveAt(index);
            Payam.SendPayam(Message.UnSuccusfullySaved);
            MyEvent();
        }
        public void Edit(int index)
        {
            Teachers.RemoveAt(index);
            MyEvent();
        }
        public void GetAll(Teacher teacher)
        {
            MyEvent();
        }
        private void MyEvent()
        {
            if (Reload_DGVTeacher != null)
                Reload_DGVTeacher();
        }
        public OperationResult<Teacher> GetByMobile(string mobile)
        {
            try
            {
                var tech = Teachers.FirstOrDefault(t => t.Mobile == mobile);
                if (tech == null)
                    return OperationResult<Teacher>.fail(Message.UnSucssusfullySearch);
                return OperationResult<Teacher>.Success(Message.SucssusfullySearch, tech);
            }
            catch
            {
                return OperationResult<Teacher>.fail(Message.Exception);
            }
        }
        public OperationResult IsDuplicateTeacher(string nationalcode, string mobile)//not sure {question concept}//////////////////
        {
            OperationResult Validate = new OperationResult();
            if (Teachers.Count != 0)
                foreach (var OneTeacher in Teachers)
                {
                    if (OneTeacher.CodeNationality == nationalcode && OneTeacher.Mobile == mobile)
                    {
                        Validate.IsValide = false;
                        Validate.ErrorMessage = Message.DuplicateTelAndNaionalCode;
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

