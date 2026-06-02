using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Form_filler.Models
{
    public class HistoryRecord
    {
        public int DocumentID { get; set; }
        public string PersonName { get; set; }
        public string TemplateName { get; set; }
        public string CreationDate { get; set; }
        public string FilePath { get; set; }
    }
}
