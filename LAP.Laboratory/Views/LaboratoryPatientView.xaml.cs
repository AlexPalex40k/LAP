using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using LAP.Contracts.Enums;
using LAP.Contracts.Interfaces;
using LAP.Helpers;
using LAP.Laboratory.Models;
using LAP.Resources;

namespace LAP.Laboratory.Views
{
    /// <summary>
    /// Interaction logic for LaboratoryPatientView.xaml
    /// </summary>
    public partial class LaboratoryPatientView : UserControl
    {
        private ObservableCollection<PatientData> _patients { get; set; } = new ObservableCollection<PatientData>();
        private Popup _searchPopup;

        public LaboratoryPatientView()
        {
            InitializeComponent();
            _patients = PatientsHelper.LoadPatientsFromFile();
            _searchPopup = new Popup();
        }

        private void SearchBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            string searchText = SearchBox.Text.ToLower();

            var filteredPatients = _patients
                .Where(p => p.PatientName.ToLower().Contains(searchText)).ToList();

            if (filteredPatients.Any())
            {
                var listBox = new ListBox
                {
                    ItemsSource = filteredPatients,
                    DisplayMemberPath = "PatientName"
                };

                listBox.SelectionChanged += ListBox_SelectionChanged;

                _searchPopup.Child = listBox;
                _searchPopup.PlacementTarget = SearchBox;
                _searchPopup.Placement = PlacementMode.Bottom;
                _searchPopup.IsOpen = true;
            }
            else
            {
                _searchPopup.IsOpen = false;
            }
        }

        private void ListBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (e.AddedItems.Count > 0)
            {
                var selectedPatient = e.AddedItems[0] as PatientData;
                var newSampleData = new SampleData()
                {
                    PatientData = selectedPatient,
                    SampleNumber = SampleNumber.Text,
                    Priority = Priority.Text,
                    AnalysisDate = CollectionTime.Text,
                };
                if (selectedPatient != null)
                {
                    DataContext = newSampleData;
                    _searchPopup.IsOpen = false;
                }
            }
        }
    }
}
