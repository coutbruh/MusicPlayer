using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Threading;
using Microsoft.Identity.Client;
using Proect_Numbero_1.Server;

namespace Proect_Numbero_1.View.Windows
{
    public partial class MainWindow : Window
    {
        public List<DownloadMusic> trackList = new List<DownloadMusic>();
        public int currentIndex = 0;
        private DispatcherTimer _progressTimer;
        private bool _isDraggingProgress = false;
        private bool _isLiked = false;
        private int _currentUserId;

        public MainWindow(int userId)
        {
            _currentUserId = userId;
            InitializeComponent();
            HomePage.Initialize(this);
            InitializeMusicControls();
            mediaPlayer.MediaOpened += mediaPlayer_MediaOpened;

            using (var bdvar = new SQL_server())
            {   string namedown="";
                // Ищем пользователя по переданному ID
                var user = bdvar.Users.FirstOrDefault(u => u.id == userId);
                var downlnamemus= bdvar.DownloadsMusic.FirstOrDefault();
                namedown = downlnamemus.Title;
                if (user != null)
                {   
                    string usernameforTB = user.name;
                    UsernameTextblockMain.Text = usernameforTB;
                    CurrentTrackTitle.Text = downlnamemus.Title;
                }
                else
                {
                    UsernameTextblockMain.Text = "User Undetected";
                }
            }
        }

        public MainWindow() : this(0)
        {
        }


        private void InitializeMusicControls()
        {
            _progressTimer = new DispatcherTimer();
            _progressTimer.Interval = TimeSpan.FromMilliseconds(500);
            _progressTimer.Tick += ProgressTimer_Tick;
        }

        private void ProgressTimer_Tick(object sender, EventArgs e)
        {
            if (mediaPlayer != null && mediaPlayer.Source != null && mediaPlayer.NaturalDuration.HasTimeSpan && !_isDraggingProgress)
            {
                if (sliderProgress != null)
                {
                    sliderProgress.Minimum = 0;
                    sliderProgress.Maximum = mediaPlayer.NaturalDuration.TimeSpan.TotalSeconds;
                    sliderProgress.Value = mediaPlayer.Position.TotalSeconds;
                }
                UpdateTimeDisplay();
            }
        }

        private void UpdateTimeDisplay()
        {
            if (mediaPlayer != null && mediaPlayer.NaturalDuration.HasTimeSpan)
            {
                if (tbCurrentTime != null)
                    tbCurrentTime.Text = mediaPlayer.Position.ToString(@"m\:ss");
                if (tbTotalTime != null)
                    tbTotalTime.Text = mediaPlayer.NaturalDuration.TimeSpan.ToString(@"m\:ss");
            }
            else
            {
                if (tbCurrentTime != null)
                    tbCurrentTime.Text = "0:00";
                if (tbTotalTime != null)
                    tbTotalTime.Text = "0:00";
            }
        }

        private void mediaPlayer_MediaOpened(object sender, RoutedEventArgs e)
        {
            if (mediaPlayer != null && mediaPlayer.NaturalDuration.HasTimeSpan && sliderProgress != null)
            {
                sliderProgress.Maximum = mediaPlayer.NaturalDuration.TimeSpan.TotalSeconds;
                UpdateTimeDisplay();

                // Обновляем состояние кнопки лайка при смене трека
                UpdateLikeButtonState();
            }
        }

        private void sliderProgress_ValueChanged(object sender, RoutedPropertyChangedEventArgs<double> e)
        {
            if (!_isDraggingProgress && mediaPlayer != null && mediaPlayer.Source != null && mediaPlayer.NaturalDuration.HasTimeSpan)
            {
                mediaPlayer.Position = TimeSpan.FromSeconds(sliderProgress.Value);
            }
        }

        private void sliderProgress_PreviewMouseLeftButtonDown(object sender, System.Windows.Input.MouseButtonEventArgs e)
        {
            _isDraggingProgress = true;
        }

        private void sliderProgress_PreviewMouseLeftButtonUp(object sender, System.Windows.Input.MouseButtonEventArgs e)
        {
            if (_isDraggingProgress && mediaPlayer != null && mediaPlayer.Source != null)
            {
                mediaPlayer.Position = TimeSpan.FromSeconds(sliderProgress.Value);
                _isDraggingProgress = false;
            }
        }

        private void sliderVolume_ValueChanged(object sender, RoutedPropertyChangedEventArgs<double> e)
        {
            if (mediaPlayer != null && sliderVolume != null)
            {
                mediaPlayer.Volume = sliderVolume.Value / 100;
            }
        }

        //  метод для кнопки лайка
        private async void bt_like_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (_currentUserId == 0)
                {
                    MessageBox.Show("Пожалуйста, войдите в систему для добавления в избранное");
                    return;
                }

                if (currentIndex < 0 || currentIndex >= trackList.Count)
                    return;

                var currentTrack = trackList[currentIndex];

