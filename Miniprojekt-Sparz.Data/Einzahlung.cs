using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Miniprojekt_Sparz.Data
{
    public class Einzahlung
    {
        public int Id { get; set; }

        public string EntryId { get; set; }
        [ForeignKey(nameof(EntryId))]
        public Entry Ziel { get; set; }

        public decimal Betrag { get; set; }
        public DateTime Datum { get; set; } = DateTime.Now;
    }

}
