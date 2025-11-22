using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Formats.Tar;
using System.Runtime.CompilerServices;

namespace MauiApp1
{
    public partial class MainPage : ContentPage, INotifyPropertyChanged
    {
        public MainPage()
        {
            InitializeComponent();


            BindingContext = new ToDoListViewModel();

        }

    }
}
