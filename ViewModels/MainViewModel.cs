using kayipbulma.Models;
using System.Collections.ObjectModel;
using System.Linq;

namespace kayipbulma.ViewModels
{
    public class MainViewModel
    {
        public ObservableCollection<Item> AllItems { get; set; }
        public ObservableCollection<Item> FilteredItems { get; set; }

        public FilterModel Filter { get; set; } = new FilterModel();

        public double SelectedLat { get; set; }
        public double SelectedLng { get; set; }
        public bool UseMapFilter { get; set; }

        public MainViewModel()
        {
            AllItems = new ObservableCollection<Item>
            {
                new Item { Name="iPhone 14", LocationText="Kadıköy", Status="Bulundu", Latitude=41.0, Longitude=29.0 },
                new Item { Name="Sarı Kedi", LocationText="Moda", Status="Kayıp", Latitude=41.01, Longitude=29.02 },
                new Item { Name="Cüzdan", LocationText="Beşiktaş", Status="Kayıp", Latitude=41.04, Longitude=29.0 },
            };

            FilteredItems = new ObservableCollection<Item>(AllItems);
        }

        public void ApplyFilter()
        {
            var result = AllItems.AsEnumerable();

            // 🔍 isim arama
            if (!string.IsNullOrEmpty(Filter.SearchText))
                result = result.Where(x =>
                    x.Name.ToLower().Contains(Filter.SearchText.ToLower()));

            // 📍 harita filtre
            if (UseMapFilter)
                result = result.Where(x =>
                    DistanceKm(SelectedLat, SelectedLng, x.Latitude, x.Longitude) <= 5);

            FilteredItems = new ObservableCollection<Item>(result);
        }

        private double DistanceKm(double lat1, double lon1, double lat2, double lon2)
        {
            double R = 6371;
            double dLat = (lat2 - lat1) * System.Math.PI / 180;
            double dLon = (lon2 - lon1) * System.Math.PI / 180;

            double a =
                System.Math.Sin(dLat / 2) * System.Math.Sin(dLat / 2) +
                System.Math.Cos(lat1 * System.Math.PI / 180) *
                System.Math.Cos(lat2 * System.Math.PI / 180) *
                System.Math.Sin(dLon / 2) * System.Math.Sin(dLon / 2);

            double c = 2 * System.Math.Atan2(System.Math.Sqrt(a), System.Math.Sqrt(1 - a));
            return R * c;
        }
    }
}