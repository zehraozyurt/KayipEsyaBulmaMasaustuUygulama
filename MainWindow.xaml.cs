using System.Windows;
using System.Windows.Controls;
using System.Collections.Generic;

namespace kayipbulma
{
    public class Ilan
    {
        public string Baslik { get; set; }
        public string Detay { get; set; }
        public string Aciklama { get; set; }
        public string TeslimNoktasi { get; set; }
        public string Iletisim { get; set; }
    }

    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            IlanlariYukle();
        }

        private void IlanlariYukle()
        {
            List<Ilan> yakinIlanlar = new List<Ilan>
            {
                new Ilan { Baslik = "Mavi Su Matarası", Detay = "Eşya • Çankaya", Aciklama = "Plastik mavi matara, üzerinde stickerlar var.", TeslimNoktasi = "A Blok Güvenlik", Iletisim = "0500 111 22 33" },
                new Ilan { Baslik = "Siyah Şemsiye", Detay = "Eşya • Kızılay", Aciklama = "Katlanabilir küçük siyah şemsiye.", TeslimNoktasi = "Metro İstasyonu Kayıp Eşya", Iletisim = "0500 222 33 44" },
                new Ilan { Baslik = "Bez Çanta", Detay = "Eşya • Bahçelievler", Aciklama = "Beyaz renkli, üzerinde kedi figürü olan bez çanta.", TeslimNoktasi = "Kafe Kütüphane Danışma", Iletisim = "0500 333 44 55" },
                new Ilan { Baslik = "Kırmızı Anahtarlık", Detay = "Eşya • Tunalı", Aciklama = "Metal halkalı, kırmızı deri anahtarlık.", TeslimNoktasi = "Park Güvenlik Kulübesi", Iletisim = "0500 444 55 66" }
            };

            List<Ilan> tumIlanlar = new List<Ilan>
            {
                new Ilan { Baslik = "Gözlük Kılıfı", Detay = "Eşya • Keçiören", Aciklama = "Sert kapaklı, kahverengi gözlük kılıfı.", TeslimNoktasi = "Belediye Danışma", Iletisim = "0555 111 00 00" },
                new Ilan { Baslik = "Hesap Makinesi", Detay = "Elektronik • Cebeci", Aciklama = "Basit okul tipi hesap makinesi.", TeslimNoktasi = "Hukuk Fakültesi Öğrenci İşleri", Iletisim = "0555 222 00 00" },
                new Ilan { Baslik = "Öğrenci Kartı", Detay = "Kart • Dikimevi", Aciklama = "Yolda bulundu, üzerinde isim yazıyor.", TeslimNoktasi = "EGO Gişesi", Iletisim = "0555 333 00 00" },
                new Ilan { Baslik = "Mavi Bere", Detay = "Giyim • Ümitköy", Aciklama = "Örme yün mavi bere.", TeslimNoktasi = "AVM Danışma", Iletisim = "0555 444 00 00" },
                new Ilan { Baslik = "Termos Bardak", Detay = "Eşya • Yenimahalle", Aciklama = "Gri renkli termos bardak.", TeslimNoktasi = "Güvenlik", Iletisim = "0555 555 00 00" },
                new Ilan { Baslik = "USB Bellek", Detay = "Elektronik • Batıkent", Aciklama = "16GB metalik USB bellek.", TeslimNoktasi = "Muhtarlık", Iletisim = "0555 666 00 00" },
                new Ilan { Baslik = "Kalem Kutusu", Detay = "Eşya • Etlik", Aciklama = "Şeffaf, içinde kalemler olan kutu.", TeslimNoktasi = "Lise Danışması", Iletisim = "0555 777 00 00" },
                new Ilan { Baslik = "Yemek Kartı", Detay = "Kart • Eryaman", Aciklama = "Setcard marka yemek kartı.", TeslimNoktasi = "Restoran Kasası", Iletisim = "0555 888 00 00" }
            };

            lstYakinIlanlar.ItemsSource = yakinIlanlar;
            lstTumIlanlar.ItemsSource = tumIlanlar;

            txtYakinSayi.Text = $"{yakinIlanlar.Count} İlan";
            txtTumSayi.Text = $"{tumIlanlar.Count} İlan";
        }

        private void btnIncele_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button btn && btn.DataContext is Ilan secilen)
            {
                ItemDetailWindow detay = new ItemDetailWindow();
                detay.VerileriDoldur(secilen);
                detay.Show();
            }
        }

        private void btnIlanlar_Click(object sender, RoutedEventArgs e)
        {
            TumIlanlarBolumu.BringIntoView();
        }

        private void btnLogin_Click(object sender, RoutedEventArgs e) => new LoginWindow().Show();
        private void btnAddPost_Click(object sender, RoutedEventArgs e) => new AddPostWindow().Show();
    }
}