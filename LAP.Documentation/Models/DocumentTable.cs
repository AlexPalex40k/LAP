namespace LAP.Documentation.Models
{
    [Serializable]
    public class DocumentTable
    {
        /// <summary>
        /// Заголовки столбцов таблицы.
        /// </summary>
        public List<string> Columns { get; set; } = new();

        /// <summary>
        /// Строки таблицы, разбитые по ячейкам.
        /// </summary>
        public List<List<RowData>> Rows { get; set; } = new();
    }
}
