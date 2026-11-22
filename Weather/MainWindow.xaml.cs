using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using Weather.Classes;
using Weather.Models;

namespace Weather
{
    public partial class MainWindow : Window
    {
        public GeoLocation CurrentLocation;

        public MainWindow()
        {
            InitializeComponent();
        }

        private async void WindowLoaded(object sender, RoutedEventArgs e)
        {
            await SearchCity(city.Text);
        }

        private async void FindCity(object sender, RoutedEventArgs e)
        {
            await SearchCity(city.Text);
        }

        private async void CityKeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Enter)
                await SearchCity(city.Text);
        }

        private async void RefreshWeather(object sender, RoutedEventArgs e)
        {
            if (CurrentLocation == null)
                await SearchCity(city.Text);
            else
                await LoadWeather();
        }

        public async Task SearchCity(string name)
        {
            if (string.IsNullOrWhiteSpace(name))
            {
                MessageBox.Show("Введите название города.");
                return;
            }
            try
            {
                status.Text = "Поиск города...";
                GeoLocation location = await WeatherApi.GetCoordinates(name.Trim());
                if (location == null)
                {
                    status.Text = $"Город «{name}» не найден.";
                    return;
                }
                CurrentLocation = location;
                await LoadWeather();
            }
            catch (Exception ex)
            {
                status.Text = "Ошибка: " + ex.Message;
            }
        }

        public async Task LoadWeather()
        {
            try
            {
                refresh.IsEnabled = false;
                status.Text = "Загрузка погоды...";
                List<WeatherRow> rows = await WeatherApi.GetForecast(CurrentLocation.Latitude, CurrentLocation.Longitude);
                weatherGrid.ItemsSource = rows;
                status.Text = $"{CurrentLocation.FullName} ({CurrentLocation.Latitude:0.00}; {CurrentLocation.Longitude:0.00}). Обновлено: {DateTime.Now:HH:mm:ss}";
            }
            catch (Exception ex)
            {
                status.Text = "Ошибка: " + ex.Message;
            }
            finally
            {
                refresh.IsEnabled = true;
            }
        }
    }
}
