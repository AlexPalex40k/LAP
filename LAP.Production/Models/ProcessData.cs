namespace LAP.Production.Models;

public class ProcessData
{
    /// <summary>
    /// Название технологического процесса.
    /// </summary>
    public string Process { get; set; }

    /// <summary>
    /// Текущее состояние процесса.
    /// </summary>
    public string Status { get; set; }

    /// <summary>
    /// Время запуска процесса.
    /// </summary>
    public DateTime StartTime { get; set; }

    /// <summary>
    /// Плановое время завершения процесса.
    /// </summary>
    public DateTime EndDate { get; set; }

    /// <summary>
    /// Список сотрудников, участвующих в процессе.
    /// </summary>
    public string Employees { get; set; }

    /// <summary>
    /// Дополнительное описание процесса.
    /// </summary>
    public string Description { get; set; }
}
