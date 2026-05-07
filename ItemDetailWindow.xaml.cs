using System.Windows;
using System.Windows.Controls;

namespace kayipbulma
{
    public partial class ItemDetailWindow : Window
    {
        public ItemDetailWindow()
        {
            InitializeComponent();
        }

        // MainWindow'dan gelen Ilan bilgisini alanlara doldurur
        public void VerileriDoldur(Ilan ilan)
        {
            if (this.FindName("txtBaslik") is TextBlock tBaslik) tBaslik.Text = ilan.Baslik;
            if (this.FindName("txtDetay") is TextBlock tDetay) tDetay.Text = ilan.Detay;
            if (this.FindName("txtAciklama") is TextBlock tAciklama) tAciklama.Text = ilan.Aciklama;
            if (this.FindName("txtTeslimNoktasi") is TextBlock tNokta) tNokta.Text = ilan.TeslimNoktasi;
            if (this.FindName("txtIletisim") is TextBlock tIletisim) tIletisim.Text = ilan.Iletisim;
        }

        // Görselde hata veren btnAksiyon_Click metodu
        private void btnAksiyon_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("İlan sahibiyle iletişime geçiliyor...", "Bilgi");
        }

        private void btnKapat_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }
    }
}