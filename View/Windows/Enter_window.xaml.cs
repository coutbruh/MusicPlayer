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
using System.Windows.Shapes;

namespace Proect_Numbero_1.View.Windows
{
    /// <summary>
    /// Логика взаимодействия для registr_window.xaml
    /// </summary>
    public partial class Enter_window : Window
    {
        public int userid1;
        public Enter_window()
        {
            InitializeComponent();

        }

        private void bt_JoinApp_Click(object sender, RoutedEventArgs e)
        {
            string passdata = pass_join.Password; // Password уже string, ToString() не нужен
            string namedata = name_join.Text;


            if (string.IsNullOrWhiteSpace(namedata) || string.IsNullOrWhiteSpace(passdata))
            {
                MessageBox.Show("Заполните пустое поле");
                return; // Выходим из метода, не обращаемся к БД
            }

            using (var db = new SQL_server())
            {
                var User = db.Users.FirstOrDefault(b => b.name == namedata && b.password == passdata);

                if (User != null)
                {
                    MainWindow mainWindow = new MainWindow(User.id);
                    mainWindow.Show();
                    this.Close();
                }
                else
                {
                    MessageBox.Show("Неправильный логин или пароль");
                }
            }

            //}

        }

        private void bt_registr_Click(object sender, RoutedEventArgs e)
        {
            RegWindow mainWindow = new RegWindow();
            mainWindow.Show();
            this.Close();
        }


        private void SureLogOutControl2_RequestClose(object sender, EventArgs e)
        {

        }



        private void id_join_TextChanged(object sender, TextChangedEventArgs e)
        {

        }

        private void forgotten_Click(object sender, RoutedEventArgs e)
        {
            using (var db = new SQL_server())
            {
                var User = db.Users.FirstOrDefault();

                if (User != null)
                {
                    ResetPass ResWindow = new ResetPass(User.id);
                    ResWindow.Show();
                    this.Close();


                }
                else { MessageBox.Show("Отстствует User как таковой"); }
            }
        }
    }
}
