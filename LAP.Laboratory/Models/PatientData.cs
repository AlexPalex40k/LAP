using System.Collections.ObjectModel;
using LAP.Contracts.Enums;
using LAP.Contracts.Interfaces;

namespace LAP.Laboratory.Models
{
    public class PatientData : IDataItem
    {
        /// <summary>
        /// Флаг выбора пациента в списке.
        /// </summary>
        public bool IsSelected { get; set; }

        /// <summary>
        /// Уникальный идентификатор пациента.
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        /// Полное имя пациента.
        /// </summary>
        public string PatientName { get; set; }

        /// <summary>
        /// Штрихкод, связанный с пациентом.
        /// </summary>
        public string Barcode { get; set; }

        /// <summary>
        /// Дата проведения анализа.
        /// </summary>
        public string AnalysisDate { get; set; }

        /// <summary>
        /// Номер медицинской карты пациента.
        /// </summary>
        public string MedicalCard { get; set; }

        /// <summary>
        /// Пол пациента.
        /// </summary>
        public Gender Gender { get; set; }

        /// <summary>
        /// Дата рождения пациента.
        /// </summary>
        public DateTime BirthDate { get; set; }

        /// <summary>
        /// Дата регистрации пациента в системе.
        /// </summary>
        public DateTime RegisteredDate { get; set; }

        /// <summary>
        /// Город проживания пациента.
        /// </summary>
        public string City { get; set; }

        /// <summary>
        /// Адрес проживания пациента.
        /// </summary>
        public string Address { get; set; }

        /// <summary>
        /// Документ пациента (паспорт, полис и т.д.).
        /// </summary>
        public string Document { get; set; }

        /// <summary>
        /// Контактный телефон пациента.
        /// </summary>
        public string Phone { get; set; }

        /// <summary>
        /// Адрес электронной почты пациента.
        /// </summary>
        public string Email { get; set; }

        /// <summary>
        /// История проведенных анализов.
        /// </summary>
        public ObservableCollection<HistoryItem> AnalysisHistory { get; set; } = new();

        /// <summary>
        /// Имя пациента для отображения в списках.
        /// </summary>
        public string DisplayName => PatientName;
    }
}
