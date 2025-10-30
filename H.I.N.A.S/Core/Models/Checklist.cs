using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace H.I.N.A.S_.Core.Models
{
    public class Checklist
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
        public Guid TripId { get; set; }
        public Trip Trip { get; set; }
        public List<ChecklistItem> Items { get; set; } = new List<ChecklistItem>();
    }
}
