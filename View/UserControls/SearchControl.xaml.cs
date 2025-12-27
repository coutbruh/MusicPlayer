using Proect_Numbero_1.Server;
using Proect_Numbero_1.View.Windows;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Threading;

namespace Proect_Numbero_1
{
    public partial class SearchControl : UserControl
    {
        public class MusicTrack
        {
            public int Id { get; set; }
            public string Title { get; set; }
            public string Artist { get; set; }
            public string Album { get; set; }
            public string FilePath { get; set; }
        }

        private List<MusicTrack> _allTracks = new List<MusicTrack>();
        private DispatcherTimer _searchTimer;
        private MainWindow _mainWindow;

        public SearchControl()
        {
            InitializeComponent();
            InitializeSearchTimer();
            LoadTracks();
            FindMainWindow();
        }

        private void InitializeSearchTimer()
        {
            _searchTimer = new DispatcherTimer();
            _searchTimer.Interval = TimeSpan.FromMilliseconds(300);
            _searchTimer.Tick += SearchTimer_Tick;
        }

        private void SearchTimer_Tick(object sender, EventArgs e)
        {
            _searchTimer.Stop();
            PerformSearch();
        }

        private void FindMainWindow()
        {
            _mainWindow = Application.Current.MainWindow as MainWindow;
            if (_mainWindow == null)
            {
                _mainWindow = Application.Current.Windows.OfType<MainWindow>().FirstOrDefault();
            }
        }

        private void LoadTracks()
        {
            try
            {
                using (var db = new SQL_server())
                {
                    _allTracks = db.DownloadsMusic
                        .Select(t => new MusicTrack
                        {
                            Id = t.id,
                            Title = t.Title != null ? t.Title : "Unknown Title",
                            Artist = t.Artist != null ? t.Artist : "Unknown Artist",
                            Album = t.Album != null ? t.Album : "Unknown Album",
                            FilePath = t.FilePath,
                        })
                        .ToList();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading tracks: {ex.Message}");
            }
        }

        private void PerformSearch()
        {
            if (_searchTimer == null) return;

            var searchText = searchTextBox.Text.Trim();

            if (string.IsNullOrWhiteSpace(searchText) || searchText == "Search music...")
            {
                ShowWelcome();
                return;
            }

            var results = _allTracks
                .Where(t => ContainsText(t, searchText))
                .ToList();

            ShowResults(results);
        }

        private bool ContainsText(MusicTrack track, string searchText)
        {
            var searchLower = searchText.ToLower();
            return track.Title.ToLower().Contains(searchLower) == true
                || track.Artist.ToLower().Contains(searchLower) == true
                || track.Album.ToLower().Contains(searchLower) == true;
        }

        private void ShowResults(List<MusicTrack> results)
        {
            resultsPanel.Children.Clear();

            if (results.Count == 0)
            {
                ShowNoResults();
                return;
            }

            foreach (var track in results)
            {
                var card = CreateTrackCard(track);
                resultsPanel.Children.Add(card);
            }

            resultsScrollViewer.Visibility = Visibility.Visible;
            welcomePanel.Visibility = Visibility.Collapsed;
            noResultsPanel.Visibility = Visibility.Collapsed;
        }

        private Border CreateTrackCard(MusicTrack track)
        {
            var border = new Border
            {
                Background = new SolidColorBrush(Color.FromRgb(40, 40, 40)),
                Margin = new Thickness(0, 0, 0, 5),
                Padding = new Thickness(15),
                CornerRadius = new CornerRadius(5),
                Cursor = Cursors.Hand
            };

            var grid = new Grid();
            grid.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
            grid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            grid.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });

            // Иконка
            var icon = new TextBlock
            {
                Text = "🎵",
                FontSize = 18,
                Foreground = Brushes.White,
                VerticalAlignment = VerticalAlignment.Center,
                Margin = new Thickness(0, 0, 15, 0)
            };
            Grid.SetColumn(icon, 0);

            // Информация о треке
            var stackPanel = new StackPanel();

            var titleText = new TextBlock
            {
                Text = track.Title,
                Foreground = Brushes.White,
                FontSize = 16,
                FontWeight = FontWeights.Medium,
                TextWrapping = TextWrapping.Wrap
            };

            var artistText = new TextBlock
            {
                Text = track.Artist,
                Foreground = Brushes.Gray,
                FontSize = 14,
                Margin = new Thickness(0, 2, 0, 0)
            };

            stackPanel.Children.Add(titleText);
            stackPanel.Children.Add(artistText);
            Grid.SetColumn(stackPanel, 1);

            grid.Children.Add(icon);
            grid.Children.Add(stackPanel);
            border.Child = grid;

            // Клик по треку
            border.MouseLeftButtonDown += (s, e) => PlayTrack(track);

            // Эффекты при наведении
            border.MouseEnter += (s, e) =>
            {
                border.Background = new SolidColorBrush(Color.FromRgb(50, 50, 50));
            };

            border.MouseLeave += (s, e) =>
            {
                border.Background = new SolidColorBrush(Color.FromRgb(40, 40, 40));
            };

            return border;
        }

