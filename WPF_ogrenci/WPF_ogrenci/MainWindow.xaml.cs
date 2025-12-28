using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using Microsoft.Data.Sqlite;

namespace WPF_ogrenci
{

    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            VeritabaniHazirla();
            Listele();
        }


        private void VeritabaniHazirla()
        {
            string adres = "Data Source=OgrenciIsleri.db";
            using (SqliteConnection baglanti = new SqliteConnection(adres))
            {
                baglanti.Open();
                string sql = "CREATE TABLE IF NOT EXISTS Ogrenciler (Id INTEGER PRIMARY KEY AUTOINCREMENT, Numara TEXT, Ad TEXT, Soyad TEXT)";
                using (SqliteCommand komut = new SqliteCommand(sql, baglanti))
                {
                    komut.ExecuteNonQuery();
                }
            }
        }

        private void btnKaydet_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtAd.Text) || string.IsNullOrWhiteSpace(txtNo.Text) || string.IsNullOrWhiteSpace(txtSoyad.Text))
            {
                MessageBox.Show("Lütfen tüm alanaları doldurun!");
                return;
            }
            string adres = "Data Source=OgrenciIsleri.db";

            using (SqliteConnection baglanti = new SqliteConnection(adres))
            {
                baglanti.Open();

                string tabloSql = "CREATE TABLE IF NOT EXISTS Ogrenciler (Id INTEGER PRIMARY KEY AUTOINCREMENT, Numara TEXT, Ad TEXT, Soyad TEXT)";
                using (SqliteCommand tabloKomut = new SqliteCommand(tabloSql, baglanti))
                {
                    tabloKomut.ExecuteNonQuery();
                }

                string ekleSql = "INSERT INTO Ogrenciler (Numara, Ad, Soyad) VALUES (@no, @isim, @soyisim)";
                using (SqliteCommand komut = new SqliteCommand(ekleSql, baglanti))
                {
                    komut.Parameters.AddWithValue("@no", txtNo.Text);
                    komut.Parameters.AddWithValue("@isim", txtAd.Text);
                    komut.Parameters.AddWithValue("@soyisim", txtSoyad.Text);

                    komut.ExecuteNonQuery();
                }
            }

            MessageBox.Show("Kayıt Başarılı! 💾");
            txtNo.Clear();
            txtAd.Clear();
            txtSoyad.Clear();
            Listele();
        }
        private void Listele(string aranan = "" )
        {
            List<Ogrenci> ogrencilerListesi = new List<Ogrenci>();
            string adres = "Data Source=OgrenciIsleri.db";
            using (SqliteConnection baglanti = new SqliteConnection(adres))
            {
                baglanti.Open();
                string sql;
                if (string.IsNullOrEmpty(aranan)) { sql = "SELECT * FROM Ogrenciler"; }
                else { sql = "SELECT * FROM Ogrenciler WHERE Ad LIKE @kelime OR  Soyad LIKE @kelime OR Numara LIKE @kelime"; }
                using (SqliteCommand komut = new SqliteCommand(sql, baglanti))
                {
                    if (!string.IsNullOrEmpty(aranan))
                    {
                        komut.Parameters.AddWithValue("@kelime", "%" + aranan + "%");
                    }
                    using (SqliteDataReader okuyucu = komut.ExecuteReader())
                    {
                        while (okuyucu.Read())
                        {
                            Ogrenci ogr = new Ogrenci();
                            ogr.Id = okuyucu.GetInt32(0);
                            ogr.Numara = okuyucu.GetString(1);
                            ogr.Ad = okuyucu.GetString(2);
                            ogr.Soyad = okuyucu.GetString(3);
                            ogrencilerListesi.Add(ogr);
                        }
                    }
                }
            }
            dgOgrenci.ItemsSource = ogrencilerListesi;
            lblToplam.Text="Toplam Öğrenci :"+ ogrencilerListesi.Count.ToString();
        }

        private void btnSil_Click(object sender, RoutedEventArgs e)
        {
            if (lblId.Text == "")
            {
                MessageBox.Show("Lütfen Silinecek Öğrenciyi Seçiniz");
                return;
            }
            MessageBoxResult cevap = MessageBox.Show("Bu kaydı Silmek istediğinize eminmisiniz?", "Silme Onayı.", MessageBoxButton.YesNo, MessageBoxImage.Warning);
            if (cevap == MessageBoxResult.Yes)
            {
                string adres = "Data source=OgrenciIsleri.db";
                using (SqliteConnection baglanti = new SqliteConnection(adres))
                {
                    baglanti.Open();
                    string sql = "DELETE FROM Ogrenciler WHERE Id=@id";
                    using (SqliteCommand komut = new SqliteCommand(sql, baglanti))
                    {
                        komut.Parameters.AddWithValue("@id", int.Parse(lblId.Text));
                        komut.ExecuteNonQuery();
                    }
                }
                MessageBox.Show("Kayıt Silindi!");
                Listele();
                KutularıTemizle();

            }
        }
        private void KutularıTemizle()
        {
            txtAd.Clear();
            txtNo.Clear();
            txtSoyad.Clear();
            lblId.Text = "";
        }

        private void dgOgrenci_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (dgOgrenci.SelectedItem is Ogrenci secilenOgrenci)
            {
                txtNo.Text = secilenOgrenci.Numara;
                txtAd.Text = secilenOgrenci.Ad;
                txtSoyad.Text = secilenOgrenci.Soyad;
                lblId.Text = secilenOgrenci.Id.ToString();
            }

        }

        private void btnGuncelle_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtAd.Text) || string.IsNullOrWhiteSpace(txtNo.Text) || string.IsNullOrWhiteSpace(txtSoyad.Text))
            {
                MessageBox.Show("Lütfen tüm alanaları doldurun!");
                return;
            }
            if (lblId.Text == "")
            {
                MessageBox.Show("Lütfen Bir Öğrenci Seçiniz");
                return;
            }
            string adres = "DATA Source=OgrenciIsleri.db";
            using (SqliteConnection baglanti = new SqliteConnection(adres))
            {
                baglanti.Open();
                string sql = "UPDATE Ogrenciler SET Numara=@no, Ad=@isim, Soyad=@soyisim WHERE Id=@id";
                using (SqliteCommand komut = new SqliteCommand(sql, baglanti))
                {
                    komut.Parameters.AddWithValue("@no", txtNo.Text);
                    komut.Parameters.AddWithValue("@isim", txtAd.Text);
                    komut.Parameters.AddWithValue("@soyisim", txtSoyad.Text);
                    komut.Parameters.AddWithValue("@id", int.Parse(lblId.Text));
                    komut.ExecuteNonQuery();

                }
            }
            MessageBox.Show("Kayıt Başarıyla GÜncelledi!");
            Listele();
            KutularıTemizle();
        }

        private void txtAra_TextChanged(object sender, TextChangedEventArgs e)
        {
            Listele(txtAra.Text);
        }
        private void VeriTabaniHazirla()
        {
            string adres = "Data source= OgrenciIsleri.db";
            using (SqliteConnection baglanti =new SqliteConnection(adres))
            {
                baglanti.Open();
                string sqlOgrenci = "CREATE TABLE IF NOT EXISTS Ogrenciler (Id INTEGER PRİMARY KEY AUTOINCREMENT, Numara TEXT , Ad TEXT , Soyad TEXT  )";
                using (SqliteCommand komut = new SqliteCommand(sqlOgrenci, baglanti))
                {
                    komut.ExecuteNonQuery();
                }
                string sqlNotlar= @"CREATE TABLE IF NOT EXISTS DersNotlari (
                                Id INTEGER PRIMARY KEY AUTOINCREMENT, 
                                OgrenciId INTEGER, 
                                DersAdi TEXT, 
                                Vize INTEGER, 
                                Final INTEGER,
                                FOREIGN KEY(OgrenciId) REFERENCES Ogrenciler(Id) ON DELETE CASCADE)";
                using (SqliteCommand komut =new SqliteCommand(sqlNotlar, baglanti)) {  komut.ExecuteNonQuery(); }
            } 
        }

        private void btnNotGir_Click(object sender, RoutedEventArgs e)
        {
            if (lblId.Text=="")
            {
                MessageBox.Show("LÜtfen Bir Öğreci seçiniz");
                return;
            }
            int secilenId =int.Parse(lblId.Text);
            string adSoyad =txtAd+" "+txtSoyad;
            NotEkleWindow pencere = new NotEkleWindow(secilenId, adSoyad);
            pencere.ShowDialog();
        }

        private void btnTumNotlar_Click(object sender, RoutedEventArgs e)
        {
            NotListesiWindow pencere = new NotListesiWindow();
            string adres = "Data Source= OgrenciIsleri.db ";
            System.Data.DataTable tablo = new System.Data.DataTable();
            using (SqliteConnection bagalanti = new SqliteConnection(adres))
            {
                bagalanti.Open();
                string sql = @"
            SELECT 
                Ogrenciler.Numara,
                Ogrenciler.Ad, 
                Ogrenciler.Soyad, 
                DersNotlari.DersAdi, 
                DersNotlari.Vize, 
                DersNotlari.Final 
            FROM DersNotlari 
            INNER JOIN Ogrenciler ON DersNotlari.OgrenciId = Ogrenciler.Id";
                using (SqliteCommand komut = new SqliteCommand(sql, bagalanti)) { 
                    using(SqliteDataReader okuyucu= komut.ExecuteReader())
                    {
                        tablo.Load(okuyucu);
                    }
                        }
            }
            pencere.ListeyiDoldur(tablo);
            pencere.Show();
        }
    }
    public class Ogrenci
    {
        public int Id { get; set; }
        public string Numara { get; set; }
        public string Ad { get; set; }
        public string Soyad { get; set; }
    }
}