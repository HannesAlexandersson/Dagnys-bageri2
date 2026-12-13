using System.Threading.Tasks;
using Client.DTOs;
using CommunityToolkit.Mvvm.ComponentModel;
using Core.Entities;
using Core.Interfaces;

namespace Client.ViewModels;

public partial class EditSupplyViewModel : ViewModelBase
{

    private readonly IGenericRepository<Supply>? _supplyRepo;
    private readonly MainWindowViewModel? _mainWindowViewModel;
    private int _supplyId;

    [ObservableProperty]
    public partial bool ShowDialog { get; set; }

    [ObservableProperty]
    public partial SupplyListDto Supply { get; set; } = null!;

    public EditSupplyViewModel()
    {
    }

    public async Task Init(int supplyId)
    {
        _supplyId = supplyId;
        /*  await LoadSupply(); */
    }

}
