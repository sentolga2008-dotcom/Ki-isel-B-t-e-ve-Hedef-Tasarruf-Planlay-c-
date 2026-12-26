// ===== 2. ÜYE: Ay filtresi, kategori raporu, özyinelemeli tasarruf simülasyonu =====
using System; // Console ve Array için
namespace ButcePlanlayici // Projenin isim uzayı
{
    class Analiz // Analiz işlemlerini toplayan sınıf
    {
        public static void AyaGoreFiltrele() // Bir ayın giderlerini listeler | Demo: metot 1 kez çağrıldı
        {
            int ay = KayitIslemleri.TamSayiAl("Ay (1-12): ", 1, 12); // Ayı alır | Demo: 1 kez
            double toplam = 0; // Aylık gider toplamı | Demo: 1 kez
            for (int i = 0; i < KayitIslemleri.adet; i++) // Tüm kayıtları gezer | Demo: döngü 1 kez başladı, koşul 5 kez kontrol edildi, gövde 4 tur döndü
            {
                if (KayitIslemleri.aylar[i] == ay && KayitIslemleri.turler[i] == "Gider") // Tur adım 1: ay ve gider mi? | Demo: 4 kez kontrol
                {
                    Console.WriteLine($"{KayitIslemleri.kategoriler[i]}: {KayitIslemleri.tutarlar[i]:F2} TL"); // Tur adım 2: yazar | Demo: 3 kez
                    toplam += KayitIslemleri.tutarlar[i]; // Tur adım 3: toplama ekler | Demo: 3 kez
                }
            }
            Console.WriteLine($"{ay}. ay toplam gider: {toplam:F2} TL"); // Sonucu yazar | Demo: 1 kez
        }

        public static void KategoriRaporu() // Giderleri kategoriye göre sıralar | Demo: metot 1 kez çağrıldı
        {
            string[] adlar = { "Market", "Kira", "Fatura", "Ulaşım", "Diğer" }; // Gider kategorileri | Demo: 1 kez
            double[] toplamlar = new double[adlar.Length]; // Her kategorinin toplamı | Demo: 1 kez
            for (int k = 0; k < adlar.Length; k++) // Dış döngü: her kategori | Demo: döngü 1 kez başladı, koşul 6 kez kontrol edildi, gövde 5 tur döndü
            {
                for (int i = 0; i < KayitIslemleri.adet; i++) // İç döngü: her kayıt | Demo: döngü 5 kez başladı, koşul 25 kez kontrol edildi, gövde 20 tur döndü
                {
                    if (KayitIslemleri.turler[i] == "Gider" && KayitIslemleri.kategoriler[i] == adlar[k]) // İç tur adım 1: eşleşiyor mu? | Demo: 20 kez kontrol
                    {
                        toplamlar[k] += KayitIslemleri.tutarlar[i]; // İç tur adım 2: ekler | Demo: 3 kez
                    }
                }
            }
            Array.Sort(toplamlar, adlar); // Toplamlara göre küçükten büyüğe sıralar (adlar da taşınır) | Demo: 1 kez
            for (int k = adlar.Length - 1; k >= 0; k--) // Sondan başa: büyükten küçüğe | Demo: döngü 1 kez başladı, koşul 6 kez kontrol edildi, gövde 5 tur döndü
            {
                Console.WriteLine($"{adlar[k]}: {toplamlar[k]:F2} TL"); // Tur adım 1: yazar | Demo: 5 kez
            }
        }

        public static void TasarrufSimulasyonu() // Hedefe kaç ayda ulaşılacağını bulur | Demo: metot 1 kez çağrıldı
        {
            double para = KayitIslemleri.TutarAl("Başlangıç birikimi: ", 0); // Eldeki para | Demo: 1 kez
            double aylik = KayitIslemleri.TutarAl("Aylık tasarruf: ", 0.01); // Her ay eklenen | Demo: 1 kez
            double oran = KayitIslemleri.TutarAl("Aylık getiri (%): ", 0) / 100; // Yüzdeyi orana çevirir | Demo: 1 kez
            double hedef = KayitIslemleri.TutarAl("Hedef tutar: ", 0.01); // Ulaşılmak istenen | Demo: 1 kez
            int ay = HedefeKalanAy(para, aylik, oran, hedef, 0); // Özyinelemeyi başlatır | Demo: 1 kez
            Console.WriteLine(ay < 600 ? $"Hedefe {ay} ayda ulaşılır." : "50 yılda ulaşılamıyor."); // Sonuç | Demo: 1 kez
        }

        static int HedefeKalanAy(double para, double aylik, double oran, double hedef, int ay) // Özyinelemeli bileşik birikim | Demo: metot 8 kez çağrıldı
        {
            if (para >= hedef || ay >= 600) // Durma koşulu: hedef veya 600 ay | Demo: 8 kez kontrol
            {
                return ay; // Geçen ay sayısını döndürür | Demo: 1 kez
            }
            double yeni = para * (1 + oran) + aylik; // Getiri uygular, aylık tasarrufu ekler | Demo: 7 kez
            Console.WriteLine($"{ay + 1}. ay: {yeni:F2} TL"); // Ayın sonucunu yazar | Demo: 7 kez
            return HedefeKalanAy(yeni, aylik, oran, hedef, ay + 1); // Sonraki ay için kendini çağırır | Demo: 7 kez
        }
    }
}
