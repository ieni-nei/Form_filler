using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Form_filler.Models
{
    public class GeneratedDocument
    {
        public int DocumentID { get; set; }
        public int PersonID { get; set; }
        public int TemplateID { get; set; }
        public DateTime CreationDate { get; set; }
        public string GeneratedFilePath { get; set; }
    }
}
