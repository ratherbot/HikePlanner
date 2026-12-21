using HikePlanner.Mvvm;
using HikePlanner.ViewModels;

namespace HikePlanner.Views;

public partial class TripDetailsPage : ContentPage, IQueryAttributable
{
    private readonly TripDetailsViewModel _viewModel;

    public TripDetailsPage()
    {
        InitializeComponent();
        _viewModel = ServiceHelper.GetService<TripDetailsViewModel>();
        BindingContext = _viewModel;
    }

    public void ApplyQueryAttributes(IDictionary<string, object> query)
        => _viewModel.ApplyQueryAttributes(query);

    protected override void OnAppearing()
    {
        base.OnAppearing();
        _viewModel.OnAppearing();
    }
}
