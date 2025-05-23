using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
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
    }
}
