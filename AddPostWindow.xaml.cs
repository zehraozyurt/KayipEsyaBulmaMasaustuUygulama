using System.Windows;

namespace kayipbulma
{
    public partial class AddPostWindow : Window
    {
        public AddPostWindow()
        {
            InitializeComponent();
        }

        // XAML'deki isimle tam uyumlu (CS1061 hatasını çözer)
        private void UploadPhoto_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("Fotoğraf özelliği yakında aktif edilecek.");
        }

        private void Publish_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtItemName.Text))
            {
                MessageBox.Show("Lütfen eşya adını doldurun.");
                return;
            }
            MessageBox.Show("İlan başarıyla eklendi.");
            this.Close();
        }
    }
}