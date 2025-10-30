using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace H.I.N.A.S_.Core.Models
{
    public class RouteWaypoint
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
        public double Latitude { get; set; }
        public double Longitude { get; set; }
        public int Order { get; set; }
        public Guid RouteId { get; set; }
        public Route Route { get; set; }
    }
}
