using HikePlanner.Models;
using HikePlanner.Mvvm;
using HikePlanner.ViewModels;

namespace HikePlanner.Views;

public partial class TripsPage : ContentPage
{
    private readonly TripsViewModel _viewModel;

    public TripsPage()
    {
        InitializeComponent();
        _viewModel = ServiceHelper.GetService<TripsViewModel>();
        BindingContext = _viewModel;
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        _viewModel.OnAppearing();
    }

    private void OnTripTapped(object? sender, TappedEventArgs e)
    {
        if (sender is BindableObject element && element.BindingContext is Trip trip)
        {
            _viewModel.OpenTripCommand.Execute(trip);
        }
    }
}
