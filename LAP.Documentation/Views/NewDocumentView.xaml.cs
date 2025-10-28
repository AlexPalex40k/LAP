using System.Dynamic;
using System.IO;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Media;
using System.Xml.Serialization;
using LAP.Documentation.Models;
using LAP.Resources;

namespace LAP.Documentation.Views
{
    /// <summary>
    /// Interaction logic for NewDocumentView.xaml
    /// </summary>
    public partial class NewDocumentView : UserControl
    {
        /// <summary>
        /// Новый документ.
        /// NOTE. Код оставлен без изменений, так как сделан для тестовой презентации.
        /// В последствии код будет изменен после получения ТЗ заказчика.
        /// </summary>
        public NewDocumentView()
        {
            InitializeComponent();
        }

        private void AddTable_Click(object sender, RoutedEventArgs e)
        {
            var dialog = new TableSizeDialog();
            dialog.WindowStartupLocation = WindowStartupLocation.CenterScreen;

            if (dialog.ShowDialog() == true)
            {
                int rows = dialog.Rows;
                int columns = dialog.Columns;

                var dataGrid = new DataGrid
                {
                    AutoGenerateColumns = false,
                    Margin = new Thickness(5),
                    HeadersVisibility = DataGridHeadersVisibility.Column,
                    CanUserAddRows = true,
                    CanUserDeleteRows = true,
                    CanUserResizeColumns = true,
                    CanUserResizeRows = true,
                    CanUserSortColumns = true,
                    BorderBrush = new SolidColorBrush(Colors.LightGray),
                    BorderThickness = new Thickness(1),
                };

                for (int i = 0; i < columns; i++)
                {
                    var column = new DataGridTemplateColumn
                    {
                        Header = CreateEditableHeader($"{Dictionary.Column} {i + 1}"),
                        CellTemplate = CreateCellTemplate($"{Dictionary.Column}{i + 1}"),
                        HeaderStyle = (Style)Application.Current.Resources["DocStyle"]
                    };
                    dataGrid.Columns.Add(column);
                }

                for (int i = 0; i < rows; i++)
                {
                    dataGrid.Items.Add(new { });
                }

                dataGrid.ContextMenu = CreateTableContextMenu(dataGrid);
                DocumentContent.Children.Add(dataGrid);
            }
        }

        private ContextMenu CreateTableContextMenu(DataGrid dataGrid)
        {
            var contextMenu = new ContextMenu();

            var addRowMenuItem = new MenuItem
            {
                Header = Dictionary.AddRow
            };
            addRowMenuItem.Click += (s, e) => AddRowToDataGrid(dataGrid);

            var addColumnMenuItem = new MenuItem
            {
                Header = Dictionary.AddColumn
            };
            addColumnMenuItem.Click += (s, e) => AddColumnToDataGrid(dataGrid);

            var deleteMenuItem = new MenuItem
            {
                Header = Dictionary.DeleteTable
            };
            deleteMenuItem.Click += (s, e) => DeleteTable(dataGrid);

            contextMenu.Items.Add(addRowMenuItem);
            contextMenu.Items.Add(addColumnMenuItem);
            contextMenu.Items.Add(deleteMenuItem);

            return contextMenu;
        }

        private void AddRowToDataGrid(DataGrid dataGrid)
        {
            var newRow = new System.Dynamic.ExpandoObject();

            dataGrid.Items.Add(newRow);
        }

        private void DeleteTable(DataGrid dataGrid)
        {
            DocumentContent.Children.Remove(dataGrid);
        }

        private FrameworkElement CreateEditableHeader(string initialText)
        {
            var textBox = new TextBox
            {
                Text = initialText,
                BorderThickness = new Thickness(0),
                Background = Brushes.Transparent,
                VerticalAlignment = VerticalAlignment.Center,
                HorizontalAlignment = HorizontalAlignment.Center
            };

            return textBox;
        }

        private DataTemplate CreateCellTemplate(string bindingPath)
        {
            var factory = new FrameworkElementFactory(typeof(TextBox));
            factory.SetValue(TextBox.TextProperty, new Binding(bindingPath));
            factory.SetValue(TextBox.BorderThicknessProperty, new Thickness(0));
            factory.SetValue(TextBox.BackgroundProperty, Brushes.Transparent);

            var dataTemplate = new DataTemplate
            {
                VisualTree = factory
            };

            return dataTemplate;
        }

        private void AddText_Click(object sender, RoutedEventArgs e)
        {
            var textBox = new TextBox
            {
                Margin = new Thickness(5),
                MinHeight = 30, 
                Text = Dictionary.NewText,
                TextWrapping = TextWrapping.Wrap,
                AcceptsReturn = true,
                VerticalScrollBarVisibility = ScrollBarVisibility.Auto,
                VerticalAlignment = VerticalAlignment.Top 
            };

            textBox.TextChanged += (s, ev) =>
            {
                var textBox = s as TextBox;
                if (textBox != null)
                {
                    textBox.Height = double.NaN;

                    textBox.Measure(new Size(textBox.ActualWidth, double.PositiveInfinity));
                    textBox.Arrange(new Rect(textBox.DesiredSize));

                    if (textBox.DesiredSize.Height > textBox.MinHeight)
                    {
                        textBox.Height = textBox.DesiredSize.Height;
                    }
                    else
                    {
                        textBox.Height = textBox.MinHeight;
                    }
                }
            };

            DocumentContent.Children.Add(textBox);
        }


