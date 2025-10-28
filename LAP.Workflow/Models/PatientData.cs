using LAP.Contracts.Enums;
using LAP.Contracts.Interfaces;

namespace LAP.Workflow.Models
{
    // ????? PatientData ??? ????????? ??????
    public class WorkflowPatientData : IDataItem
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
        /// Штрихкод, привязанный к пациенту.
        /// </summary>
        public string Barcode { get; set; }

        /// <summary>
        /// Дата выполнения анализа.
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
        /// Документ пациента (паспорт, полис и т.п.).
        /// </summary>
        public string Document { get; set; }

        /// <summary>
        /// Контактный телефон пациента.
        /// </summary>
        public string Phone { get; set; }

        /// <summary>
        /// Электронная почта пациента.
        /// </summary>
        public string Email { get; set; }

        /// <summary>
        /// Имя пациента для отображения в интерфейсе.
        /// </summary>
        public string DisplayName => PatientName;
    }
}
