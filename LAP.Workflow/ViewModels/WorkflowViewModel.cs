using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Shapes;
using LAP.Contracts.Enums;
using LAP.Contracts.Interfaces;
using LAP.Resources;
using LAP.Workflow.Models;

namespace LAP.Workflow.ViewModels
{
    public class WorkflowViewModel : INotifyPropertyChanged, IModuleViewModel
    {
        // Поля для перетаскивания и двойного клика
        private UIElement _draggedElement;
        private Point _offset;
        private UIElement _lastClickedElement;
        private DateTime _lastClickTime;
        private UIElement _firstElement;

        // Список созданных соединений (линия + стрелка)
        private readonly List<Connection> _connections = new List<Connection>();

        // Ссылки на Canvas, на котором отрисовываются элементы и соединения.
        // Они сохраняются, чтобы иметь доступ к ним из методов VM.
        private Canvas _workflowCanvas;
        private Canvas _connectionsCanvas;

        // Конструктор ViewModel, где задаются заголовок и иконка модуля, а также коллекция действий.
        public WorkflowViewModel()
        {
            DictionaryModuleHeader = "WorkflowTab";
            ModuleIcon = "📜";

            Actions = new List<Models.Action>
            {
                new Models.Action { Name = Dictionary.TurnOn, Tag = "Enable" },
                new Models.Action { Name = Dictionary.TurnOff, Tag = "Disable" },
                new Models.Action { Name = Dictionary.Transfer, Tag = "Transfer" }
            };

            Devices = new List<Device>()
            {
                new Device() { Name = Dictionary.Analyzer, ConnectionType = ConnectionType.USB }
            };

            DataItems = new List<IDataItem>()
            {
                new WorkflowPatientData(){ PatientName = "SN001" },
                new WorkflowPatientData(){ PatientName = "SN002" }
            };
        }

