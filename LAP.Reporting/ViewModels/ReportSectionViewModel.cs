using System.Collections.ObjectModel;

namespace LAP.Reporting.ViewModels;

public class ReportSectionViewModel
{
    public ReportSectionViewModel(string title, string description, IEnumerable<ReportMetricViewModel> metrics)
    {
        Title = title;
        Description = description;
        Metrics = new ObservableCollection<ReportMetricViewModel>(metrics);
    }

    public string Title { get; }
    public string Description { get; }
    public ObservableCollection<ReportMetricViewModel> Metrics { get; }
}