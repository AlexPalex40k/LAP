namespace LAP.Documentation.Models
{
    [Serializable]
    public class DocumentElement
    {
        /// <summary>
        /// Текстовый блок, выводимый в документе.
        /// </summary>
        public string Text { get; set; }

        /// <summary>
        /// Табличные данные, связанные с элементом документа.
        /// </summary>
        public DocumentTable Table { get; set; }
    }
}
