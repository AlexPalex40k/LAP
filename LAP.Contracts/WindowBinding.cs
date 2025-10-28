using System.Windows;

namespace LAP.Contracts
{
    /// <summary>
    /// Класс для связки View Ui-окна и ViewModel.
    /// </summary>
    /// <remarks>
    /// Нужен для передачи Ui-окна в родительский ViewModel и последующего использования ContentControl в родительском View.
    /// </remarks>
    public class WindowBinding<TViewModel>
    {
        public WindowBinding(Window window, TViewModel vm)
        {
            Window = window;
            Vm = vm;
        }

        /// <summary>
        /// Window(-контрол).
        /// </summary>
        public Window Window { get; }

        /// <summary>
        /// Экземпляр ViewModel.
        /// </summary>
        public TViewModel Vm { get; }
    }
}
