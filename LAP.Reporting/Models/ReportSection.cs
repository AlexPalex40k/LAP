namespace LAP.Reporting.Models
{
    public class ReportSection
    {
        public string TitleRu { get; set; } = string.Empty;
        public string TitleEn { get; set; } = string.Empty;
        public string DescriptionRu { get; set; } = string.Empty;
        public string DescriptionEn { get; set; } = string.Empty;
        public IList<ReportMetric> Metrics { get; set; } = new List<ReportMetric>();
    }
}
