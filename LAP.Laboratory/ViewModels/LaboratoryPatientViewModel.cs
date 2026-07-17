using LAP.Contracts;
using LAP.Contracts.Helpers;
using LAP.Contracts.Modules.LAP.Laboratory;
using LAP.Laboratory.Models;
using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Input;

public class LaboratoryPatientViewModel : BaseViewModel, ILaboratoryPartViewModel
{
    private string _searchText = string.Empty;
    private PatientData? _patientData;
    private PatientData? _selectedPatient;
    private bool _isSearchPopupOpen;

    public LaboratoryPatientViewModel(ICommand backCommand)
    {
        BackCommand = backCommand;
        SaveCommand = new RelayCommand(_ => Save());
    }

    public ICommand BackCommand { get; }

    public ICommand SaveCommand { get; }

    public ObservableCollection<PatientData> Patients =>
        DataService.Patients;

    public ObservableCollection<PatientData> FilteredPatients { get; } = new();

    public string SearchText
    {
        get => _searchText;
        set
        {
            if (SetProperty(ref _searchText, value))
            {
                SearchPatients();
            }
        }
    }

    public PatientData? PatientData
    {
        get => _patientData;
        private set => SetProperty(ref _patientData, value);
    }

    public PatientData? SelectedPatient
    {
        get => _selectedPatient;
        set
        {
            if (!SetProperty(ref _selectedPatient, value))
            {
                return;
            }

            if (value != null)
            {
                PatientData = value;
                IsSearchPopupOpen = false;
            }
        }
    }

    public bool IsSearchPopupOpen
    {
        get => _isSearchPopupOpen;
        set => SetProperty(ref _isSearchPopupOpen, value);
    }

    private void SearchPatients()
    {
        FilteredPatients.Clear();

        if (string.IsNullOrWhiteSpace(SearchText))
        {
            IsSearchPopupOpen = false;
            return;
        }

        string searchText = SearchText.Trim();

        var patients = Patients
            .Where(patient =>
                !string.IsNullOrWhiteSpace(patient.PatientName) &&
                patient.PatientName.Contains(
                    searchText,
                    StringComparison.CurrentCultureIgnoreCase))
            .ToList();

        foreach (PatientData patient in patients)
        {
            FilteredPatients.Add(patient);
        }

        IsSearchPopupOpen = FilteredPatients.Count > 0;
    }

    private void Save()
    {
        MessageBox.Show(
            messageBoxText: "Файл сохранен (нет)",
            caption: "Заглушка",
            button: MessageBoxButton.OK,
            icon: MessageBoxImage.Information,
            defaultResult: MessageBoxResult.OK);
    }
}