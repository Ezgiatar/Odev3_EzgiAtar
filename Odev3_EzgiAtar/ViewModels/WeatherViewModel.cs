using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Input;
using Newtonsoft.Json;
using Odev3_EzgiAtar.Models;
using Odev3_EzgiAtar.Services;

namespace Odev3_EzgiAtar.ViewModels
{
    public class WeatherViewModel : INotifyPropertyChanged
    {
        private string _filePath = Path.Combine(FileSystem.AppDataDirectory, "cities.json");

        public ObservableCollection<CityWeather> Cities { get; set; }

        // Düzeltme: Başlangıçta boş string atadık
        private string _cityNameInput = string.Empty;
        public string CityNameInput
        {
            get => _cityNameInput;
            set { _cityNameInput = value; OnPropertyChanged(); }
        }

        public ICommand AddCityCommand { get; }
        public ICommand DeleteCityCommand { get; }

        public WeatherViewModel()
        {
            Cities = new ObservableCollection<CityWeather>();
            AddCityCommand = new Command(AddCity);
            DeleteCityCommand = new Command<CityWeather>(DeleteCity);
            LoadCities();
        }

        private void AddCity()
        {
            if (string.IsNullOrWhiteSpace(CityNameInput)) return;

            string cleanName = StringHelper.ConvertToEnglish(CityNameInput);

            var newCity = new CityWeather
            {
                DisplayName = CityNameInput.ToUpper(),
                NormalizedName = cleanName
            };

            Cities.Add(newCity);
            CityNameInput = string.Empty;
            SaveCities();
        }

        private void DeleteCity(CityWeather city)
        {
            if (Cities.Contains(city))
            {
                Cities.Remove(city);
                SaveCities();
            }
        }

        private void SaveCities()
        {
            var json = JsonConvert.SerializeObject(Cities);
            File.WriteAllText(_filePath, json);
        }

        private void LoadCities()
        {
            if (File.Exists(_filePath))
            {
                var json = File.ReadAllText(_filePath);
                var savedCities = JsonConvert.DeserializeObject<List<CityWeather>>(json);

                if (savedCities != null)
                {
                    Cities.Clear();
                    foreach (var city in savedCities)
                    {
                        Cities.Add(city);
                    }
                }
            }
        }

        // Düzeltme: Nullable (?) yaptık
        public event PropertyChangedEventHandler? PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string? name = null) =>
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }
}