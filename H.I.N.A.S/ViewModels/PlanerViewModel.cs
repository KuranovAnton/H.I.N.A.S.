using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace H.I.N.A.S_.ViewModels
{
    public class PlanerViewModel : INotifyPropertyChanged
    {
        private string _title;
        private DateTime? _tripDate;
        private string _route;
        private string _leftItemsText;
        private string _rightItemsText;
        private string _events;
        private string _reminders;
        private string _supplies;
        private string _maintenance;
        private string _newCheckListItem;

        public event PropertyChangedEventHandler PropertyChanged;

        public PlanerViewModel()
        {
            CheckListItems = new ObservableCollection<CheckListItem>();
            TripDate = DateTime.Now;
        }

        public string Title
        {
            get => _title;
            set { _title = value; OnPropertyChanged(); }
        }

        public DateTime? TripDate
        {
            get => _tripDate;
            set { _tripDate = value; OnPropertyChanged(); }
        }

        public string Route
        {
            get => _route;
            set { _route = value; OnPropertyChanged(); }
        }

        public string LeftItemsText
        {
            get => _leftItemsText;
            set { _leftItemsText = value; OnPropertyChanged(); }
        }

        public string RightItemsText
        {
            get => _rightItemsText;
            set { _rightItemsText = value; OnPropertyChanged(); }
        }

        public string Events
        {
            get => _events;
            set { _events = value; OnPropertyChanged(); }
        }

        public string Reminders
        {
            get => _reminders;
            set { _reminders = value; OnPropertyChanged(); }
        }

        public string Supplies
        {
            get => _supplies;
            set { _supplies = value; OnPropertyChanged(); }
        }

        public string Maintenance
        {
            get => _maintenance;
            set { _maintenance = value; OnPropertyChanged(); }
        }

        public string NewCheckListItem
        {
            get => _newCheckListItem;
            set { _newCheckListItem = value; OnPropertyChanged(); }
        }

        public ObservableCollection<CheckListItem> CheckListItems { get; set; }

        protected virtual void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }

    public class CheckListItem : INotifyPropertyChanged
    {
        private string _task;
        private bool _done;

        public string Task
        {
            get => _task;
            set { _task = value; OnPropertyChanged(); }
        }

        public bool Done
        {
            get => _done;
            set { _done = value; OnPropertyChanged(); }
        }

        public event PropertyChangedEventHandler PropertyChanged;

        protected virtual void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}