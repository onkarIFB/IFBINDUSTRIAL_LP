using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LabelPrint.Model
{
    public class Material
    {
        public string MatCode { get; set; }   // Example: 123456

        public string? Description { get; set; }

        public bool IsActive { get; set; } = true;

        public DateTime CreatedOn { get; set; } = DateTime.Now;


        public string DisplayText => $"{Description} ({MatCode})";
    }

}
