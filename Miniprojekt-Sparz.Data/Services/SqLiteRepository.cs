using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Miniprojekt_Sparz.Data.Services
{
    public class SqLiteRepository : IRepository
    {
        private string _path = String.Empty;

        public SqLiteRepository(string path)
        {
            _path = path;
        }

        public bool Add(Entry entry)
        {
            try
            {
                using (var context = new EntriesContext(_path))
                {
                    context.Add(entry);

                    context.SaveChanges();
                    return true;
                }

            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine(ex.Message);
                return false;
            }
        }

        public bool Delete(Entry entry)
        {
            try
            {
                using (var context = new EntriesContext(_path))
                {
                    context.Database.ExecuteSqlRaw("DELETE FROM Entries WHERE Id={0}", entry.ID);


                }
                return true;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine(ex.Message);
                return false;
            }
        }

        public Entry? Find(string id)
        {
            try
            {
                using (var context = new EntriesContext(_path))
                {
                    var find = (from entry in context.Entries
                                where entry.ID == id
                                select entry).FirstOrDefault();


                    return find;
                }

            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine(ex.Message);
                return null;
            }
        }

        public List<Entry> GetAll()
        {
            try
            {
                using (var context = new EntriesContext(_path))
                {

                    var entries = context.Entries.FromSql($"SELECT * FROM Entries").ToList();

                    return entries;
                }

            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine(ex.Message);
                return new List<Entry>();
            }
        }

        public List<Entry> GetAllWithEinzahlungen()
        {
            try
            {
                using var context = new EntriesContext(_path);

                return context.Entries
                              .Include(e => e.Einzahlungen)
                              .ToList();
            }
            catch (Exception ex)
            {
                Debug.WriteLine(ex.Message);
                return new List<Entry>();
            }
        }

        public bool Save()
        {
            return true;
        }

        public bool Update(Entry entry)
        {
            try
            {
                using (var context = new EntriesContext(_path))
                {
                    context.Entry(entry).State = EntityState.Modified;

                    context.SaveChanges();

                    return true;
                }

            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine(ex.Message);
                return false;
            }
        }

        
        // EINZAHLUNGS-Methoden
        

        /// <summary>
        /// Fügt eine neue Einzahlung für ein Sparziel hinzu.
        /// </summary>
        public bool AddEinzahlung(Einzahlung einzahlen)
        {
            try
            {
                using var context = new EntriesContext(_path);
                context.Einzahlungen.Add(einzahlen);
                context.SaveChanges();
                return true;
            }
            catch (Exception ex)
            {
                Debug.WriteLine(ex.Message);
                return false;
            }
        }

        /// <summary>
        /// Liefert alle Einzahlungen für das gegebene Sparziel, sortiert nach Datum absteigend.
        /// </summary>
        public List<Einzahlung> GetEinzahlungen(string entryId)
        {
            try
            {
                using var context = new EntriesContext(_path);
                return context.Einzahlungen
                              .Where(d => d.EntryId == entryId)
                              .OrderByDescending(d => d.Datum)
                              .ToList();
            }
            catch (Exception ex)
            {
                Debug.WriteLine(ex.Message);
                return new List<Einzahlung>();
            }
        }

        /// <summary>
        /// Berechnet die Summe aller Einzahlungen für das gegebene Sparziel.
        /// </summary>
        public decimal GetSumme(string entryId)
        {
            try
            {
                using var context = new EntriesContext(_path);
                return context.Einzahlungen
                              .Where(d => d.EntryId == entryId)
                              .Sum(d => (decimal?)d.Betrag) ?? 0m;
            }
            catch (Exception ex)
            {
                Debug.WriteLine(ex.Message);
                return 0m;
            }
        }

        
    }
}
