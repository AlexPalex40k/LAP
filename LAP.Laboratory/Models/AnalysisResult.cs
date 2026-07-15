namespace LAP.Laboratory.Models
{
    public class AnalysisResult
    {
        /// <summary>
        /// Название анализируемого параметра.
        /// </summary>
        public string Parameter { get; set; }

        /// <summary>
        /// Полученное значение параметра.
        /// </summary>
        public string Value { get; set; }

        /// <summary>
        /// Единица измерения значения.
        /// </summary>
        public string Unit { get; set; }

        /// <summary>
        /// Референсный диапазон для параметра.
        /// </summary>
        public string ReferenceRange { get; set; }
    }
}
