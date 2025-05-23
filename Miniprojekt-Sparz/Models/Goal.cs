using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Miniprojekt_Sparz.Models
{
    public class Goal
    {
        public string Name { get; set; }
        public decimal TargetAmount { get; set; }
        public decimal CurrentAmount { get; private set; }
        public DateTime? Deadline { get; set; }
        public List<Transaction> Transactions { get; private set; } = new();
    }
}
