using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Miniprojekt_Sparz.Data;
using Miniprojekt_Sparz.Data.Services;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace Miniprojekt_Sparz.ViewModels
{
    public partial class MainViewModel : ObservableObject 
    {
        IRepository _repository;
        private bool _isLoaded = false;

        public MainViewModel(IRepository repository)
        {
            _repository = repository;  
        }


        [ObservableProperty]
        private ObservableCollection<Miniprojekt_Sparz.Data.Entry> _entries = 
                                                                   new ObservableCollection<Miniprojekt_Sparz.Data.Entry>();
        

        [ObservableProperty]
        private Miniprojekt_Sparz.Data.Entry selectedEntry;

        // properties definieren
        [ObservableProperty]
        private string name = string.Empty;

        [ObservableProperty]
        private decimal zielbetrag;

        [ObservableProperty]
        private DateTime? deadline;

        [ObservableProperty]
        [NotifyCanExecuteChangedFor(nameof(AddCommand))]
        private string beschreibung = string.Empty;


  


        [RelayCommand]
        void LoadData()
        {

            if (!_isLoaded)
            {
                var entries = _repository.GetAll();

                foreach (var entry in entries)
                {
                    Entries.Add(entry); 
                }

                _isLoaded = true;
            }
        }

        [RelayCommand]
        void Delete(Miniprojekt_Sparz.Data.Entry entry)
        {
            Miniprojekt_Sparz.Data.Entry entryToDelete = _repository.Find(entry.ID);
            if (entryToDelete != null)
            {
                var deleteResult = _repository.Delete(entryToDelete);
                if (deleteResult)
                {
                    this.SelectedEntry = null;
                    this.Entries.Remove(entry);

                }
                else
                {
                    // fehlermeldung -> später mit alertservice
                    Debug.WriteLine($"Löschen von ID={entry.ID} fehlgeschlagen.");
                }

            }
            else
            {
                // wenn objekt nicht gefunden wurde
                Debug.WriteLine($"Eintrag mit ID={entry.ID} existiert nicht mehr.");
            }
        }

        private bool CanAdd => this.Beschreibung.Length > 0;

        
        [RelayCommand(CanExecute =nameof(CanAdd))]
        void Add()
        {


            Miniprojekt_Sparz.Data.Entry entry = new(this.Name, this.Zielbetrag, this.Deadline ?? DateTime.Now);

            if (this.Beschreibung.Length > 0)
            {
                entry.Beschreibung = this.Beschreibung; 
            }

            var result = _repository.Add(entry);
            if (result)
            {
                this.Entries.Add(entry);
                this.Name = string.Empty;
                this.Zielbetrag = 0m;
                this.Deadline = null;
                this.Beschreibung = string.Empty;
            }

            
        }

        // Einzahlungen 

        
        [ObservableProperty]
        private ObservableCollection<Einzahlung> _einzahlungen
            = new ObservableCollection<Einzahlung>();

        
        [ObservableProperty]
        private decimal _restBetrag;

        
        [ObservableProperty]
        private double _fortschritt;

        
        [ObservableProperty]
        [NotifyCanExecuteChangedFor(nameof(DepositCommand))]
        private decimal _neuerBetrag;




        partial void OnSelectedEntryChanged(Data.Entry? oldValue, Data.Entry newValue)
        {
            LoadDetailData();
        }

        [RelayCommand]
        public void LoadDetailData() 
        {
            if (SelectedEntry == null) return;

            Einzahlungen.Clear();
            var list = _repository.GetEinzahlungen(SelectedEntry.ID);
            foreach (var d in list)
            Einzahlungen.Add(d);

            var summe = _repository.GetSumme(SelectedEntry.ID);
            RestBetrag = SelectedEntry.Zielbetrag - summe;
            Fortschritt = (double)summe / (double)SelectedEntry.Zielbetrag; 
        }

        private bool CanDeposit()
        {
            if (SelectedEntry == null)
                return false;

            if (NeuerBetrag <= 0m)
                return false;

            if (NeuerBetrag > RestBetrag)
                return false;

            return true;
        }

        [RelayCommand(CanExecute = nameof(CanDeposit))]
        public void Deposit()
        {
            var d = new Einzahlung
            {
                EntryId = SelectedEntry.ID,
                Betrag = NeuerBetrag,
                Datum = DateTime.Now
            };

            if (_repository.AddEinzahlung(d))
            {
                Einzahlungen.Insert(0, d);
                NeuerBetrag = 0m;
                LoadDetailData();
            }
            else
            {                 
                Debug.WriteLine("Einzahlung konnte nicht hinzugefügt werden.");
            }
        }












    }
}
