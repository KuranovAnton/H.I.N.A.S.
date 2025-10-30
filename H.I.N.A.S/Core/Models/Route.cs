using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace H.I.N.A.S_.Core.Models
{
    public class Route
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public List<RouteWaypoint> Waypoints { get; set; } = new List<RouteWaypoint>();
    }
}
