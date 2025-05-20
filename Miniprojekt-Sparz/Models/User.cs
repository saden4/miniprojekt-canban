using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Miniprojekt_Sparz.Models
{
    public class User
    {
        public string Username { get; set; }
        public List<Goal> Goals { get; set; } = new List<Goal>();
    }
}