        public string DictionaryModuleHeader { get; set; }
        public string ModuleIcon { get; set; }
        public List<Device> Devices { get; set; }
        public List<Models.Action> Actions { get; set; }
        public List<IDataItem> DataItems { get; set; }

        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string propName = "")
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propName));
        }

        private string _messageText;

        public string MessageText
        {
            get => _messageText;
            set
            {
                if (_messageText != value)
                {
                    _messageText = value;
                    OnPropertyChanged();
                }
            }
        }

        /// <summary>
        /// Обрабатывает событие MouseDown для TextBlock из DataGrid с устройствами.
        /// Запускает DragDrop для перетаскивания текста элемента.
        /// </summary>
        /// <param name="sender">Источник события (TextBlock)</param>
        /// <param name="e">Аргументы события MouseButtonEventArgs</param>
        public void OnGridElementMouseDown(object sender, MouseButtonEventArgs e)
        {
            if (sender is Button tb)
            {
                DragDrop.DoDragDrop(tb, tb.Content?.ToString(), DragDropEffects.Move);
            }
        }

        ///// <summary>
        ///// Обрабатывает событие MouseDown для кнопок из DataGrid с действиями.
        ///// Запускает DragDrop для перетаскивания текста кнопки.
        ///// </summary>
        ///// <param name="sender">Источник события (Button)</param>
        ///// <param name="e">Аргументы события MouseButtonEventArgs</param>
        //public void OnActionButtonMouseDown(object sender, MouseButtonEventArgs e)
        //{
        //    if (sender is Button btn)
        //    {
        //        DragDrop.DoDragDrop(btn, btn.Content?.ToString(), DragDropEffects.Move);
        //    }
        //}

        ///// <summary>
        ///// Обрабатывает событие MouseDown для кнопок из DataGrid с данными.
        ///// Запускает DragDrop для перетаскивания текста кнопки.
        ///// </summary>
        ///// <param name="sender">Источник события (Button)</param>
        ///// <param name="e">Аргументы события MouseButtonEventArgs</param>
        //public void OnDataButtonMouseDown(object sender, MouseButtonEventArgs e)
        //{
        //    if (sender is Button btn)
        //    {
        //        DragDrop.DoDragDrop(btn, btn.Content?.ToString(), DragDropEffects.Move);
        //    }
        //}

        /// <summary>
        /// Обрабатывает событие DragOver для Canvas.
        /// Устанавливает эффект перемещения, позволяющий перетаскивание.
        /// </summary>
        /// <param name="e">Аргументы события DragEventArgs</param>
        public void OnCanvasDragOver(DragEventArgs e)
        {
            e.Effects = DragDropEffects.Move;
        }

        /// <summary>
        /// Обрабатывает событие Drop для Canvas.
        /// Сохраняет ссылки на Canvas и создает перетаскиваемый элемент (Border) с текстом.
        /// </summary>
        /// <param name="e">Аргументы события DragEventArgs</param>
        /// <param name="workflowCanvas">Основной Canvas для элементов</param>
        /// <param name="connectionsCanvas">Canvas для соединительных линий и стрелок</param>
        public void OnCanvasDrop(DragEventArgs e, Canvas workflowCanvas, Canvas connectionsCanvas)
        {
            _workflowCanvas = workflowCanvas;
            _connectionsCanvas = connectionsCanvas;

            if (e.Data.GetDataPresent(DataFormats.StringFormat))
            {
                string droppedText = (string)e.Data.GetData(DataFormats.StringFormat);

                var border = CreateDraggableElement(droppedText);
                Point dropPos = e.GetPosition(_workflowCanvas);

                Canvas.SetLeft(border, dropPos.X);
                Canvas.SetTop(border, dropPos.Y);

                _workflowCanvas.Children.Add(border);
            }
        }

        /// <summary>
        /// Обрабатывает событие MouseMove для Canvas.
        /// Перемещает перетаскиваемый элемент и обновляет соединения.
        /// </summary>
        /// <param name="e">Аргументы события MouseEventArgs</param>
        /// <param name="workflowCanvas">Основной Canvas</param>
        /// <param name="connectionsCanvas">Canvas для соединений</param>
        public void OnCanvasMouseMove(MouseEventArgs e, Canvas workflowCanvas, Canvas connectionsCanvas)
        {
            _workflowCanvas = workflowCanvas;
            _connectionsCanvas = connectionsCanvas;

            if (_draggedElement != null)
            {
                // Вычисляем позицию элемента с учетом смещения курсора
                Point pos = e.GetPosition(_workflowCanvas);
                Canvas.SetLeft(_draggedElement, pos.X - _offset.X);
                Canvas.SetTop(_draggedElement, pos.Y - _offset.Y);

                // Перерисовываем линии и стрелки для всех соединений
                UpdateConnections(_connectionsCanvas);
            }
        }

        /// <summary>
        /// Обрабатывает событие MouseLeftButtonDown для Canvas.
        /// Сохраняет ссылки на Canvas, можно использовать для сброса состояния.
        /// </summary>
        /// <param name="e">Аргументы события MouseEventArgs</param>
        /// <param name="workflowCanvas">Основной Canvas</param>
        /// <param name="connectionsCanvas">Canvas для соединений</param>
        public void OnCanvasMouseLeftButtonDown(MouseEventArgs e, Canvas workflowCanvas, Canvas connectionsCanvas)
        {
            _workflowCanvas = workflowCanvas;
            _connectionsCanvas = connectionsCanvas;
        }

        /// <summary>
        /// Обрабатывает нажатие кнопки "Run".
        /// Выводит сообщение о количестве соединений или предупреждение, если соединений нет.
        /// </summary>
        public void OnRunClick()
        {
            MessageText = _connections.Count == 0 
                ? Dictionary.NoConnectionsYet
                : string.Format(Dictionary.WeHaveConnectionsRunning, _connections.Count);
        }

        /// <summary>
        /// Создает перетаскиваемый элемент (Border) с заданным текстом.
        /// Добавляет обработчики событий для перетаскивания и двойного клика.
        /// Присваивает элементу тип (Tag) на основе коллекций Devices, Actions и DataItems.
        /// </summary>
        /// <param name="text">Текст, который будет отображаться внутри элемента</param>
        /// <returns>Созданный элемент Border</returns>
        private Border CreateDraggableElement(string text)
        {
            var border = new Border
            {
                Child = new TextBlock { Text = text }
            };

            string elementType;
            if (Devices.Exists(d => d.Name == text))
                elementType = Dictionary.Device;
            else if (Actions.Exists(a => a.Name == text))
                elementType = Dictionary.Action;
            else if (DataItems.Exists(di => di.DisplayName == text))
                elementType = Dictionary.Data;
            else
                elementType = Dictionary.Unknown;

            border.Tag = elementType;

            var style = (Style)Application.Current.TryFindResource("BorderCanvasStyle");
            if (style != null)
            {
                border.Style = style;
            }
            else
            {
                border.Background = Brushes.White;
                border.BorderBrush = Brushes.Black;
                border.BorderThickness = new Thickness(1);
                border.Padding = new Thickness(5);
            }

            border.MouseLeftButtonDown += Element_MouseLeftButtonDown;
            border.MouseLeftButtonUp += Element_MouseLeftButtonUp;

            return border;
        }

        /// <summary>
        /// Обрабатывает событие MouseLeftButtonDown для перетаскиваемого элемента (Border).
        /// Определяет, является ли клик двойным, и запускает соответствующую логику.
        /// Также инициирует начало перетаскивания.
        /// </summary>
        /// <param name="sender">Источник события (Border)</param>
        /// <param name="e">Аргументы события MouseButtonEventArgs</param>
        private void Element_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            var currentTime = DateTime.Now;
            var currentElement = sender as UIElement;

            // Определяем двойной клик: если текущий элемент совпадает с предыдущим и время между кликами менее 200 мс
            if (currentElement == _lastClickedElement && (currentTime - _lastClickTime).TotalMilliseconds < 200)
            {
                OnElementMouseDoubleClick(currentElement);
                _lastClickedElement = null;
            }
            else
            {
                // Сохраняем текущий клик как первый для возможного двойного клика
                _lastClickedElement = currentElement;
                _lastClickTime = currentTime;
            }

            // Инициируем перетаскивание: сохраняем элемент и смещение курсора внутри него
            _draggedElement = currentElement;
            _offset = e.GetPosition(_draggedElement);
            (sender as Border)?.CaptureMouse();
        }

        /// <summary>
        /// Обрабатывает событие MouseLeftButtonUp для элемента, завершая операцию перетаскивания.
        /// </summary>
        /// <param name="sender">Источник события (Border)</param>
        /// <param name="e">Аргументы события MouseEventArgs</param>
        private void Element_MouseLeftButtonUp(object sender, MouseEventArgs e)
        {
            if (_draggedElement != null)
            {
                (sender as Border)?.ReleaseMouseCapture();
                _draggedElement = null;
            }
        }

        /// <summary>
        /// Обрабатывает двойной клик по элементу для создания соединения.
        /// Если это первый клик, сохраняет элемент; если уже выбран первый, проверяет, совпадают ли типы
        /// элементов (по свойству Tag). Если они совпадают, соединение не создается.
        /// </summary>
        /// <param name="element">Элемент, по которому совершен двойной клик</param>
        private void OnElementMouseDoubleClick(UIElement element)
        {
            if (_firstElement == null)
            {
                _firstElement = element;
                MessageText = Dictionary.FirstElementSelectedDoubleClickAnotherElementToConnect;
            }
            else
            {
                // Если второй элемент совпадает с первым, проверяем типы (Tag)
                if (_firstElement == element)
                {
                    MessageText = Dictionary.CannotConnectTheSameElementToItself;
                }
                else if (_firstElement is FrameworkElement fe1 && 
                         element is FrameworkElement fe2 &&
                         fe1.Tag != null &&
                         fe2.Tag != null &&
                         fe1.Tag.Equals(fe2.Tag))
                {
                    // Если типы элементов совпадают (например, оба Device или оба Action или оба TestData)
                    MessageText = Dictionary.CannotCreateConnectionBetweenIdenticalElements;
                }
                else
                {
                    // Если типы различаются – создаем соединение
                    if (_connectionsCanvas != null)
                    {
                        CreateConnection(_firstElement, element, _connectionsCanvas);
                    }
                    else
                    {
                        MessageText = $"{Dictionary.Error}. {Dictionary.NoCanvasReferenceToDrawOn}";
                    }
                }
                // Сбрасываем первый элемент независимо от результата
                _firstElement = null;
            }
        }

        /// <summary>
        /// Создает соединение (линию и стрелку) между двумя элементами.
        /// Вычисляет точки подключения для каждого элемента, рисует линию и стрелку, добавляет их на Canvas,
        /// а затем сохраняет соединение в списке для последующего обновления.
        /// </summary>
        /// <param name="from">Первый элемент соединения</param>
        /// <param name="to">Второй элемент соединения</param>
        /// <param name="connectionsCanvas">Canvas, на котором рисуются соединения</param>
        private void CreateConnection(UIElement from, UIElement to, Canvas connectionsCanvas)
        {
            // Вычисляем опорные точки подключения для каждого элемента
            Point fromPos = GetConnectionPoint(from, new Point(Canvas.GetLeft(to), Canvas.GetTop(to)));
            Point toPos = GetConnectionPoint(to, new Point(Canvas.GetLeft(from), Canvas.GetTop(from)));

            // Создаем линию между двумя точками
            var line = new Line
            {
                Stroke = Brushes.Black,
                StrokeThickness = 2,
                X1 = fromPos.X,
                Y1 = fromPos.Y,
                X2 = toPos.X,
                Y2 = toPos.Y
            };

            // Создаем стрелку (Path) для визуального указания направления
            var arrow = new Path
            {
                Stroke = Brushes.Black,
                Fill = Brushes.Black,
                Data = Geometry.Parse("M0,0 L10,5 L0,10 L5,5 Z"), // Геометрия стрелки
                StrokeThickness = 1,
                RenderTransform = new RotateTransform()
            };

            // Вычисляем направление линии, чтобы корректно повернуть стрелку
            double dx = toPos.X - fromPos.X;
            double dy = toPos.Y - fromPos.Y;
            double length = Math.Sqrt(dx * dx + dy * dy);
            if (length > 0)
            {
                dx /= length;
                dy /= length;
            }
            double arrowX = toPos.X - dx * 5;
            double arrowY = toPos.Y - dy * 5;

            // Устанавливаем позицию стрелки на Canvas так, чтобы её центр был в нужном месте
            Canvas.SetLeft(arrow, arrowX - 5);
            Canvas.SetTop(arrow, arrowY - 5);

            // Поворачиваем стрелку в направлении линии
            double angle = Math.Atan2(dy, dx) * 180.0 / Math.PI;
            var rotate = arrow.RenderTransform as RotateTransform;
            if (rotate != null)
            {
                rotate.Angle = angle;
                rotate.CenterX = 5;
                rotate.CenterY = 5;
            }

            // Добавляем линию и стрелку на Canvas для соединений
            connectionsCanvas.Children.Add(line);
            connectionsCanvas.Children.Add(arrow);

            // Сохраняем соединение (линия и стрелка) в списке для последующего обновления при перемещении элементов
            var connection = new Connection
            {
                From = from,
                To = to,
                Line = line,
                Arrow = arrow
            };

            _connections.Add(connection);

            MessageText = Dictionary.ConnectionCreated;
        }

        /// <summary>
        /// Обновляет позиции всех соединений (линий и стрелок) на Canvas.
        /// Пересчитывает точки подключения для каждого соединения и обновляет координаты линии и положение стрелки.
        /// Вызывается при перемещении перетаскиваемого элемента.
        /// </summary>
        /// <param name="connectionsCanvas">Canvas, на котором отрисованы соединения</param>
        private void UpdateConnections(Canvas connectionsCanvas)
        {
            if (connectionsCanvas == null) return;

            foreach (var c in _connections)
            {
                // Пересчитываем точки подключения для линии
                Point fromPos = GetConnectionPoint(c.From, new Point(Canvas.GetLeft(c.To), Canvas.GetTop(c.To)));
                Point toPos = GetConnectionPoint(c.To, new Point(Canvas.GetLeft(c.From), Canvas.GetTop(c.From)));

                // Обновляем координаты линии
                c.Line.X1 = fromPos.X;
                c.Line.Y1 = fromPos.Y;
                c.Line.X2 = toPos.X;
                c.Line.Y2 = toPos.Y;

                // Вычисляем направление для обновления стрелки
                var dx = toPos.X - fromPos.X;
                var dy = toPos.Y - fromPos.Y;
                var length = Math.Sqrt(dx * dx + dy * dy);
                if (length > 0)
                {
                    dx /= length;
                    dy /= length;
                }

                // Обновляем позицию стрелки
                var arrowX = toPos.X - dx * 5;
                var arrowY = toPos.Y - dy * 5;

                Canvas.SetLeft(c.Arrow, arrowX - 5);
                Canvas.SetTop(c.Arrow, arrowY - 5);

                // Обновляем поворот стрелки в направлении линии
                var angle = Math.Atan2(dy, dx) * 180.0 / Math.PI;
                var rotate = c.Arrow.RenderTransform as RotateTransform;
                if (rotate != null)
                {
                    rotate.Angle = angle;
                    rotate.CenterX = 5;
                    rotate.CenterY = 5;
                }
            }
        }

        /// <summary>
        /// Вычисляет точку подключения для элемента на основе его позиции и размера.
        /// Определяет, к какой стороне (верх, низ, лево, право) элемента "подключаться" в зависимости от положения другой точки.
        /// </summary>
        /// <param name="element">Элемент, к которому производится подключение</param>
        /// <param name="fromPos">Позиция, относительно которой определяется сторона подключения</param>
        /// <returns>Точка (Point) подключения на границе элемента</returns>
        private Point GetConnectionPoint(UIElement element, Point fromPos)
        {
            // Получаем позицию элемента на Canvas
            double x = Canvas.GetLeft(element);
            double y = Canvas.GetTop(element);
            Size size = GetElementSize(element);

            // Находим центр элемента
            double centerX = x + size.Width / 2;
            double centerY = y + size.Height / 2;

            // Вычисляем смещение от центра до точки fromPos
            double dx = fromPos.X - centerX;
            double dy = fromPos.Y - centerY;

            if (Math.Abs(dx) > Math.Abs(dy))
            {
                // Если горизонтальное смещение больше, подключаемся к левой или правой стороне
                double sign = (dx > 0) ? 1 : -1;
                double sideX = (sign > 0) ? (x + size.Width) : x;
                // Вычисляем точку на стороне с учетом пропорционального смещения по вертикали
                double sideY = centerY + dy * (size.Width / 2 / Math.Abs(dx));
                return new Point(sideX, sideY);
            }
            else
            {
                // Если вертикальное смещение больше, подключаемся к верхней или нижней стороне
                double sign = (dy > 0) ? 1 : -1;
                double sideY = (sign > 0) ? (y + size.Height) : y;
                double sideX = centerX + dx * (size.Height / 2 / Math.Abs(dy));
                return new Point(sideX, sideY);
            }
        }

        /// <summary>
        /// Получает фактический размер элемента.
        /// Если элемент является FrameworkElement, возвращает его фактическую ширину и высоту,
        /// иначе возвращает размер (0,0).
        /// </summary>
        /// <param name="element">Элемент, размер которого требуется определить</param>
        /// <returns>Размер элемента в виде структуры Size</returns>
        private Size GetElementSize(UIElement element)
        {
            if (element is FrameworkElement fe)
            {
                return new Size(fe.ActualWidth, fe.ActualHeight);
            }

            return new Size(0, 0);
        }
    }
}
