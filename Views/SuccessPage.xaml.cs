using HikePlanner.Mvvm;
using HikePlanner.ViewModels;

namespace HikePlanner.Views;

public partial class SuccessPage : ContentPage, IQueryAttributable
{
    private readonly SuccessViewModel _viewModel;

    public SuccessPage()
    {
        InitializeComponent();
        _viewModel = ServiceHelper.GetService<SuccessViewModel>();
        BindingContext = _viewModel;
    }

    public void ApplyQueryAttributes(IDictionary<string, object> query)
        => _viewModel.ApplyQueryAttributes(query);
}
