using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Miniprojekt_Sparz.Data.Services
{
    public interface IRepository
    {
        bool Add(Entry entry);
        bool Delete(Entry entry);

        bool Update(Entry entry);

        bool Save();

        Entry? Find(string id);

        List<Entry> GetAll();

        bool AddEinzahlung(Einzahlung d);
        List<Einzahlung> GetEinzahlungen(string entryId);
        decimal GetSumme(string entryId);

        List<Entry> GetAllWithEinzahlungen();

    }
}
