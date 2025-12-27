using Proect_Numbero_1.View.Windows;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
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
    /// Логика взаимодействия для SureLogOut.xaml
    /// </summary>
    public partial class SureLogOut : UserControl
    {

        public event EventHandler RequestClose;

        public SureLogOut()
        {
            InitializeComponent();
        }

      


        private void bt_Yes_Click(object sender, RoutedEventArgs e)
        { 
            
           
            RequestClose?.Invoke(this, EventArgs.Empty);
            
            Enter_window enter_Window = new Enter_window();
            
            enter_Window.Show();

            Window currentWindow = Window.GetWindow(this);
            if (currentWindow != null)
            {
                currentWindow.Close();
            }

        }

     


        private void bt_No_Click(object sender, RoutedEventArgs e)
        {
            RequestClose?.Invoke(this, EventArgs.Empty);

        }
    }
}
