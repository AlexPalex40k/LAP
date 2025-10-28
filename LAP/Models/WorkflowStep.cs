using System.Windows.Controls;

namespace LAP.Models
{
    public class WorkflowStep
    {
        /// <summary>
        /// Идентификатор исходного шага.
        /// </summary>
        public string From { get; set; }

        /// <summary>
        /// Идентификатор целевого шага.
        /// </summary>
        public string To { get; set; }

        /// <summary>
        /// Элемент интерфейса, соответствующий исходному шагу.
        /// </summary>
        public Border FromElement { get; set; }

        /// <summary>
        /// Элемент интерфейса, соответствующий целевому шагу.
        /// </summary>
        public Border ToElement { get; set; }
    }
}
