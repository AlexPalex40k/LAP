using System.Windows;
using System.Windows.Controls;
using LAP.Contracts.Enums;
using LAP.Helpers;
using LAP.Laboratory.Models;
using LAP.Resources;

namespace LAP.Laboratory.Views
{
    /// <summary>
    /// Interaction logic for LaboratoryPatientCardView.xaml
    /// </summary>
    public partial class LaboratoryPatientCardView : UserControl
    {
        public LaboratoryPatientCardView()
        {
            InitializeComponent();
        }

        //private void SaveButton_Click(object sender, RoutedEventArgs e)
        //{
        //    SaveButton.IsEnabled = false;

        //    var currentPatient = DataContext as PatientData;

        //    var sampleData = new PatientData
        //    {
        //        Id = currentPatient?.Id ?? 0,
        //        PatientName = PatientName.Text,
        //        Gender = (Gender)Gender.SelectedItem,
        //        BirthDate = (BirthDate.SelectedDate ?? DateTime.Today).Date,
        //        City = City.Text,
        //        Address = Address.Text,
        //        Document = Document.Text,
        //        Phone = Phone.Text,
        //        Email = Email.Text,
        //        MedicalCard = currentPatient?.MedicalCard ?? PatientsHelper.GenerateMedicalCardNumber(),
        //        RegisteredDate = currentPatient?.RegisteredDate ?? DateTime.Now
        //    };

        //    if (sampleData.Id == 0)
        //    {
        //        //sampleData.Id = PatientsHelper.GeneratePatientId(DataService.Patients.ToList());
        //        DataService.Patients.Add(sampleData);
        //    }
        //    else
        //    {
        //        var existingPatient = DataService.Patients.FirstOrDefault(p => p.Id == sampleData.Id) as PatientData;
        //        if (existingPatient != null)
        //        {
        //            existingPatient.PatientName = sampleData.PatientName;
        //            existingPatient.Gender = sampleData.Gender;
        //            existingPatient.BirthDate = sampleData.BirthDate;
        //            existingPatient.City = sampleData.City;
        //            existingPatient.Address = sampleData.Address;
        //            existingPatient.Document = sampleData.Document;
        //            existingPatient.Phone = sampleData.Phone;
        //            existingPatient.Email = sampleData.Email;
        //            existingPatient.MedicalCard = sampleData.MedicalCard;
        //            existingPatient.RegisteredDate = sampleData.RegisteredDate;
        //        }
        //    }

        //    DataService.SavePatients();

        //    SaveButton.IsEnabled = true;
        //    ViewHelper.ShowSuccessMessage(SuccessMessagePanel, SuccessText);
        //}
    }
}
