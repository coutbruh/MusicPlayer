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

namespace Proect_Numbero_1
{
   
    public partial class Rename : Window
    { public int userIdinRename;

        public Rename(int userIDforRe)
        {
            userIdinRename = userIDforRe;
            InitializeComponent();
        }

        private void bt_renam_exit_Click(object sender, RoutedEventArgs e)
        {
            int userId=userIdinRename;
            MainWindow main = new MainWindow(userIdinRename);
            main.Show();
            this.Close();
          
        }

        private void bt_renam_Regg_Click(object sender, RoutedEventArgs e)
        {
            string str = name_renam_join.Text;
            int currentUserId = Convert.ToInt32(str);

            string passwordU = pass_renam_join.Password;

            string secrW = secrword_renam_join.Password;

            string newname = NAME_join_renam.Password;

            //string str= name_respas_join.Text;



            using (var db = new SQL_server())
            {
                var user = db.Users.FirstOrDefault(b => b.id == currentUserId && b.password == passwordU && b.secret_word == secrW);

                if (string.IsNullOrWhiteSpace(passwordU))
                {
                    MessageBox.Show("Пожалуйста, введите пароль.");
                    return;
                }

                if (secrword_renam_join.Password == secrW)
                {
                    // Обновляем пароль в базе данных
                    if (user != null)
                    {
                        Window mainWindow = Application.Current.MainWindow;
                        // Проверка секретного слова
                        if (secrword_renam_join.Password == secrW)
                        {
                            user.name = newname;

                            db.SaveChanges();                        
                            MessageBox.Show("Имя успешно изменено.");
                            Enter_window enter_Window = new Enter_window();
                            enter_Window.Show();
                            this.Close();
                        }
                        else
                        {
                            MessageBox.Show("Некорректное секретное слово.");
                        }
                    }
                    else { MessageBox.Show("Пупуппуууупупупупу"); }
                }
            }
        }

        private void name_renam_join_TextChanged(object sender, TextChangedEventArgs e)
        {

        }
    }
}
