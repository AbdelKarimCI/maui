using BillingSuite.Models;
using BillingSuite.Repositories;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace BillingSuite.ViewModels;

public partial class ClientEditorViewModel : ObservableObject
{
    private readonly ClientRepository _clientRepository;

    [ObservableProperty]
    private Client _model = new();

    [ObservableProperty]
    private bool _isNew;

    [ObservableProperty]
    private bool _isBusy;

    public ClientEditorViewModel(ClientRepository clientRepository)
    {
        _clientRepository = clientRepository;
    }

    public async Task InitializeAsync(int? clientId = null)
    {
        if (clientId.HasValue)
        {
            var client = await _clientRepository.GetByIdAsync(clientId.Value).ConfigureAwait(false);
            if (client != null)
            {
                Model = Clone(client);
                IsNew = false;
                return;
            }
        }

        Model = new Client();
        IsNew = true;
    }

    [RelayCommand]
    private async Task SaveAsync()
    {
        if (IsBusy)
        {
            return;
        }

        try
        {
            IsBusy = true;

            if (IsNew)
            {
                Model.CreatedAt = DateTime.UtcNow;
                Model.UpdatedAt = DateTime.UtcNow;
                await _clientRepository.InsertAsync(Model).ConfigureAwait(false);
            }
            else
            {
                Model.UpdatedAt = DateTime.UtcNow;
                await _clientRepository.UpdateAsync(Model).ConfigureAwait(false);
            }

            await Shell.Current.GoToAsync("..").ConfigureAwait(false);
        }
        finally
        {
            IsBusy = false;
        }
    }

    private static Client Clone(Client client) => new()
    {
        Id = client.Id,
        FullName = client.FullName,
        Email = client.Email,
        Phone = client.Phone,
        Address = client.Address,
        CreatedAt = client.CreatedAt,
        UpdatedAt = client.UpdatedAt
    };
}
