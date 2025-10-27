using UstaPlatform.Domain;
using UstaPlatform.Pricing;
using UstaPlatform.Infrastructure;
using System;

namespace UstaPlatform.App
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== UstaPlatform Demo ===\n");

            // 1. Repository ve ustalar
            var repo = new InMemoryUstaRepository();
            repo.Add(new Usta { Id = 1, Ad = "Ahmet", Uzmanlik = "Tesisat", Puan = 4.8, Yogunluk = 2 });
            repo.Add(new Usta { Id = 2, Ad = "Mehmet", Uzmanlik = "Elektrik", Puan = 4.3, Yogunluk = 1 });

            // 2. Vatandaş ve talep
            var vatandas = new Vatandas { Id = 1, Ad = "Ayşe", Adres = "Arcadia Mahallesi" };
            var talep = new Talep
            {
                Id = 1,
                VatandasId = vatandas.Id,
                Aciklama = "Acil su kaçağı",
                IstenenTarih = DateOnly.FromDateTime(DateTime.Today.AddDays(1)),
                BasePrice = 100m
            };

            // 3. Usta seçimi (en az yoğun tesisat ustası)
            var usta = repo.GetEnAzYogunUsta("Tesisat");

            // 4. İş emri oluştur
            var isEmri = new WorkOrder
            {
                Id = 1,
                Talep = talep,
                AssignedUsta = usta,
                ScheduledAt = DateTime.Now.AddDays(1),
                RouteStop = new Route { { 1, 1 }, { 2, 2 } }
            };

            // 5. Fiyat motoru kur ve eklentileri yükle
            var pricing = new PricingEngine(new IPricingRule[]
            {
                new WeekendRule(),
                new EmergencyRule()
            });

            pricing.LoadPlugins(AppContext.BaseDirectory + "plugins");
             

            // 6. Fiyat hesapla
            isEmri.Fiyat = pricing.Calculate(isEmri);

            // 7. Çizelgeye ekle
            var schedule = new Schedule();
            schedule.Add(isEmri);

            // 8. Sonuç çıktısı
            Console.WriteLine("=== İş Emri Özeti ===");
            Console.WriteLine($"Vatandaş: {vatandas.Ad}");
            Console.WriteLine($"Usta: {usta.Ad} ({usta.Uzmanlik})");
            Console.WriteLine($"Talep: {talep.Aciklama}");
            Console.WriteLine($"Tarih: {isEmri.ScheduledAt}");
            Console.WriteLine($"Rota: {isEmri.RouteStop}");
            Console.WriteLine($"Toplam Fiyat: {isEmri.Fiyat} TL\n");
        }
    }
}
