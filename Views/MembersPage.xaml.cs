using HikePlanner.Models;
using HikePlanner.Mvvm;
using HikePlanner.ViewModels;

namespace HikePlanner.Views;

public partial class MembersPage : ContentPage, IQueryAttributable
{
    private readonly MembersViewModel _viewModel;

    public MembersPage()
    {
        InitializeComponent();
        _viewModel = ServiceHelper.GetService<MembersViewModel>();
        BindingContext = _viewModel;
    }

    public void ApplyQueryAttributes(IDictionary<string, object> query)
        => _viewModel.ApplyQueryAttributes(query);

    protected override void OnAppearing()
    {
        base.OnAppearing();
        _viewModel.OnAppearing();
    }

    private void OnRevokeTapped(object? sender, TappedEventArgs e)
    {
        if (sender is BindableObject element && element.BindingContext is TripMember member)
        {
            _viewModel.RevokeCommand.Execute(member);
        }
    }
}
