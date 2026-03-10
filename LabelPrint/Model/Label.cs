using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LabelPrint.Model
{
    public class Label
    {
        public string MatCode { get; set; }
        public string SerialNo { get; set; }
        public string FullCode { get; set; }
        public DateTime PrintedOn { get; set; }
    }

}
