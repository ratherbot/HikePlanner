using HikePlanner.Models;
using HikePlanner.Mvvm;
using HikePlanner.ViewModels;

namespace HikePlanner.Views;

public partial class CreateTripPage : ContentPage
{
    private readonly CreateTripViewModel _viewModel;

    public CreateTripPage()
    {
        InitializeComponent();
        _viewModel = ServiceHelper.GetService<CreateTripViewModel>();
        BindingContext = _viewModel;
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        _viewModel.ResetIfCompleted();
    }

    private void OnDifficultyTapped(object? sender, TappedEventArgs e)
    {
        if (sender is BindableObject element && element.BindingContext is DifficultyOption option)
        {
            _viewModel.SelectDifficultyCommand.Execute(option);
        }
    }

    private void OnRemoveInviteTapped(object? sender, TappedEventArgs e)
    {
        if (sender is BindableObject element && element.BindingContext is string email)
        {
            _viewModel.RemoveInviteCommand.Execute(email);
        }
    }
}