        private void AddColumnToDataGrid(DataGrid dataGrid)
        {
            var columnName = $"{Dictionary.Column} {dataGrid.Columns.Count + 1}";

            var column = new DataGridTemplateColumn
            {
                Header = CreateEditableHeader(columnName),
                CellTemplate = CreateCellTemplate($"{Dictionary.Column}{dataGrid.Columns.Count + 1}"),
                HeaderStyle = (Style)Application.Current.Resources["DocStyle"] 
            };

            dataGrid.Columns.Add(column);
        }

        private void SaveDocument_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrEmpty(DocName.Text))
            {
                return;
            }

            var documentElements = new List<DocumentElement>();

            foreach (var child in DocumentContent.Children)
            {
                if (child is DataGrid dataGrid)
                {
                    var table = new DocumentTable
                    {
                        Columns = new List<string>(),
                        Rows = new List<List<RowData>>()
                    };

                    foreach (var column in dataGrid.Columns)
                    {
                        if (column.Header is TextBox headerTextBox)
                        {
                            table.Columns.Add(headerTextBox.Text);
                        }
                        else
                        {
                            table.Columns.Add(column.Header.ToString());
                        }
                    }

                    foreach (var item in dataGrid.Items)
                    {
                        var rowData = new List<RowData>();

                        if (item is ExpandoObject expandoRow)
                        {
                            var rowDict = (IDictionary<string, object>)expandoRow;

                            foreach (var column in dataGrid.Columns)
                            {
                                var columnName = column.Header.ToString();
                                if (rowDict.ContainsKey(columnName))
                                {
                                    rowData.Add(new RowData
                                    {
                                        Key = columnName,
                                        Value = rowDict[columnName]?.ToString() ?? string.Empty
                                    });
                                }
                            }
                        }

                        table.Rows.Add(rowData);
                    }

                    documentElements.Add(new DocumentElement { Table = table });
                }
                else if (child is TextBox textBox)
                {
                    documentElements.Add(new DocumentElement { Text = textBox.Text });
                }
            }

            var serializer = new XmlSerializer(typeof(List<DocumentElement>));
            using (var stream = new FileStream($"document_template_{DocName.Text}.xml", FileMode.Create))
            {
                serializer.Serialize(stream, documentElements);
            }
        }

        public void LoadTemplate(string templateFileName)
        {
            if (!File.Exists(templateFileName))
            {
                return;
            }

            DocumentContent.Children.Clear();

            var serializer = new XmlSerializer(typeof(List<DocumentElement>));
            using (var stream = new FileStream(templateFileName, FileMode.Open))
            {
                var documentElements = (List<DocumentElement>)serializer.Deserialize(stream);

                foreach (var element in documentElements)
                {
                    if (element.Table != null)
                    {
                        var dataGrid = new DataGrid
                        {
                            AutoGenerateColumns = false,
                            Margin = new Thickness(5),
                            HeadersVisibility = DataGridHeadersVisibility.Column,
                            CanUserAddRows = true,
                            CanUserDeleteRows = true,
                            CanUserResizeColumns = true,
                            CanUserResizeRows = true,
                            CanUserSortColumns = true,
                            BorderBrush = new SolidColorBrush(Colors.LightGray),
                            BorderThickness = new Thickness(1)
                        };

                        foreach (var columnName in element.Table.Columns)
                        {
                            var column = new DataGridTemplateColumn
                            {
                                Header = CreateEditableHeader(columnName),
                                CellTemplate = CreateCellTemplate(columnName),
                                HeaderStyle = (Style)Application.Current.Resources["DocStyle"]
                            };
                            dataGrid.Columns.Add(column);
                        }

                        foreach (var rowData in element.Table.Rows)
                        {
                            dynamic newRow = new ExpandoObject();
                            var rowDict = (IDictionary<string, object>)newRow;

                            foreach (var columnName in element.Table.Columns)
                            {
                                var cellValue = rowData.FirstOrDefault(x => x.Key == columnName)?.Value ?? string.Empty;
                                rowDict[columnName] = cellValue;
                            }

                            dataGrid.Items.Add(newRow);
                        }

                        dataGrid.ContextMenu = CreateTableContextMenu(dataGrid);
                        DocumentContent.Children.Add(dataGrid);
                    }
                    else if (!string.IsNullOrEmpty(element.Text))
                    {
                        var textBox = new TextBox
                        {
                            Margin = new Thickness(5),
                            MinHeight = 30,
                            Text = element.Text,
                            TextWrapping = TextWrapping.Wrap,
                            AcceptsReturn = true,
                            VerticalScrollBarVisibility = ScrollBarVisibility.Auto,
                            VerticalAlignment = VerticalAlignment.Top
                        };

                        DocumentContent.Children.Add(textBox);
                    }
                }
            }
        }
    }
}