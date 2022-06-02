using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace BillingSuite.ViewModels;

public abstract partial class ViewModelBase : ObservableObject
{
    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(RefreshCommand))]
    private bool _isBusy;

    [ObservableProperty]
    private string _title = string.Empty;

    public IAsyncRelayCommand InitializeCommand => RefreshCommand;

    public abstract IAsyncRelayCommand RefreshCommand { get; }
}
