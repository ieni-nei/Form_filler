using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Form_filler.Models
{
    public class Template
    {
        public int TemplateID { get; set; }
        public string TemplateName { get; set; }
        public string Category { get; set; }
        public string TemplateFileName { get; set; }
    }
}
