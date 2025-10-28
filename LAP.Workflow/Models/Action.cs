namespace LAP.Workflow.Models
{
    public class Action
    {
        /// <summary>
        /// Название действия рабочего процесса.
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// Технический тег, идентифицирующий действие.
        /// </summary>
        public string Tag { get; set; }
    }
}
