using H.I.N.A.S_.Core.Models;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;

namespace H.I.N.A.S_.ViewModels
{
    public class MainViewModel : BaseViewModel
    {
        private ObservableCollection<Trip> _trips;
        private ObservableCollection<Route> _routes;
        private ObservableCollection<Reminder> _reminders;
        private object _selectedItem;

        public MainViewModel()
        {
            Trips = new ObservableCollection<Trip>();
            Routes = new ObservableCollection<Route>();
            Reminders = new ObservableCollection<Reminder>();

            // Команды
            AddTripCommand = new RelayCommand(AddTrip);
            AddRouteCommand = new RelayCommand(AddRoute);
            AddReminderCommand = new RelayCommand(AddReminder);
        }

        public ObservableCollection<Trip> Trips
        {
            get => _trips;
            set => SetProperty(ref _trips, value);
        }

        public ObservableCollection<Route> Routes
        {
            get => _routes;
            set => SetProperty(ref _routes, value);
        }

        public ObservableCollection<Reminder> Reminders
        {
            get => _reminders;
            set => SetProperty(ref _reminders, value);
        }

        public object SelectedItem
        {
            get => _selectedItem;
            set => SetProperty(ref _selectedItem, value);
        }

        public ICommand AddTripCommand { get; }
        public ICommand AddRouteCommand { get; }
        public ICommand AddReminderCommand { get; }

        private void AddTrip(object parameter)
        {
            var newTrip = new Trip
            {
                Id = System.Guid.NewGuid(),
                Name = "New Trip",
                StartDate = System.DateTime.Now,
                EndDate = System.DateTime.Now.AddDays(1)
            };
            Trips.Add(newTrip);
        }

        private void AddRoute(object parameter)
        {
            var newRoute = new Route
            {
                Id = System.Guid.NewGuid(),
                Name = "New Route"
            };
            Routes.Add(newRoute);
        }

        private void AddReminder(object parameter)
        {
            var newReminder = new Reminder
            {
                Id = System.Guid.NewGuid(),
                Title = "New Reminder",
                ReminderTime = System.DateTime.Now.AddHours(1)
            };
            Reminders.Add(newReminder);
        }
    }
}
