using System.Reflection;
using UstaPlatform.Domain;
using UstaPlatform.Pricing;

namespace UstaPlatform.Infrastructure
{
    public class PricingEngine : IPricingEngine
    {
        private readonly List<IPricingRule> _kurallar = new();

        public PricingEngine(IEnumerable<IPricingRule> varsayilanKurallar)
        {
            _kurallar.AddRange(varsayilanKurallar);
        }

        public decimal Calculate(WorkOrder order)
        {
            decimal price = order.Talep.BasePrice;
            Console.WriteLine($"\n--- Fiyatlandırma Başladı (Başlangıç: {price} TL) ---");

            foreach (var rule in _kurallar)
            {
                var onceki = price;
                price = rule.Apply(price, order);

                if (price != onceki)
                {
                    decimal fark = price - onceki;
                    string farkStr = fark > 0 ? $"+{fark}" : $"{fark}";
                    Console.WriteLine($"  > {rule.Name} uygulandı ({farkStr} TL değişim)");
                }
            }

            Console.WriteLine($"--- Nihai Fiyat: {price} TL ---\n");
            return price;
        }

        public void LoadPlugins(string folder)
        {
            if (!Directory.Exists(folder)) return;

            var dlls = Directory.GetFiles(folder, "*.dll");
            foreach (var dll in dlls)
            {
                try
                {
                    var asm = Assembly.LoadFrom(dll);
                    var ruleTypes = asm.GetTypes().Where(t => typeof(IPricingRule).IsAssignableFrom(t) && !t.IsInterface);
                    foreach (var type in ruleTypes)
                    {
                        if (Activator.CreateInstance(type) is IPricingRule rule)
                        {
                            _kurallar.Add(rule);
                            Console.WriteLine($"[Eklenti yüklendi] {rule.Name} ({Path.GetFileName(dll)})");
                        }
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"[Hata] {dll}: {ex.Message}");
                }
            }

            if (dlls.Length == 0)
                Console.WriteLine("[Bilgi] Eklenti klasöründe DLL bulunamadı.");
        }
    }
}
