using LAP.Contracts.Interfaces;

namespace LAP.Laboratory.Models
{
    public class SampleData : IDataItem
    {
        /// <summary>
        /// Уникальный идентификатор образца.
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        /// Номер образца в лаборатории.
        /// </summary>
        public string SampleNumber { get; set; }

        /// <summary>
        /// Связанные данные пациента.
        /// </summary>
        public IDataItem PatientData { get; set; }

        /// <summary>
        /// Дата проведения анализа по образцу.
        /// </summary>
        public string AnalysisDate { get; set; }

        /// <summary>
        /// Номер направления на исследование.
        /// </summary>
        public string ReferralNumber { get; set; }

        /// <summary>
        /// Приоритет обработки образца.
        /// </summary>
        public string Priority { get; set; }

        /// <summary>
        /// Флаг выбора образца в списке.
        /// </summary>
        public bool IsSelected { get; set; }

        /// <summary>
        /// Имя для отображения в интерфейсе.
        /// </summary>
        public string DisplayName => SampleNumber;
    }
}
