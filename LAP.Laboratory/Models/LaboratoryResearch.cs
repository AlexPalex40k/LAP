using LAP.Contracts.Interfaces;

namespace LAP.Laboratory.Models
{
    public class LaboratoryResearch : IDataItem
    {
        /// <summary>
        /// Уникальный идентификатор исследования.
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        /// Номер исследуемого образца.
        /// </summary>
        public string SampleNumber { get; set; }

        /// <summary>
        /// Дата создания исследования.
        /// </summary>
        public string Created { get; set; }

        /// <summary>
        /// Тип биоматериала для анализа.
        /// </summary>
        public string Biomaterial { get; set; }

        /// <summary>
        /// Приоритет выполнения исследования.
        /// </summary>
        public string Priority { get; set; }

        /// <summary>
        /// Подразделение, запросившее исследование.
        /// </summary>
        public string Department { get; set; }

        /// <summary>
        /// Врач или инициатор запроса.
        /// </summary>
        public string Requested { get; set; }

        /// <summary>
        /// Полученные результаты исследования.
        /// </summary>
        public string ObtainedResults { get; set; }

        /// <summary>
        /// Справочная информация об истории исследования.
        /// </summary>
        public string History { get; set; }

        /// <summary>
        /// Флаг выбора исследования в списке.
        /// </summary>
        public bool IsSelected { get; set; }

        /// <summary>
        /// Отображаемое имя исследования.
        /// </summary>
        public string DisplayName => SampleNumber;
    }
}
