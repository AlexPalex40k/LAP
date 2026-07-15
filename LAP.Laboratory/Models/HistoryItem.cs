namespace LAP.Laboratory.Models
{
    public class HistoryItem
    {
        /// <summary>
        /// Дата события в истории анализов.
        /// </summary>
        public string Date { get; set; }

        /// <summary>
        /// Тип выполненного исследования.
        /// </summary>
        public string Type { get; set; }

        /// <summary>
        /// Результат исследования.
        /// </summary>
        public string Result { get; set; }
    }
}
