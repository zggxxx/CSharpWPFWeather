using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Step3_Weather.Models.Web
{
    class Result<T>
    {
        public int code {  get; set; }
        public string msg { get; set; }
        public T data {  get; set; }
    }
}
