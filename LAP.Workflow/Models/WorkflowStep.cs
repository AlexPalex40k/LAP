using System.Windows.Controls;

namespace LAP.Workflow.Models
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
        /// Визуальный элемент, соответствующий исходному шагу.
        /// </summary>
        public Border FromElement { get; set; }

        /// <summary>
        /// Визуальный элемент, соответствующий целевому шагу.
        /// </summary>
        public Border ToElement { get; set; }
    }
}
