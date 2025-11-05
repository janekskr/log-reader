using Microsoft.Win32;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.IO;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;

namespace log_reader
{
    public partial class MainWindow : Window
    {
        private ObservableCollection<LogEntry> logEntries = new ObservableCollection<LogEntry>();

        public MainWindow()
        {
            InitializeComponent();
            Logs.ItemsSource = logEntries;

            Filter.SelectionChanged += Filter_SelectionChanged;
        }

        private void ButtonWczytaj_Click(object sender, RoutedEventArgs e)
        {
            OpenFileDialog openFileDialog = new OpenFileDialog
            {
                Filter = "Pliki logów (*.log)|*.log|Wszystkie pliki (*.*)|*.*"
            };

            if (openFileDialog.ShowDialog() == true)
            {
                WczytajLog(openFileDialog.FileName);
            }
        }

        private void WczytajLog(string filePath)
        {
            if (!File.Exists(filePath))
            {
                StatusTextBlock.Text = "Plik nie istnieje.";
                return;
            }

            logEntries.Clear();
            int pominiete = 0;

            
                foreach (var line in File.ReadAllLines(filePath))
                {
                    if (string.IsNullOrWhiteSpace(line))
                        continue;

                    try
                    {
                        string[] parts = line.Split(';');
                        if (parts.Length < 3)
                        {
                            pominiete++;
                            continue;
                        }

                        DateTime timestamp;
                        if (!DateTime.TryParse(parts[0], out timestamp))
                        {
                            pominiete++;
                            continue;
                        }

                        string poziom = parts[1];
                        string wiadomosc = parts[2];

                        logEntries.Add(new LogEntry
                        {
                            Timestamp = timestamp,
                            Poziom = poziom,
                            Wiadomosc = wiadomosc
                        });
                    }
                    catch
                    {
                        pominiete++;
                    }
                }

                StatusTextBlock.Text = $"Wczytano {logEntries.Count} wpisów. Pominięto {pominiete}.";
            
        }

        private void Filter_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (Logs == null || Logs.ItemsSource == null)
                return;

            string selected = (Filter.SelectedItem as ComboBoxItem)?.Content?.ToString();

            ICollectionView view = CollectionViewSource.GetDefaultView(Logs.ItemsSource);

            if (selected == "Wszystkie")
            {
                view.Filter = null;
            }
            else
            {
                view.Filter = item => (item as LogEntry)?.Poziom == selected;
            }

            view.Refresh();
        }
    }
}