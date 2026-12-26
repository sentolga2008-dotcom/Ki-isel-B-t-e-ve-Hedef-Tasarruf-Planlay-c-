// ===== 2. ÜYE: Ana menü =====
using System; // Console, Array gibi hazır sınıfları kullanmamızı sağlar
namespace ButcePlanlayici // Projenin isim uzayı
{
    class Program // Programın başladığı sınıf
    {
        static void Main(string[] args) // Programın başlangıç metodu | Demo: metot 1 kez çağrıldı
        {
            int secim; // Menü seçimini tutar (yerel değişken) | Demo: 1 kez
            int n = KayitIslemleri.TamSayiAl("Başlangıçta kaç kayıt gireceksiniz (1-50): ", 1, 50); // Kayıt sayısını kullanıcıdan alır | Demo: 1 kez
            for (int i = 1; i <= n; i++) // i: 1'den n'e kadar | Demo: döngü 1 kez başladı, koşul 4 kez kontrol edildi, gövde 3 tur döndü
            {
                Console.WriteLine($"--- {i}. kayıt ---"); // Tur adım 1: sıra numarasını yazar | Demo: 3 kez
                KayitIslemleri.KayitEkle(); // Tur adım 2: kaydı kullanıcıdan alır | Demo: 3 kez
            }
            do // Menü döngüsü: en az 1 kez çalışır | Demo: 1 kez
            {
                Console.WriteLine("\n1-Ekle 2-Listele 3-Ay Filtre 4-Ara 5-Kategori Raporu 6-Tasarruf 0-Çıkış"); // Tur adım 1: menüyü yazar | Demo: 7 kez
                secim = KayitIslemleri.TamSayiAl("Seçiminiz: ", 0, 6); // Tur adım 2: 0-6 arası seçim alır | Demo: 7 kez
                switch (secim) // Tur adım 3: seçime göre dallanır | Demo: 7 kez
                {
                    case 1: KayitIslemleri.KayitEkle(); break; // Yeni kayıt ekler | Demo: 1 kez
                    case 2: KayitIslemleri.Listele(); break; // Tüm kayıtları listeler | Demo: 1 kez
                    case 3: Analiz.AyaGoreFiltrele(); break; // Seçilen ayın giderlerini gösterir | Demo: 1 kez
                    case 4: KayitIslemleri.Ara(); break; // Kelime ile arama yapar | Demo: 1 kez
                    case 5: Analiz.KategoriRaporu(); break; // Kategori toplamlarını sıralar | Demo: 1 kez
                    case 6: Analiz.TasarrufSimulasyonu(); break; // Özyinelemeli birikim hesabı | Demo: 1 kez
                }
            }
            while (secim != 0); // Tur adım 4: 0 girilene kadar tekrar eder | Demo: 7 kez kontrol
        }
    }
}