        private void PlayTrack(MusicTrack track)
        {
            try
            {
                if (track == null)
                {
                    MessageBox.Show("Трек не выбран");
                    return;
                }

                if (string.IsNullOrEmpty(track.FilePath))
                {
                    MessageBox.Show($"У трека нет пути к файлу: {track.Title}");
                    return;
                }

                // Проверяем существование файла
                if (!File.Exists(track.FilePath))
                {
                    MessageBox.Show($"Файл не найден по пути:\n{track.FilePath}",
                        "Ошибка",
                        MessageBoxButton.OK,
                        MessageBoxImage.Warning);
                    return;
                }

                // Если главное окно не найдено, пробуем найти снова
                if (_mainWindow == null)
                {
                    FindMainWindow();

                    if (_mainWindow == null)
                    {
                        MessageBox.Show("Главное окно плеера не найдено");
                        return;
                    }
                }

                try
                {
                    // Создаем объект DownloadMusic для передачи в главное окно
                    var downloadMusic = new DownloadMusic
                    {
                        id = track.Id,
                        Title = track.Title,
                        Artist = track.Artist,
                        Album = track.Album,
                        FilePath = track.FilePath
                    };

                    // Загружаем все треки из базы для контекста
                    using (var db = new SQL_server())
                    {
                        var allDbTracks = db.DownloadsMusic.ToList();

                        // Находим все треки, соответствующие поиску (по тому же исполнителю или альбому)
                        var relatedTracks = allDbTracks
                            .Where(t =>
                                t.Artist == track.Artist ||
                                t.Album == track.Album ||
                                t.Title.Contains(track.Title.Split(' ')[0])) // Первое слово названия
                            .Distinct()
                            .ToList();

                        // Если не нашли связанных треков, используем только текущий
                        if (relatedTracks.Count == 0)
                        {
                            relatedTracks = allDbTracks
                                .Where(t => t.id == track.Id)
                                .ToList();
                        }

                        // Находим индекс текущего трека в списке
                        int currentIndex = relatedTracks.FindIndex(t => t.id == track.Id);
                        if (currentIndex < 0) currentIndex = 0;

                        // Передаем список треков в главное окно для воспроизведения
                        _mainWindow.PlayTracks(relatedTracks, currentIndex);
                    }

                    // Показываем уведомление
                    ShowTrackNotification(track);
                }
                catch (UriFormatException ex)
                {
                    MessageBox.Show($"Некорректный путь к файлу:\n{track.FilePath}\nОшибка: {ex.Message}",
                        "Ошибка формата",
                        MessageBoxButton.OK,
                        MessageBoxImage.Error);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка при воспроизведении:\n{ex.Message}",
                        "Ошибка воспроизведения",
                        MessageBoxButton.OK,
                        MessageBoxImage.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}");
            }
        }

        private void ShowTrackNotification(MusicTrack track)
        {
            try
            {
                // Можно показывать уведомление в главном окне
                if (_mainWindow != null && _mainWindow.CurrentTrackTitle != null)
                {
                    _mainWindow.CurrentTrackTitle.Text = $"🎵 {track.Title} - {track.Artist}";

                    // Или показываем временное сообщение
                    var tempMessage = new TextBlock
                    {
                        Text = $"Сейчас играет: {track.Title}",
                        Foreground = Brushes.LightGreen,
                        Margin = new Thickness(10)
                    };

                    // Временно заменяем контент (опционально)
                }
            }
            catch
            {
                // Игнорируем ошибки уведомления
            }
        }

        private void ShowWelcome()
        {
            welcomePanel.Visibility = Visibility.Visible;
            noResultsPanel.Visibility = Visibility.Collapsed;
            resultsScrollViewer.Visibility = Visibility.Collapsed;
        }

        private void ShowNoResults()
        {
            welcomePanel.Visibility = Visibility.Collapsed;
            noResultsPanel.Visibility = Visibility.Visible;
            resultsScrollViewer.Visibility = Visibility.Collapsed;
            noResultsText.Text = $"No results for '{searchTextBox.Text}'";
        }

        private void SearchTextBox_GotFocus(object sender, RoutedEventArgs e)
        {
            if (searchTextBox.Text == "Search music...")
            {
                searchTextBox.Text = "";
                searchTextBox.Foreground = Brushes.White;
              
            }
        }

        private void SearchTextBox_LostFocus(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(searchTextBox.Text))
            {
                searchTextBox.Text = "Search music...";
                searchTextBox.Foreground = Brushes.Gray;
                ShowWelcome();
            }
        }

        private void SearchTextBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            if (_searchTimer == null) return;

            _searchTimer.Stop();
            _searchTimer.Start();

       }

        private void SearchTextBox_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Enter)
            {
                if (_searchTimer != null)
                {
                    _searchTimer.Stop();
                }
                PerformSearch();
            }
        }

        private void ClearButton_Click(object sender, RoutedEventArgs e)
        {
            searchTextBox.Text = "";
            searchTextBox.Focus();
             ShowWelcome();
        }

        public void RefreshTracks()
        {
            LoadTracks();
        }

        public void Cleanup()
        {
            if (_searchTimer != null)
            {
                _searchTimer.Stop();
                _searchTimer = null;
            }
        }
    }
}