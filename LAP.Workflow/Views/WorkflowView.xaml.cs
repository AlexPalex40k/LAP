using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using LAP.Workflow.ViewModels;

namespace LAP.Workflow.Views
{
    public partial class WorkflowView : UserControl
    {
        public WorkflowView()
        {
            InitializeComponent();
        }

        private void GridElementButton_MouseDown(object sender, MouseButtonEventArgs e)
        {
            if (DataContext is WorkflowViewModel vm)
                vm.OnGridElementMouseDown(sender, e);
        }

        private void WorkflowCanvas_DragOver(object sender, DragEventArgs e)
        {
            if (DataContext is WorkflowViewModel vm)
                vm.OnCanvasDragOver(e);
        }

        private void WorkflowCanvas_Drop(object sender, DragEventArgs e)
        {
            if (DataContext is WorkflowViewModel vm)
                vm.OnCanvasDrop(e, WorkflowCanvas, ConnectionsCanvas);
        }

        private void WorkflowCanvas_MouseMove(object sender, MouseEventArgs e)
        {
            if (DataContext is WorkflowViewModel vm)
                vm.OnCanvasMouseMove(e, WorkflowCanvas, ConnectionsCanvas);
        }

        private void WorkflowCanvas_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            if (DataContext is WorkflowViewModel vm)
                vm.OnCanvasMouseLeftButtonDown(e, WorkflowCanvas, ConnectionsCanvas);
        }

        private void RunButton_Click(object sender, RoutedEventArgs e)
        {
            if (DataContext is WorkflowViewModel vm)
                vm.OnRunClick();
        }

    }
}