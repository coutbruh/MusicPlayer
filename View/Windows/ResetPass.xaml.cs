using Microsoft.Data.SqlClient;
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
    /// <summary>
    /// Логика взаимодействия для ResetPass.xaml
    /// </summary>
    public partial class ResetPass : Window
    {
        public int idforRes;
        public ResetPass(int userIDforRe)
        {idforRes = userIDforRe;
            InitializeComponent();
        }

        private void bt_respas_exit_Click(object sender, RoutedEventArgs e)
        {
            MainWindow main = new MainWindow(idforRes);
            main.Show();
            this.Close();

        }

        private void bt_respas_Regg_Click(object sender, RoutedEventArgs e)
        {


            string str = name_respas_join.Text;
            int currentUserId = Convert.ToInt32(str);

            string passwordU = pass_respas_join.Password;

            string secrW = secrword_respas_join.Password;
            
            string newpass = pass_join_Копировать.Password;
            
            //string str= name_respas_join.Text;
            
         

            using (var db = new SQL_server())
            {
                var user = db.Users.FirstOrDefault(b => b.id == currentUserId && b.password == passwordU && b.secret_word == secrW);

                    if (string.IsNullOrWhiteSpace(newpass))
                {
                    MessageBox.Show("Пожалуйста, введите пароль.");
                    return;
                }
    
                if (secrword_respas_join.Password == secrW)
                {
                    // Обновляем пароль в базе данных
                       if (user != null)
                        {
                            // Проверка секретного слова
                            if (secrword_respas_join.Password == secrW)
                            {
                                user.password = newpass;
                             
                                db.SaveChanges();
                            
                                MessageBox.Show("Пароль успешно изменен.");
                                MainWindow mainWindow = new MainWindow();
                                mainWindow.Close();
                                Enter_window enter_Window = new Enter_window();
                                enter_Window.Show();
                                this.Close();
                        }
                            else
                            {
                                MessageBox.Show("Некорректное секретное слово.");
                            }
                        }
                        else { MessageBox.Show(secrW); }
                    }
                }
          
        }

        private void name_respas_join_TextChanged(object sender, TextChangedEventArgs e)
        {

        }
    }
}
