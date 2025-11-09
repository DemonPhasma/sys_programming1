using System.Diagnostics;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace sys_programming1
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private async void StartNotepad_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                Status.Text = "Запуск Notepad";

                using (var process = new Process())
                {
                    process.StartInfo = new ProcessStartInfo
                    {
                        FileName = "notepad.exe",
                        UseShellExecute = true,
                        CreateNoWindow = false
                    };

                    process.Start();

                    Status.Text = "Notepad запущен. Автоматическое завершение через 3 секунды...";

                    await Task.Delay(3000);

                    var realProcess = Process.GetProcessesByName("Notepad")[0];
                    realProcess.Kill();

                    Status.Text = "Notepad корректно завершен";
                }
            }
            catch (Exception ex)
            {
                Status.Text = $"Error: {ex.Message}";
            }
        }


        private async void UpdateStatus_Click(object sender, RoutedEventArgs e)
        {
            UpdateStatus.IsEnabled = false;

            try
            {
                await Task.Run(async () =>
                {
                    Dispatcher.Invoke(() => Status.Text = "Запуск Notepad");
                    await Task.Delay(1000);

                    Dispatcher.Invoke(() => Status.Text = "Notepad запущен. Автоматическое завершение через 3 секунды...");
                    await Task.Delay(1000);

                    Dispatcher.Invoke(() => Status.Text = "Завершение работы Notepad");
                    await Task.Delay(1000);

                    Dispatcher.Invoke(() => Status.Text = "Notepad закрыт без ошибок");
                });
            }
            catch (Exception ex)
            { 
                Dispatcher.Invoke(() => Status.Text = $"Error: {ex.Message}");
            }
        }

    }
}