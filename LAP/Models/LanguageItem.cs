namespace LAP.Models
{
    public class LanguageItem
    {
        /// <summary>
        /// Код языка в формате культуры.
        /// </summary>
        public string Code { get; set; }

        /// <summary>
        /// Отображаемое название языка для пользователя.
        /// </summary>
        public string DisplayName { get; set; }
    }
}
