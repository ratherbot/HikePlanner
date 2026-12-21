using HikePlanner.Mvvm;
using HikePlanner.ViewModels;

namespace HikePlanner.Views;

public partial class RegisterPage : ContentPage
{
    public RegisterPage()
    {
        InitializeComponent();
        BindingContext = ServiceHelper.GetService<RegisterViewModel>();
    }
}
