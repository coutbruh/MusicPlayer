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

namespace Proect_Numbero_1
{
    /// <summary>
    /// Логика взаимодействия для HomePage.xaml
    /// </summary>
    public partial class HomePage : UserControl
    {
        public static MainWindow mainwin;

        public static void Initialize(MainWindow window)
        {
            mainwin = window;
        }

        public HomePage()
        {
            InitializeComponent();
            UpdatePlayButtonText();
        }

        private void name_join_TextChanged(object sender, TextChangedEventArgs e)
        {
            // Логика поиска
        }

        private void textsearchHP_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            //if (textsearchHP.Text == "Search tracks, artists, albums...")
            //{
            //    textsearchHP.Text = "";
            //}
        }

        private MediaElement MediaElementRef;

        public void SetMediaElement(MediaElement mediaElement)
        {
            MediaElementRef = mediaElement;
        }

        public void PlayMedia(int index)
        {
            if (mainwin == null || mainwin.trackList == null || mainwin.trackList.Count == 0) return;
            if (index < 0 || index >= mainwin.trackList.Count) return;

            var track = mainwin.trackList[index];

            if (!File.Exists(track.FilePath))
            {
                MessageBox.Show($"Файл не найден: {track.FilePath}");
                return;
            }

            if (track != null && !string.IsNullOrEmpty(track.FilePath))
            {
                try
                {
                    mainwin.mediaPlayer.Source = new Uri(track.FilePath, UriKind.Absolute);
                    mainwin.PlayMediaEll();
                }
                catch (UriFormatException)
                {
                    MessageBox.Show($"Некорректный путь: {track.FilePath}");
                }
            }
        }

        private void UpdatePlayButtonText()
        {
            if (mainwin?.mediaPlayer != null)
            {
                if (mainwin.mediaPlayer.Source != null && mainwin.mediaPlayer.Clock != null)
                {
                    textPlayPause.Text = "⏸";
                }
                else
                {
                    textPlayPause.Text = "▶";
                }
            }
        }

        private void bt_play_Click(object sender, RoutedEventArgs e)
        {
            if (mainwin == null) return;

            if (textPlayPause.Text == "▶")
            {
                if (mainwin.trackList == null || mainwin.trackList.Count == 0)
                {
                    using (var music = new SQL_server())
                    {
                        mainwin.trackList = music.DownloadsMusic.ToList();
                    }
                }

                textPlayPause.Text = "⏸";
                if (mainwin.St != null)
                    mainwin.St.Content = "⏸";

                PlayMedia(mainwin.currentIndex);
            }
            else if (textPlayPause.Text == "⏸")
            {
                mainwin.mediaPlayer.Pause();
                textPlayPause.Text = "▶";
                if (mainwin.St != null)
                    mainwin.St.Content = "▶";
            }
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            if (mainwin == null) return;

            if (mainwin.trackList == null || mainwin.trackList.Count == 0)
            {
                using (var music = new SQL_server())
                {
                    mainwin.trackList = music.DownloadsMusic.ToList();
                }
            }

            if (mainwin.trackList.Count > 0)
            {
                Random rnd = new Random();
                mainwin.currentIndex = rnd.Next(0, mainwin.trackList.Count);
                PlayMedia(mainwin.currentIndex);
                textPlayPause.Text = "⏸";

                ShowNotification("Случайный трек", "Воспроизводится случайный плейлист");
            }
        }
        private void Button_Click_1(object sender, RoutedEventArgs e)
        {
            if (mainwin == null) return;

           int userId = mainwin.CurrentUserId;

      
            var favoritesWindow = new bestie(userId, mainwin); // передаем mainwin как второй параметр

            favoritesWindow.PlayTracksRequested += (tracks, startIndex) =>
            {
                mainwin.PlayTracks(tracks, startIndex);
            };

            favoritesWindow.Owner = Application.Current.MainWindow;
            favoritesWindow.Show();
        }

        private void ShowNotification(string title, string message)
        {
            MessageBox.Show(message, title, MessageBoxButton.OK, MessageBoxImage.Information);
        }

        public void UpdatePlaybackState(bool isPlaying)
        {
            if (isPlaying)
            {
                textPlayPause.Text = "⏸";
                play_border.Background = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#ff6b6b"));
            }
            else
            {
                textPlayPause.Text = "▶";
                play_border.Background = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#ff6b6b"));
            }
        }

        public void SetTrack(int index)
        {
            if (mainwin != null && mainwin.trackList != null && index >= 0 && index < mainwin.trackList.Count)
            {
                mainwin.currentIndex = index;
                PlayMedia(index);
                UpdatePlaybackState(true);
            }
        }

        private void ViewAllTracks_Click(object sender, RoutedEventArgs e)
        {
            ShowNotification("Все треки", "Открытие полного списка треков");
        }

        private void Button_Click_2(object sender, RoutedEventArgs e)
        {
            //SearchControl searchControl = new SearchControl();
            //if (contentHP != null)
            //contentHP.Content = searchControl;
        }
    }
}