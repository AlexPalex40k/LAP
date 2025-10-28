using System.Windows;
using System.Windows.Shapes;

namespace LAP.Workflow.Models
{
    public class Connection
    {
        /// <summary>
        /// Элемент, из которого начинается связь.
        /// </summary>
        public UIElement From { get; set; }

        /// <summary>
        /// Элемент, в который направлена связь.
        /// </summary>
        public UIElement To { get; set; }

        /// <summary>
        /// Линия, визуализирующая связь.
        /// </summary>
        public Line Line { get; set; }

        /// <summary>
        /// Стрелка, указывающая направление связи.
        /// </summary>
        public Path Arrow { get; set; }
    }
}
