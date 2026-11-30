
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System.Collections.ObjectModel;

namespace HybridDiagnostics.Sample
{
    public partial class MainPage : ContentPage
    {
        //[ObservableProperty]
        public string SurveyName { get; set; } = "";
        public MainPage()
        {
            InitializeComponent();
            BindingContext = this;
        }

        [RelayCommand]
        private void PerformAction()
        {
            return;
           
        }

    }
}
