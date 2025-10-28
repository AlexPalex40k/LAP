using System.Windows.Controls;

namespace LAP.Contracts
{
    /// <summary>
    /// Класс для связки View Ui-контрола и ViewModel.
    /// </summary>
    /// <remarks>
    /// Нужен для передачи Ui-контрола в родительский ViewModel и последующего использования ContentControl в родительском View.
    /// </remarks>
    public class UiBinding<TViewModel>
    {
        public UiBinding(Control uiControl, TViewModel vm)
        {
            UiControl = uiControl;
            Vm = vm;
        }

        /// <summary>
        /// Ui-контрол.
        /// </summary>
        public Control UiControl { get; }

        /// <summary>
        /// Экземпляр ViewModel.
        /// </summary>
        public TViewModel Vm { get; }
    }
}
