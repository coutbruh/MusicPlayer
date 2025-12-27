using Microsoft.EntityFrameworkCore.Query;
using Microsoft.IdentityModel.Tokens;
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
 
    public partial class RegWindow : Window
    {
        
        public RegWindow()
        {
            InitializeComponent();

        }
     
        private void bt_Regg_Click(object sender, RoutedEventArgs e)
        {
            string newname = name_join.Text;
            string newpass = pass_join.Password;
            string newsecretword=secrword_join.Password;
            if (name_join.Text.IsNullOrEmpty() || pass_join.Password.IsNullOrEmpty() || secrword_join.Password.IsNullOrEmpty())
            {
                MessageBox.Show("Одно из полей незаполенно , заполните все поля");
            }  
          ;
            using (var db = new SQL_server()) 
            {
                var newUser = new User
                {
               
                    name = newname,
                    password = newpass, 
                    secret_word = newsecretword

                };
                db.Users.Add(newUser);
                db.SaveChanges();
                MessageBox.Show("New user create");
                RegWindow nreg= new RegWindow();
                nreg.Show();
                this.Close();
            }
         
        }

        private void bt_exit_Click(object sender, RoutedEventArgs e)
        {
            Enter_window enter_Window = new Enter_window();
            enter_Window.Show();
            this.Close();
            
        }
        public void Name_create_TextChanged(object sender, TextChangedEventArgs e)
        {
            
        }
    
    }
}
