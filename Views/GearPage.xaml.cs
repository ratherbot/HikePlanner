using HikePlanner.Models;
using HikePlanner.Mvvm;
using HikePlanner.ViewModels;

namespace HikePlanner.Views;

public partial class GearPage : ContentPage, IQueryAttributable
{
    private readonly GearViewModel _viewModel;

    public GearPage()
    {
        InitializeComponent();
        _viewModel = ServiceHelper.GetService<GearViewModel>();
        BindingContext = _viewModel;
    }

    public void ApplyQueryAttributes(IDictionary<string, object> query)
        => _viewModel.ApplyQueryAttributes(query);

    protected override void OnAppearing()
    {
        base.OnAppearing();
        _viewModel.OnAppearing();
    }

    private void OnGearTapped(object? sender, TappedEventArgs e)
    {
        if (sender is BindableObject element && element.BindingContext is GearItem item)
        {
            _viewModel.ToggleCommand.Execute(item);
        }
    }
}
