using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using Microsoft.EntityFrameworkCore;
using Proect_Numbero_1.Server;
using System.Collections.ObjectModel;
using Proect_Numbero_1.View.Windows;

namespace Proect_Numbero_1
{
    public partial class bestie : Window
    {
        private int currentUserId;

        public class FavoriteTrack
        {
            public int TrackId { get; set; }
            public int Number { get; set; }
            public string Title { get; set; }
            public string Artist { get; set; }
            public string Album { get; set; }
            public string Duration { get; set; } = "0:00"; // Значение по умолчанию
            public string FilePath { get; set; }
            public DateTime AddedDate { get; set; }
        }

        public ObservableCollection<FavoriteTrack> FavoriteTracks { get; set; }

        public event Action<List<DownloadMusic>, int> PlayTracksRequested;
        private MainWindow mainWindow;

        public bestie(int currentUserId, MainWindow mainWindow = null)
        {
            InitializeComponent();
            this.currentUserId = currentUserId;
            this.mainWindow = mainWindow;

            FavoriteTracks = new ObservableCollection<FavoriteTrack>();
            FavoriteListView.ItemsSource = FavoriteTracks;

            // Добавляем обработчик двойного клика
            FavoriteListView.MouseDoubleClick += FavoriteListView_MouseDoubleClick;

            LoadFavoriteTracks();
            UpdateStatistics();
        }

        // Новый метод для обработки двойного клика
        private void FavoriteListView_MouseDoubleClick(object sender, System.Windows.Input.MouseButtonEventArgs e)
        {
            if (FavoriteListView.SelectedItem is FavoriteTrack selectedTrack)
            {
                PlaySelectedTrack(selectedTrack);
            }
        }

        // Новый метод для воспроизведения выбранного трека
        private void PlaySelectedTrack(FavoriteTrack track)
        {
            var tracksToPlay = ConvertToDownloadMusicList(FavoriteTracks);
            int trackIndex = FavoriteTracks.IndexOf(track);

            if (trackIndex >= 0)
            {
                PlayTracksRequested?.Invoke(tracksToPlay, trackIndex);
                this.Close();
            }
        }

        private async void LoadFavoriteTracks()
        {
            try
            {
                FavoriteTracks.Clear();

                using (var context = new SQL_server())
                {
                    var favoriteTracks = await context.FavoriteTracks
                        .Where(f => f.UserID == currentUserId)
                        .Include(f => f.Track)
                        .OrderByDescending(f => f.AddedDate)
                        .ToListAsync();

                    int trackNumber = 1;
                    foreach (var favTrack in favoriteTracks)
                    {
                        if (favTrack.Track != null)
                        {
                            // Пытаемся получить продолжительность трека
                            string duration = "0:00";
                            try
                            {
                               if (!string.IsNullOrEmpty(favTrack.Track.FilePath))
                                {
                                    // Простая реализация - можно улучшить
                                    duration = GetDurationFromTrack(favTrack.Track);
                                }
                            }
                            catch
                            {
                                duration = "0:00";
                            }

                            FavoriteTracks.Add(new FavoriteTrack
                            {
                                TrackId = favTrack.TrackID,
                                Number = trackNumber++,
                                Title = favTrack.Track.Title ?? "Неизвестный трек",
                                Artist = favTrack.Track.Artist ?? "Неизвестный исполнитель",
                                Album = favTrack.Track.Album ?? "Неизвестный альбом",
                                Duration = duration,
                                FilePath = favTrack.Track.FilePath,
                                AddedDate = favTrack.AddedDate
                            });
                        }
                    }
                }

                CheckEmptyPlaylist();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки избранных треков: {ex.Message}", "Ошибка",
                              MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        // Вспомогательный метод для получения продолжительности
        private string GetDurationFromTrack(DownloadMusic track)
        {
           return "3:45";
        }

        private void PlayAll_Click(object sender, RoutedEventArgs e)
        {
            if (FavoriteTracks.Any())
            {
                var tracksToPlay = ConvertToDownloadMusicList(FavoriteTracks);
                PlayTracksRequested?.Invoke(tracksToPlay, 0);
                this.Close();
            }
        }

        // Удаляем старый PlayTrack_Click, так как используем двойной клик

        private List<DownloadMusic> ConvertToDownloadMusicList(IEnumerable<FavoriteTrack> favoriteTracks)
        {
            return favoriteTracks.Select(favTrack => new DownloadMusic
            {
                id = favTrack.TrackId,
                Title = favTrack.Title,
                Artist = favTrack.Artist,
                Album = favTrack.Album,
                FilePath = favTrack.FilePath
            }).ToList();
        }

        private async void RemoveFromFavorites_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button button && button.DataContext is FavoriteTrack track)
            {
                try
                {
                    using (var context = new SQL_server())
                    {
                        var favoriteService = new FavoriteTrackService(context, currentUserId);
                        bool removed = await favoriteService.RemoveFromFavoritesAsync(track.TrackId);

                        if (removed)
                        {
                            FavoriteTracks.Remove(track);
                            UpdateTrackNumbers();
                            UpdateStatistics();
                            CheckEmptyPlaylist();

                            MessageBox.Show($"Трек '{track.Title}' удален из избранного",
                                          "Успешно",
                                          MessageBoxButton.OK,
                                          MessageBoxImage.Information);
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка при удалении трека: {ex.Message}", "Ошибка",
                                  MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        private async void ClearAll_Click(object sender, RoutedEventArgs e)
        {
            if (FavoriteTracks.Any())
            {
                var result = MessageBox.Show("Вы уверены, что хотите очистить все избранные треки?",
                                           "Очистка избранного",
                                           MessageBoxButton.YesNo,
                                           MessageBoxImage.Question);

                if (result == MessageBoxResult.Yes)
                {
                    try
                    {
                        using (var context = new SQL_server())
                        {
                            var favoriteService = new FavoriteTrackService(context, currentUserId);
                            bool cleared = await favoriteService.ClearAllFavoritesAsync();

                            if (cleared)
                            {
                                FavoriteTracks.Clear();
                                UpdateStatistics();
                                CheckEmptyPlaylist();

                                MessageBox.Show("Все треки удалены из избранного",
                                              "Успешно",
                                              MessageBoxButton.OK,
                                              MessageBoxImage.Information);
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Ошибка при очистке избранного: {ex.Message}", "Ошибка",
                                      MessageBoxButton.OK, MessageBoxImage.Error);
                    }
                }
            }
        }

        private void UpdateTrackNumbers()
        {
            for (int i = 0; i < FavoriteTracks.Count; i++)
            {
                FavoriteTracks[i].Number = i + 1;
            }
        }

        private void UpdateStatistics()
        {
            TotalTracksText.Text = FavoriteTracks.Count.ToString();
            TotalDurationText.Text = FavoriteTracks.Any() ? $"{FavoriteTracks.Count} треков" : "0 треков";
        }

        private void CheckEmptyPlaylist()
        {
            bool hasTracks = FavoriteTracks.Any();
            EmptyPlaylistMessage.Visibility = hasTracks ? Visibility.Collapsed : Visibility.Visible;
            FavoriteListView.Visibility = hasTracks ? Visibility.Visible : Visibility.Collapsed;
        }

        public void RefreshFavoriteTracks()
        {
            LoadFavoriteTracks();
        }

        protected override void OnActivated(EventArgs e)
        {
            base.OnActivated(e);
            LoadFavoriteTracks();
        }
    }
}