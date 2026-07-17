using LAP.Contracts;
using LAP.Contracts.Helpers;
using LAP.Contracts.Modules.LAP.Laboratory;
using LAP.Laboratory.Models;
using System.Windows;
using System.Windows.Input;

namespace LAP.Laboratory.ViewModels
{
    public class LaboratoryViewModel : BaseViewModel, ILaboratoryViewModel
    {
        private readonly ILaboratoryHistoryViewModelFactory _laboratoryHistoryViewModelFactory;

        private readonly ILaboratoryResearchResultViewModelFactory _laboratoryResultsViewModelFactory;

        private UiBinding<ILaboratoryPartViewModel> _currentUiBinding;
        private bool _isLoading;
        private bool _isInitialized;

        public LaboratoryViewModel(
            ILaboratoryHistoryViewModelFactory laboratoryHistoryViewModelFactory,
            ILaboratoryPatientViewModelFactory laboratoryPatientViewModelFactory,
            ILaboratoryResearchViewModelFactory laboratoryResearchViewModelFactory,
            ILaboratoryAnalysisViewModelFactory laboratoryAnalysisViewModelFactory,
            ILaboratoryPatientCardViewModelFactory laboratoryPatientCardViewModelFactory,
            ILaboratoryResearchResultViewModelFactory laboratoryResultsViewModelFactory)
        {
            _laboratoryHistoryViewModelFactory = laboratoryHistoryViewModelFactory;
            _laboratoryResultsViewModelFactory = laboratoryResultsViewModelFactory;
            DictionaryModuleHeader = "LaboratoryTab";
            ModuleIcon = "📈";

            BackCommand = new RelayCommand(_ => Back());
            AddNewAnalysisCommand = new RelayCommand(_ => AddNewAnalysis());
            AddNewPatientCommand = new RelayCommand(_ => AddNewPatient());
            ShowPatientCardCommand = new RelayCommand(_ => ShowPatientCard());
            ShowPatientHistoryCommand = new RelayCommand(_ => ShowPatientHistory());
            ShowResearchResultCommand = new RelayCommand(_ => ShowResearchResult());

            LaboratoryPatientUiBinding = laboratoryPatientViewModelFactory.Create(BackCommand);
            LaboratoryPatientCardUiBinding = laboratoryPatientCardViewModelFactory.Create(BackCommand, ShowPatientHistoryCommand);
            LaboratoryResearchUiBinding = laboratoryResearchViewModelFactory.Create(
                AddNewAnalysisCommand, 
                AddNewPatientCommand, 
                ShowPatientCardCommand,
                ShowResearchResultCommand
                );
            LaboratoryAnalysisUiBinding = laboratoryAnalysisViewModelFactory.Create(BackCommand);

            CurrentUiBinding = LaboratoryResearchUiBinding;
        }

        public UiBinding<ILaboratoryPartViewModel> CurrentUiBinding
        {
            get => _currentUiBinding;
            set => SetProperty(ref _currentUiBinding, value);
        }

        public WindowBinding<ILaboratoryPartViewModel> LaboratoryHistoryWindow { get; set; }
        public UiBinding<ILaboratoryPartViewModel> LaboratoryPatientUiBinding { get; set; }
        public UiBinding<ILaboratoryPartViewModel> LaboratoryPatientCardUiBinding { get; set; }
        public UiBinding<ILaboratoryPartViewModel> LaboratoryResearchUiBinding { get; set; }
        public WindowBinding<ILaboratoryPartViewModel> LaboratoryResearchResultWindow { get; set; }
        public UiBinding<ILaboratoryPartViewModel> LaboratoryAnalysisUiBinding { get; set; }
        public string DictionaryModuleHeader { get; set; }
        public string ModuleIcon { get; set; }
        public bool IsLoading
        {
            get => _isLoading;
            private set => SetProperty(ref _isLoading, value);
        }

        public ICommand AddNewAnalysisCommand { get; }
        public ICommand AddNewPatientCommand { get; }
        public ICommand BackCommand { get; }
        public ICommand ShowPatientCardCommand { get; }
        public ICommand ShowPatientHistoryCommand { get; }
        public ICommand ShowResearchResultCommand { get; }

        /// <summary>
        /// Загружает данные лабораторного модуля.
        /// Вызывается при создании или открытии модуля.
        /// </summary>
        public async Task InitializeAsync()
        {
            if (_isInitialized)
            {
                return;
            }

            IsLoading = true;

            try
            {
                await DataService.InitializeAsync();

                _isInitialized = true;
            }
            catch (Exception exception)
            {
                MessageBox.Show(
                    $"Не удалось загрузить данные лаборатории:\n" +
                    exception.Message,
                    "Ошибка",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);

                throw;
            }
            finally
            {
                IsLoading = false;
            }
        }
        private void Back()
        {
            CurrentUiBinding = LaboratoryResearchUiBinding;
        }

        private void AddNewAnalysis()
        {
            CurrentUiBinding = LaboratoryAnalysisUiBinding;
        }

        private void AddNewPatient()
        {
            CurrentUiBinding = LaboratoryPatientUiBinding;
        }

        private void ShowPatientCard()
        {
            CurrentUiBinding = LaboratoryPatientCardUiBinding;
        }

        private void ShowPatientHistory()
        {
            LaboratoryHistoryWindow = _laboratoryHistoryViewModelFactory.Create();
            var dialog = LaboratoryHistoryWindow.Window;
            dialog.ShowDialog();
        }

        private void ShowResearchResult()
        {
            LaboratoryResearchResultWindow = _laboratoryResultsViewModelFactory.Create();
            var dialog = LaboratoryResearchResultWindow.Window;
            dialog.ShowDialog();
        }

        /// <summary>
        /// Сохранение данных в файл.
        /// Note. Оставлено как напоминание о желательной реализации.
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private async void ResearchAnalysisDataGrid_CurrentCellChanged(object sender, EventArgs e)
        {
            //await SaveToFileAsync(TestData.ResearchAnalysesFile, ResearchAnalysisCollection);
        }

        private async void PatientsAnalysisDataGrid_CurrentCellChanged(object sender, EventArgs e)
        {
            //await SaveToFileAsync(TestData.SampleDataFile, SampleDataCollection);
        }
    }
}
