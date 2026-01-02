using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Test
{
    public class OperationResult
    {
        public bool IsValide { get; set; }
        public string ErrorMessage { get; set; }
        public object data { get; set; }
        public OperationResult()
        {   
        }
        protected OperationResult(bool isValide, string errorMessage)
        {
            IsValide = isValide;
            ErrorMessage = errorMessage;
        }
        public static OperationResult Success(string msg, object data,bool isvalid=true)
        {
            return new OperationResult()
            {
                ErrorMessage = msg,
                IsValide = isvalid,
                data = data
            };
        }

        public static OperationResult failed(string msg)
        {
            return new OperationResult() { ErrorMessage = msg, IsValide = false };
        }
    }
    public class OperationResult<T> : OperationResult
    { 
        public T Data { get; set; }
         private OperationResult(bool isvalid, string errormessage, T data) : base(isvalid, errormessage) 
        {
            Data = data;
        }
        public static OperationResult<T> fail(string errormessage, T data=default)
        {
            return new OperationResult<T>(false, errormessage, data);
        }
       
        public static OperationResult<T> Success(string errormessage, T data)
        {
            return new OperationResult<T>(true, errormessage, data);
        }
    }
}