                using (var context = new SQL_server())
                {
                    var favoriteService = new FavoriteTrackService(context, _currentUserId);

                    if (!_isLiked)
                    {
                        // Добавляем в избранное
                        bool added = await favoriteService.AddToFavoritesAsync(currentTrack.id);
                        if (added)
                        {
                            _isLiked = true;
                            UpdateLikeButtonAppearance(true);
                            ShowLikeNotification($"'{currentTrack.Title}' добавлен в избранное!", true);
                        }
                    }
                    else
                    {
                        // Удаляем из избранного
                        bool removed = await favoriteService.RemoveFromFavoritesAsync(currentTrack.id);
                        if (removed)
                        {
                            _isLiked = false;
                            UpdateLikeButtonAppearance(false);
                            ShowLikeNotification($"'{currentTrack.Title}' удален из избранного!", false);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка",
                              MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        // метод обновления состояния кнопки лайка
        private async void UpdateLikeButtonState()
        {
            try
            {
                if (_currentUserId == 0) return;
                if (currentIndex < 0 || currentIndex >= trackList.Count) return;

                var currentTrack = trackList[currentIndex];

                using (var context = new SQL_server())
                {
                    var favoriteService = new FavoriteTrackService(context, _currentUserId);
                    _isLiked = await favoriteService.IsTrackInFavoritesAsync(currentTrack.id);

                    // Обновляем UI
                    UpdateLikeButtonAppearance(_isLiked);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка проверки избранного: {ex.Message}");
            }
        }

        // Метод для обновления внешнего вида кнопки лайка
        private void UpdateLikeButtonAppearance(bool isLiked)
        {
            Dispatcher.Invoke(() =>
            {
                if (bt_like != null)
                {
                    if (isLiked)
                    {
                        bt_like.Content = "❤";
                        bt_like.Foreground = Brushes.Red;
                        bt_like.ToolTip = "Удалить из избранного";
                    }
                    else
                    {
                        bt_like.Content = "♡";
                        bt_like.Foreground = Brushes.Gray;
                        bt_like.ToolTip = "Добавить в избранное";
                    }
                }
            });
        }

        private void ShowLikeNotification(string message, bool isAdded)
        {
            MessageBox.Show(message, "Избранное",
                          MessageBoxButton.OK,
                          isAdded ? MessageBoxImage.Information : MessageBoxImage.Warning);
        }

        public void mediaPlayUC(int index)
        {
            HomePage homePage = new HomePage();
            homePage.SetMediaElement(mediaPlayer);
            if (index >= 0 && index < trackList.Count)
            {
                var track = trackList[index];
                if (mediaPlayer != null)
                {
                    mediaPlayer.Source = new Uri(track.FilePath);
                    currentIndex = index;

                    // Обновляем состояние кнопки лайка
                    UpdateLikeButtonState();
                }
            }
        }

        private void bt_homepage_Click(object sender, RoutedEventArgs e)
        {
            HomePage homePage = new HomePage();
            if (contentHP != null)
                contentHP.Content = homePage;
        }

        private void bt_search_Click(object sender, RoutedEventArgs e)
        {
            SearchControl searchControl = new SearchControl();
            if (contentHP != null)
                contentHP.Content = searchControl;
        }
        private void bt_playlist_Click(object sender, RoutedEventArgs e)
        {
            bestie favoritesWindow = new bestie(_currentUserId);

            // Подписываемся на событие воспроизведения треков
            favoritesWindow.PlayTracksRequested += (tracks, startIndex) =>
            {
                PlayTracks(tracks, startIndex);
            };

            favoritesWindow.Owner = this;
            favoritesWindow.Show();
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            bestie favoritesWindow = new bestie(_currentUserId);
            favoritesWindow.PlayTracksRequested += (tracks, startIndex) =>
            {
                PlayTracks(tracks, startIndex);
            };

            favoritesWindow.Owner = this;
            favoritesWindow.Show();
        }
        public void PlayTracks(List<DownloadMusic> tracks, int startIndex = 0)
        {
            if (tracks == null || tracks.Count == 0)
                return;

            Dispatcher.Invoke(() =>
            {
                trackList.Clear();
                trackList.AddRange(tracks);

                if (trackList.Count > 0)
                {

                    // Воспроизводим трек
                    PlayTrack(currentIndex);

                    // Обновляем интерфейс
                    UpdatePlaybackInterface();
                }
            });
        }

        private void UpdatePlaybackInterface()
        {
            if (St != null)
                St.Content = "⏸";

            if (_progressTimer != null)
                _progressTimer.Start();

            // Обновляем состояние кнопки лайка
            UpdateLikeButtonState();
        }
        private void bt_users_Click(object sender, RoutedEventArgs e)
        {      int userID;
            userID = _currentUserId;
            UserPage usersPage = new UserPage(userID);
            if (contentHP != null)
                contentHP.Content = usersPage;
        }

        private void St_Click(object sender, RoutedEventArgs e)
        {
            if (St != null && St.Content.ToString() == "▶")
            {
                // Начинаем воспроизведение
                if (trackList == null || trackList.Count == 0)
                {
                    using (var music = new SQL_server())
                    {
                        trackList = music.DownloadsMusic.ToList();
                        var downlnamemus = music.DownloadsMusic.FirstOrDefault();
                        string namedown = downlnamemus.Title;   
                 
 
                                  UpdateCurrentTrackTitle();
                    }
                }

                if (trackList.Count == 0)
                {
                    MessageBox.Show("Нет доступных треков!");
                    return;
                }

                St.Content = "⏸";

                // Воспроизведение трека
                PlayTrack(currentIndex);
                if (_progressTimer != null)
                    _progressTimer.Start();
            }
            else if (St != null && St.Content.ToString() == "⏸")
            {
                if (mediaPlayer != null)
                    mediaPlayer.Pause();

                if (_progressTimer != null)
                    _progressTimer.Stop();

                // Изменяем кнопку назад на "▶"
                St.Content = "▶";
            }
        }

        private void N_Click(object sender, RoutedEventArgs e)
        {using (var musebd = new SQL_server())
                currentIndex++;
            if (currentIndex >= trackList.Count)
                currentIndex = 0;

            PlayTrack(currentIndex);

            UpdateCurrentTrackTitle();
        }

        private void UpdateCurrentTrackTitle()
        {
            Dispatcher.Invoke(() =>
            {
                if (currentIndex >= 0 && currentIndex < trackList.Count)
                {
                    var currentTrack = trackList[currentIndex];

                    // Обновляем название текущего трека
                    CurrentTrackTitle.Text = currentTrack.Title != null ? currentTrack.Title : "Unknown Track";
                    CurrentTrackArtist.Text = currentTrack.Artist != null ? currentTrack.Artist : "Unknown Artist";
                }
                else
                {
                    CurrentTrackTitle.Text = "No Track";
                    CurrentTrackArtist.Text = "";
                }
            });
        }


        private void P_Click(object sender, RoutedEventArgs e)
        {
            currentIndex--;
            if (currentIndex < 0)
                currentIndex = trackList.Count - 1;

            PlayTrack(currentIndex);
        }

        private void MediaPlayer_MediaEnded(object sender, RoutedEventArgs e)
        {
            NextTrack();
        }

        private void NextTrack()
        {
            currentIndex++;
            if (currentIndex >= trackList.Count)
                currentIndex = 0;

            PlayTrack(currentIndex);
        }


        private void MainWindow_Loaded(object sender, RoutedEventArgs e)
        {
            using (var music = new SQL_server())
            {
                trackList = music.DownloadsMusic.ToList();
            }

            // Подписываемся на событие окончания проигрывания
            if (mediaPlayer != null)
                mediaPlayer.MediaEnded += MediaPlayer_MediaEnded;

            // Инициализация громкости после загрузки окна
            if (sliderVolume != null && mediaPlayer != null)
            {
                mediaPlayer.Volume = sliderVolume.Value / 100;
            }

            // Обновляем состояние кнопки лайка при загрузке
            if (trackList.Count > 0)
            {
                UpdateLikeButtonState();
            }
        }

        public void PlayTrack(int index)
        {
            if (trackList == null || trackList.Count == 0) return;
            if (index < 0 || index >= trackList.Count) return;

            var track = trackList[index];

            if (!File.Exists(track.FilePath))
            {
                MessageBox.Show($"Файл не найден: {track.FilePath}");
                return;
            }

            if (track != null && !string.IsNullOrEmpty(track.FilePath) && mediaPlayer != null)
            {
                try
                {
                    mediaPlayer.Source = new Uri(track.FilePath);
                    PlayMediaEll();

                    if (St != null)
                        St.Content = "⏸";

                    if (_progressTimer != null)
                        _progressTimer.Start();

                    // Обновляем название текущего трека
                    UpdateCurrentTrackTitle();

                    // Обновляем состояние кнопки лайка
                    UpdateLikeButtonState();
                }
                catch (UriFormatException ex)
                {
                    MessageBox.Show($"Некорректный путь: {track.FilePath}\nОшибка: {ex.Message}");
                }
            }
        }

        public void PlayMediaEll()
        {
            if (mediaPlayer != null)
                mediaPlayer.Play();
        }

        protected override void OnClosed(EventArgs e)
        {
            _progressTimer?.Stop();
            base.OnClosed(e);
        }
        public int CurrentUserId => _currentUserId;

        private void Button_Click_1(object sender, RoutedEventArgs e)
        {
            int userID;
            userID = _currentUserId;
            UserPage usersPage = new UserPage(userID);
            if (contentHP != null)
                contentHP.Content = usersPage;
        }

        private void bt_homeback_Click(object sender, RoutedEventArgs e)
        {
            HomePage homePage = new HomePage();
            if (contentHP != null)
                contentHP.Content = homePage;
        }

        private void HomePage_Loaded(object sender, RoutedEventArgs e)
        {

        }
    }
}