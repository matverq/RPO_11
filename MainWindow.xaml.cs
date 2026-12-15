using System.Windows;

namespace prac11_RPO
{
    public partial class MainWindow : Window
    {
        public MainWindow() => InitializeComponent();

        private void Login_Click(object sender, RoutedEventArgs e)
        {
            if (TxtLogin.Text == "chef" && TxtPass.Password == "taste")
            {
                new ChefWindow().Show();
                Close();
            }
            else if (TxtLogin.Text == "home" && TxtPass.Password == "yum")
            {
                new UserWindow().Show();
                Close();
            }
            else Msg.Text = "Неверный логин или пароль";
        }
    }
}