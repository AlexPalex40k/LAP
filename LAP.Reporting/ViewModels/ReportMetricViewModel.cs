namespace LAP.Reporting.ViewModels;

public class ReportMetricViewModel
{
    public ReportMetricViewModel(string title, string value, string commentary)
    {
        Title = title;
        Value = value;
        Commentary = commentary;
    }

    public string Title { get; }
    public string Value { get; }
    public string Commentary { get; }
}