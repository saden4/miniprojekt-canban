using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace Miniprojekt_Sparz.Data
{
    public class Entry
    {
        public string ID { get; set; }
        public string Name { get; set; }
        public decimal Zielbetrag { get; set; }
        public DateTime? Deadline { get; set; }
        public string Beschreibung { get; set; } = string.Empty;

        public List<Einzahlung> Einzahlungen { get; set; } = new();




        public Entry(string name, decimal zielbetrag, DateTime deadline, string id)
        {
            Name = name;
            Zielbetrag = zielbetrag;
            Deadline = deadline;
            ID = id;
        }

        public Entry(string name, decimal zielbetrag, DateTime deadline)
        {
            ID = Guid.NewGuid().ToString();
            Name = name;
            Zielbetrag = zielbetrag;
            Deadline = deadline;
        }

        public Entry()
        {

        }
    }
}
