using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media.Animation;

namespace LAP.Resources
{
    //Класс изначального дизайн-проекта. Является рудиментом, можно удалить после переопределния классов с кнопками во вьюшках.
    public static class ViewHelper
    {
        public static void SearchData<T>(string searchText, ObservableCollection<T> collection, DataGrid dataGrid, Func<T, bool> filter) where T : class
        {
            if (string.IsNullOrEmpty(searchText))
            {
                dataGrid.ItemsSource = collection;
                return;
            }

            var filteredData = collection.Where(filter).ToList();
            dataGrid.ItemsSource = filteredData;
        }

        public static void DataGrid_MouseDoubleClick<T>(object sender, MouseButtonEventArgs e, Func<T, FrameworkElement> createView)
        {
            var dataGrid = sender as DataGrid;
            if (dataGrid != null && dataGrid.SelectedItem != null)
            {
                var selectedCell = dataGrid.CurrentCell;

                if (selectedCell.Column.Header.ToString() != "To workflow")
                {
                    if (dataGrid.SelectedItem is T selectedItem)
                    {
                        //var mainWindow = Application.Current.MainWindow as MainWindow;
                        //if (mainWindow != null)
                        //{
                        //    var view = createView(selectedItem);
                        //    mainWindow.ContentArea.Content = view;
                        //}
                    }
                }
            }
        }

        public static void NavigateToView(UserControl view)
        {
            //var mainWindow = Application.Current.MainWindow as MainWindow;
            //if (mainWindow != null)
            //{
            //    mainWindow.ContentArea.Content = view;
            //}
        }

        public static void NavigateBack(UserControl targetView, string tabControlName, string tabItemName)
        {
            //var mainWindow = Application.Current.MainWindow as MainWindow;
            //if (mainWindow != null)
            //{
            //    mainWindow.ContentArea.Content = targetView;

            //    var tabControl = targetView.FindName(tabControlName) as TabControl;
            //    if (tabControl != null)
            //    {
            //        var tabItem = targetView.FindName(tabItemName) as TabItem;
            //        if (tabItem != null)
            //        {
            //            tabControl.SelectedItem = tabItem;
            //        }
            //    }
            //}
        }

        public static int GenerateNewId( string file)
        {
            string filePath = System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, file);

            //if (System.IO.File.Exists(filePath))
            //{
            //    string existingJson = System.IO.File.ReadAllText(filePath);
            //    var researchAnalysesList = JsonSerializer.Deserialize<List<LaboratoryResearch>>(existingJson);

            //    if (researchAnalysesList.Any())
            //    {
            //        return researchAnalysesList.Max(r => r.Id) + 1;
            //    }
            //}

            return 1;
        }

        public static void ShowSuccessMessage(StackPanel successMessagePanel, TextBlock successText)
        {
            successMessagePanel.Visibility = Visibility.Visible;

            var textOpacityAnimation = new DoubleAnimation(0, 1, TimeSpan.FromSeconds(1));
            successText.BeginAnimation(TextBlock.OpacityProperty, textOpacityAnimation);

            var checkVisibilityAnimation = new ObjectAnimationUsingKeyFrames
            {
                KeyFrames =
                {
                    new DiscreteObjectKeyFrame(Visibility.Visible, KeyTime.FromTimeSpan(TimeSpan.FromSeconds(1)))
                }
            };

            var fadeOutAnimation = new DoubleAnimation(3, 0, TimeSpan.FromSeconds(1));
            fadeOutAnimation.Completed += (s, e) =>
            {
                successMessagePanel.Visibility = Visibility.Collapsed;
            };

            successText.BeginAnimation(TextBlock.OpacityProperty, fadeOutAnimation);
        }
    }
}
