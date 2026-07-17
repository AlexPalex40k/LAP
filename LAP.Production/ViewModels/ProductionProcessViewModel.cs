using System.Collections.ObjectModel;
using System.Windows.Input;
using System.Windows.Threading;
using LAP.Contracts;
using LAP.Contracts.Modules.LAP.Production;
using LAP.Production.Models;
using LAP.Resources;

namespace LAP.Production.ViewModels;

public class ProductionProcessViewModel : BaseViewModel, IProductionProcessViewModel, IDisposable
{
    private readonly DispatcherTimer _timer;

    public ProductionProcessViewModel(ICommand addNewProcessCommand)
    {
        AddNewProcessCommand = addNewProcessCommand;
        Processes = new ObservableCollection<ProcessDataViewModel>();

        LoadDataAsync();

        _timer = new DispatcherTimer { Interval = TimeSpan.FromSeconds(1) };
        _timer.Tick += timerOnTick;
        _timer.Start();
    }

    public ICommand AddNewProcessCommand { get; }

    public ObservableCollection<ProcessDataViewModel> Processes { get; }

    private async void LoadDataAsync()
    {
        var raw = new ObservableCollection<ProcessData>();
        await TestData.LoadFromFileAsync(raw);

        foreach (var item in raw)
        {
            Processes.Add(new ProcessDataViewModel(item));
        }
    }

    private void timerOnTick(object? sender, EventArgs e)
    {
        foreach (var process in Processes)
        {
            process.Refresh();
        }
    }

    public void Dispose()
    {
        _timer.Tick -= timerOnTick;
        _timer.Stop();
    }
}