using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Input;
using Odev3_EzgiAtar.Models;
using Odev3_EzgiAtar.Services;

namespace Odev3_EzgiAtar.ViewModels
{
    public class CurrencyViewModel : INotifyPropertyChanged
    {
        private readonly CurrencyService _service;
        private bool _isBusy;

        // Ekranda listelenecek veriler ObservableCollection içinde tutulur
        public ObservableCollection<Currency> Currencies { get; set; }
        public ICommand RefreshCommand { get; }

        public CurrencyViewModel()
        {
            _service = new CurrencyService();
            Currencies = new ObservableCollection<Currency>();
            RefreshCommand = new Command(async () => await LoadData());

            // Sayfa açılınca verileri yükle
            Task.Run(LoadData);
        }

        public bool IsBusy
        {
            get => _isBusy;
            set { _isBusy = value; OnPropertyChanged(); }
        }

        private async Task LoadData()
        {
            if (IsBusy) return;

            IsBusy = true;
            var data = await _service.GetCurrenciesAsync();

            if (Application.Current != null)
            {
                // UI işlemleri Ana Thread'de yapılmalı
                Application.Current.Dispatcher.Dispatch(() =>
                {
                    Currencies.Clear();
                    foreach (var item in data)
                    {
                        Currencies.Add(item);
                    }
                });
            }

            IsBusy = false;
        }

        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string name = null) =>
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }
}