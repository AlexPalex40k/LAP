using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Threading;
using System.Windows;
using System.Windows.Threading;
using LAP.Contracts;
using LAP.Contracts.Interfaces;
using LAP.Resources;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace LAP
{
    /// <summary>
    /// Interaction logic for App.xaml
    /// </summary>
    public partial class App : Application
    {
        private const string MutexNamePostfix = "A4FB727F-9003-4623-9D42-F7CCB2A5A00A";

        private static ServiceProvider? s_serviceProvider;

        private readonly Mutex _namedMutex;
        private readonly ILogger _logger;
        private Window? _mainWindow;

        public App()
        {
            s_serviceProvider = BuildServiceProvider();

            var loggerFactory = ServiceProvider.GetRequiredService<ILoggerFactory>();
            _logger = loggerFactory.CreateLogger(nameof(App));

            var mutexName = BuildMutexName(Environment.UserName);
            _namedMutex = new Mutex(true, mutexName, out var createdNew);
            if (!createdNew)
            {
                return;
            }
        }

        protected override void OnStartup(StartupEventArgs e)
        {
            Current.DispatcherUnhandledException += OnDispatcherUnhandledException;
            Current.ShutdownMode = ShutdownMode.OnMainWindowClose;
            base.OnStartup(e);

            var mainWindowFactory = ServiceProvider.GetRequiredService<IMainWindowFactory>();
            _mainWindow = mainWindowFactory.CreateMainWindow();
            _mainWindow.Show();

            LogVersionInfo();
            _logger.LogInformation("The application started.");
        }

        protected override void OnExit(ExitEventArgs e)
        {
            base.OnExit(e);

            if (_mainWindow?.DataContext is IDisposable disposable)
            {
                disposable.Dispose();
            }

            _logger.LogInformation("The application is closed.");

            _namedMutex.Dispose();
            GC.KeepAlive(_namedMutex);
            Current.DispatcherUnhandledException -= OnDispatcherUnhandledException;
            ServiceProvider.Dispose();
        }

        private static ServiceProvider ServiceProvider
        {
            get
            {
                if (s_serviceProvider == null)
                {
                    throw new InvalidOperationException("The service provider is not initialized.");
                }

                return s_serviceProvider;
            }
        }

        private static ServiceProvider BuildServiceProvider()
        {
            var services = new ServiceCollection();
            services.AddLogging();

            foreach (var startup in DiscoverModuleStartups(AppDomain.CurrentDomain.BaseDirectory))
            {
                startup.AddImplementations(services);
            }

            return services.BuildServiceProvider();
        }

        private static IEnumerable<IModuleStartup> DiscoverModuleStartups(string moduleFolder)
        {
            var files = Directory.GetFiles(moduleFolder, "LAP*.dll");

            foreach (var file in files)
            {
                var assembly = Assembly.LoadFrom(file);
                var moduleStartupTypes = assembly.GetTypes()
                    .Where(t => typeof(IModuleStartup).IsAssignableFrom(t) && !t.IsAbstract);

                foreach (var startupType in moduleStartupTypes)
                {
                    yield return (IModuleStartup)Activator.CreateInstance(startupType)!;
                }
            }
        }

        private static string BuildMutexName(string userName)
        {
            var mutexName = $"{userName}-{MutexNamePostfix}";
            mutexName = mutexName.Replace('\\', '_');
            mutexName = mutexName.Replace('.', '_');
            mutexName = mutexName.Replace(' ', '_');

            return $"Global\\{mutexName}";
        }

        private void OnDispatcherUnhandledException(object sender, DispatcherUnhandledExceptionEventArgs e)
        {
            _logger.LogError(e.Exception, string.Empty);

            var message = $"{Dictionary.UnexpectedErrorOccurred}. {Dictionary.SeeLogFileForDetails}.";
#if DEBUG
            message = $"{Dictionary.UnexpectedErrorOccurred}: {e.Exception.Message} {Environment.NewLine}{Dictionary.SeeLogFileForDetails}.";
#endif

            MessageBox.Show(
                message,
                Dictionary.Error,
                MessageBoxButton.OK,
                MessageBoxImage.Error);

            e.Handled = true;
        }

        private void LogVersionInfo()
        {
            var fileVersion = GetFileVersion();
            if (!string.IsNullOrEmpty(fileVersion))
            {
                _logger.LogInformation($"The application file version: {fileVersion}");
            }

            var assemblyVersion = GetAssemblyVersion();
            if (!string.IsNullOrEmpty(assemblyVersion))
            {
                _logger.LogInformation($"The application assembly version: {assemblyVersion}");
            }

            var informationalVersion = GetInformationVersion();
            if (!string.IsNullOrEmpty(informationalVersion))
            {
                _logger.LogInformation($"The application information version: {informationalVersion}");
            }
        }

        private static string GetFileVersion()
        {
            var attribute = Assembly.GetEntryAssembly()?
                .GetCustomAttributes<AssemblyFileVersionAttribute>()
                .FirstOrDefault();

            return attribute?.Version ?? string.Empty;
        }

        private static string GetAssemblyVersion()
        {
            return Assembly.GetEntryAssembly()?.GetName().Version?.ToString() ?? string.Empty;
        }

        private static string GetInformationVersion()
        {
            var attribute = Assembly.GetEntryAssembly()?
                .GetCustomAttributes<AssemblyInformationalVersionAttribute>()
                .FirstOrDefault();

            return attribute?.InformationalVersion ?? string.Empty;
        }
    }
}
