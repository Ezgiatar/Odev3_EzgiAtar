namespace Odev3_EzgiAtar.Views;

public partial class TodoPage : ContentPage
{
    public TodoPage()
    {
        InitializeComponent();
    }
    protected override async void OnAppearing()
    {
        base.OnAppearing();
        var vm = BindingContext as ViewModels.TodoViewModel;
        if (vm != null)
        {
            await vm.LoadData();
        }
    }
}