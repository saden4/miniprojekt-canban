using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Miniprojekt_Sparz.Models
{
    public class Goal
    {
        public string Title { get; set; }
        public decimal TargetAmount { get; set; }
        public decimal CurrentAmount { get; set; }
        public DateTime Deadline { get; set; }

        public decimal RemainingAmount => TargetAmount - CurrentAmount;
        public double Progress => (double)(CurrentAmount / TargetAmount) * 100;

        public void AddSavings(decimal amount)
        {
            CurrentAmount += amount;
        }
    }
}
