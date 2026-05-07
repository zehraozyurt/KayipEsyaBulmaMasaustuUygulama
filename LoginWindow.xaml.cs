using System;
using System.Windows;

namespace kayipbulma
{
    /// <summary>
    /// Interaction logic for LoginWindow.xaml
    /// </summary>
    public partial class LoginWindow : Window
    {
        private bool isLoginMode = true;

        public LoginWindow()
        {
            InitializeComponent();
        }

        private void Toggle_Click(object sender, RoutedEventArgs e)
        {
            if (isLoginMode)
            {
                // KAYIT OL MODUNA GEÇİŞ
                LoginField.Visibility = Visibility.Collapsed;
                RegisterField.Visibility = Visibility.Visible;

                txtTitle.Text = "Yeni bir hesap oluşturun";
                txtFooter.Text = "Zaten bir hesabınız var mı? ";
                btnToggle.Content = "Giriş Yap";

                isLoginMode = false;
            }
            else
            {
                // GİRİŞ YAP MODUNA GEÇİŞ
                LoginField.Visibility = Visibility.Visible;
                RegisterField.Visibility = Visibility.Collapsed;

                txtTitle.Text = "Hesabınıza giriş yapın";
                txtFooter.Text = "Henüz hesabınız yok mu? ";
                btnToggle.Content = "Kayıt Ol";

                isLoginMode = true;
            }
        }
    }
}