using LAP.Contracts;
using LAP.Production.Models;

public class ProcessDataViewModel : BaseViewModel
{
    private readonly ProcessData _data;

    public ProcessDataViewModel(ProcessData data)
    {
        _data = data;
    }

    public string Process => _data.Process;
    public string Status => _data.Status;
    public DateTime StartTime => _data.StartTime;
    public DateTime EndDate => _data.EndDate;
    public string Employees => _data.Employees;
    public string Description => _data.Description;

    public string TimeLeftFormatted
    {
        get
        {
            var ts = EndDate - DateTime.Now;
            if (ts < TimeSpan.Zero) ts = TimeSpan.Zero;
            return $"{ts.Days}d {ts.Hours}h {ts.Minutes}m {ts.Seconds}s";
        }
    }

    public void Refresh() => OnPropertyChanged(nameof(TimeLeftFormatted));
}
