using System.Windows;

namespace LAP.Documentation.Views
{
    /// <summary>
    /// Interaction logic for TableSizeDialog.xaml
    /// </summary>
    public partial class TableSizeDialog : Window
    {
        public int Rows { get; private set; }
        public int Columns { get; private set; }

        /// <summary>
        /// Окно выбора размера таблицы.
        /// NOTE. Код оставлен без изменений, так как сделан для тестовой презентации.
        /// В последствии код будет изменен после получения ТЗ заказчика.
        /// </summary>
        public TableSizeDialog()
        {
            InitializeComponent();
        }

        private void OkButton_Click(object sender, RoutedEventArgs e)
        {
            if (int.TryParse(RowsTextBox.Text, out int rows) && int.TryParse(ColumnsTextBox.Text, out int columns))
            {
                if (rows > 0 && columns > 0)
                {
                    Rows = rows;
                    Columns = columns;
                    DialogResult = true;
                }
            }
        }

        private void CancelButton_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
        }
    }
}

