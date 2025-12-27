using Microsoft.Identity.Client;
using Proect_Numbero_1.Server;
using Proect_Numbero_1.View.Windows;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace Proect_Numbero_1
{
    /// <summary>
    /// Логика взаимодействия для UserPage.xaml
    /// </summary>
    public partial class UserPage : UserControl
    {
        public event EventHandler RequestClose;
        public int userIDforRe;

        public UserPage(int userID)
        {
            userIDforRe = userID;
            InitializeComponent();
            using (var contentBD = new SQL_server())
            {

                var username = contentBD.Users.FirstOrDefault(u => u.id == userID);
                if (username != null)
                {
                    UserNameText.Text = username.name;

                    // Получаем общее количество пользователей (последний ID)
                    int lastIdreg = contentBD.Users.Max(u => u.id);
                    string lastIdR = Convert.ToString(lastIdreg);
                    users_onSite.Text = lastIdR;

                    // Получаем общее количество треков
                    int tracksCount = contentBD.DownloadsMusic.Count();
                    tracks_countTextBlock.Text = tracksCount.ToString();

                    // Получаем количество избранных треков ДЛЯ ТЕКУЩЕГО ПОЛЬЗОВАТЕЛЯ
                    int favoriteCount = contentBD.FavoriteTracks.Count(f => f.UserID == userID);
                    favor_TB.Text = favoriteCount.ToString();
                }
                else
                {
                    UserNameText.Text = "User Undefined";
                    users_onSite.Text = "0";
                    tracks_countTextBlock.Text = "0";
                    favor_TB.Text = "0";
                }
            }
        }


        private void bt_logout_Click(object sender, RoutedEventArgs e)
        {
            MyPopup.IsOpen = true;

        }


        private void SureLogOutControl_RequestClose(object sender, EventArgs e)
        {
            MyPopup.IsOpen = false;
        }



        private void bt_Rename_Click(object sender, RoutedEventArgs e)
        {
            Rename re = new Rename(userIDforRe);

            re.Show();
            RequestClose?.Invoke(this, EventArgs.Empty);     

            Window currentWindow = Window.GetWindow(this);
            if (currentWindow != null)
            {
                currentWindow.Close();
             
            }
      

        }
       
        private void bt_resetpass_Click(object sender, RoutedEventArgs e)
        { 
            ResetPass resetPass = new ResetPass(userIDforRe);
            resetPass.Show();
           
          


            Window currentWindow = Window.GetWindow(this);
            if (currentWindow != null)
            {
                currentWindow.Close();
            }
        }

        private void bt_theme_Click(object sender, RoutedEventArgs e)
        {

        }

        private void bt_whiteblack_Click(object sender, RoutedEventArgs e)
        {

        }

        private void textsearchHP3_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            //textsearchHP3.Text = "";
        }

        private void textsearchHP3_TextChanged(object sender, TextChangedEventArgs e)
        {

        }
    }
}
