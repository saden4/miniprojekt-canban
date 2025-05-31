using CommunityToolkit.Mvvm.ComponentModel;
using Miniprojekt_Sparz.Data.Services;
using Miniprojekt_Sparz.Data.Models;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Diagnostics;

namespace Miniprojekt_Sparz.Core.ViewModels
{
    public partial class ReportViewModel : ObservableObject
    {
        IRepository _repository;

        public ReportViewModel(IRepository repository)
        {
            _repository = repository;
            LoadDeadlines();
        }

        [ObservableProperty]
        private ObservableCollection<Miniprojekt_Sparz.Data.Models.ReportModel> deadlines =
                                                          new ObservableCollection<Miniprojekt_Sparz.Data.Models.ReportModel>();

        private void LoadDeadlines()
        {
            var allEntries = _repository.GetAllWithEinzahlungen();
           
            int counter = 1;
            foreach (var entry in allEntries)
            {
                if (entry.Einzahlungen != null)
                {
                    foreach (var einz in entry.Einzahlungen)
                    {
                        deadlines.Add(new Data.Models.ReportModel
                        {
                            Id = counter++,
                            Subject = $"{entry.Name}: {einz.Betrag:C}",
                            StartTime = einz.Datum.Date,
                            EndTime = einz.Datum.Date,
                            IsAllDay = true
                        });
                    }
                }
            }
        }
    }
}
