namespace LAP.Documentation.Models
{
    [Serializable]
    public class RowData
    {
        /// <summary>
        /// Ключ или название ячейки.
        /// </summary>
        public string Key { get; set; }

        /// <summary>
        /// Значение, отображаемое в ячейке.
        /// </summary>
        public string Value { get; set; }
    }
}
