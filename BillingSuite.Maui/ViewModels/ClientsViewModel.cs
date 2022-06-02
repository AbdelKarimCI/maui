using System.Collections.ObjectModel;
using BillingSuite.Models;
using BillingSuite.Pages;
using BillingSuite.Repositories;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace BillingSuite.ViewModels;

public partial class ClientsViewModel : ViewModelBase
{
    private readonly ClientRepository _clientRepository;
    private readonly IAsyncRelayCommand _refreshCommand;

    public ObservableCollection<Client> Items { get; } = new();

    [ObservableProperty]
    private string _searchTerm = string.Empty;

    public ClientsViewModel(ClientRepository clientRepository)
    {
        _clientRepository = clientRepository;
        Title = "Clients";
        _refreshCommand = new AsyncRelayCommand(LoadAsync, () => !IsBusy);
    }

    public override IAsyncRelayCommand RefreshCommand => _refreshCommand;

    [RelayCommand]
    private async Task GoToCreateAsync()
    {
        await Shell.Current.GoToAsync(nameof(ClientEditorPage)).ConfigureAwait(false);
    }

    [RelayCommand]
    private async Task GoToEditAsync(Client client)
    {
        if (client == null)
        {
            return;
        }

        var route = $"{nameof(ClientEditorPage)}?clientId={client.Id}";
        await Shell.Current.GoToAsync(route).ConfigureAwait(false);
    }

    [RelayCommand]
    private async Task SearchAsync()
    {
        await LoadAsync().ConfigureAwait(false);
    }

    [RelayCommand]
    private async Task DeleteAsync(Client client)
    {
        if (client == null)
        {
            return;
        }

        await _clientRepository.DeleteAsync(client).ConfigureAwait(false);
        await LoadAsync().ConfigureAwait(false);
    }

    private async Task LoadAsync()
    {
        if (IsBusy)
        {
            return;
        }

        try
        {
            IsBusy = true;
            _refreshCommand.NotifyCanExecuteChanged();
            Items.Clear();

            var results = await _clientRepository.SearchAsync(SearchTerm).ConfigureAwait(false);
            foreach (var client in results)
            {
                Items.Add(client);
            }
        }
        finally
        {
            IsBusy = false;
            _refreshCommand.NotifyCanExecuteChanged();
        }
    }
}
