using Microsoft.Data.Sqlite;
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

namespace WPF_ogrenci
{
    /// <summary>
    /// Interaction logic for NotEkleWindow.xaml
    /// </summary>
    public partial class NotEkleWindow : Window
    {
        int _ogrenciId;
        public NotEkleWindow(int ogrenciId, string adSoyad)
        {

            InitializeComponent();
            _ogrenciId = ogrenciId;
            lblOgrencibilgi.Text = $"Öğrenci: {adSoyad} (ID: {_ogrenciId})";
            this.Owner = Application.Current.MainWindow;
            this.WindowStartupLocation = WindowStartupLocation.CenterOwner;
        }

        private void btnNotKaydet_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtDersAdi.Text) || string.IsNullOrWhiteSpace(txtFinalNotu.Text) || string.IsNullOrWhiteSpace(txtVizeNotu.Text))
            {
                MessageBox.Show("Lütfen tüm alanları doldurunuz.");
                return;
            }
            if (!int.TryParse(txtVizeNotu.Text, out int vizeNotu) || !int.TryParse(txtFinalNotu.Text, out int finalNotu))
            {
                MessageBox.Show("Vize ve Final notları sayısal olamalıdır.");
                return;
            }
            string adres = "Data Source = OgrenciIsleri.db";
            using (SqliteConnection baglanti = new SqliteConnection(adres))
            {
                baglanti.Open();
                string sql = "INSERT INTO DersNotlari (OgrenciId, DersAdi, Vize, Final) VALUES (@ogrid, @ders, @vize, @final)";
                using (SqliteCommand komut = new SqliteCommand(sql, baglanti))
                {
                    komut.Parameters.AddWithValue("@ogrid", _ogrenciId);
                    komut.Parameters.AddWithValue("@ders" , txtDersAdi.Text);
                    komut.Parameters.AddWithValue("@vize" , vizeNotu);
                    komut.Parameters.AddWithValue("@final" , finalNotu);
                    komut.ExecuteNonQuery();
                }

            }
            MessageBox.Show("Not başarıyla kaydedildi", "Başarılı", MessageBoxButton.OK , MessageBoxImage.Information);
            this.Close();
        }
    }
}
