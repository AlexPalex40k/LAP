using System.Collections.ObjectModel;
using LAP.Contracts;
using LAP.Contracts.Modules.LAP.Reporting;
using LAP.Reporting.Models;
using LAP.Resources;

namespace LAP.Reporting.ViewModels
{
    public class ReportingViewModel : BaseViewModel, IReportingViewModel
    {
        public ReportingViewModel()
        {
            DictionaryModuleHeader = "ReportingTab";
            ModuleIcon = "\ud83d\udcca";

            RawSections.CollectionChanged += OnRawSectionsChanged;
            TestData.LoadFromFileAsync(RawSections, TestData.ReportSectionsFile).ConfigureAwait(true);
        }

        public string DictionaryModuleHeader { get; set; }
        public string ModuleIcon { get; set; }
        public ObservableCollection<ReportSectionViewModel> Sections { get; } = new();
        private ObservableCollection<ReportSection> RawSections { get; } = new();

        private void OnRawSectionsChanged(object? sender, System.Collections.Specialized.NotifyCollectionChangedEventArgs e)
        {
            if (e.Action == System.Collections.Specialized.NotifyCollectionChangedAction.Reset)
            {
                Sections.Clear();
                return;
            }

            if (e.OldItems != null && e.Action == System.Collections.Specialized.NotifyCollectionChangedAction.Remove)
            {
                Sections.Clear();
                foreach (var s in RawSections)
                {
                    Sections.Add(CreateSection(s));
                }
            }

            if (e.NewItems != null)
            {
                foreach (var item in e.NewItems)
                {
                    if (item is ReportSection section)
                    {
                        Sections.Add(CreateSection(section));
                    }
                }
            }
        }

        private static ReportSectionViewModel CreateSection(ReportSection section)
        {
            var metrics = section.Metrics.Select(CreateMetric);
            return new ReportSectionViewModel(
                section.TitleRu,
                section.DescriptionRu,
                metrics);
        }

        private static ReportMetricViewModel CreateMetric(ReportMetric metric)
        {
            return new ReportMetricViewModel(
                metric.NameRu,
                metric.Value,
                metric.CommentaryRu);
        }
    }
}
