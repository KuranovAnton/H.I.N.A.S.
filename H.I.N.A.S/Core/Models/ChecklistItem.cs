using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace H.I.N.A.S_.Core.Models
{
    public class ChecklistItem
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
        public bool IsCompleted { get; set; }
        public Guid ChecklistId { get; set; }
        public Checklist Checklist { get; set; }
    }
}
