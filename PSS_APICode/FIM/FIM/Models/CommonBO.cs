using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace FIM.Models
{
    public class CommonBO
    {
        public string Created_Date { get; set; }
        public string Created_By { get; set; }
        public string Modified_Date { get; set; }
        public string Modified_By { get; set; }
        public int ReturnValue { get; set; }
        public string CustomMessage { get; set; }
        public string Error { get; set; }
        public string ExceptionMessage { get; set; }
        public string StackTrace { get; set; }

    }
}