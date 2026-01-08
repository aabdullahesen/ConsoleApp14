
namespace EvOdevi
    {
        class Program
        {
            static void Main(string[] args)
            {
                try
                {
                    // Kullanıcıdan alt ve üst limitleri alıyoruz
                    Console.Write("Minimum değeri giriniz: ");
                    int min = Convert.ToInt32(Console.ReadLine());

                    Console.Write("Maksimum değeri giriniz: ");
                    int max = Convert.ToInt32(Console.ReadLine());

                    // Maksimum değerin minimumdan küçük olması durumunu kontrol ediyoruz
                    if (min >= max)
                    {
                        Console.WriteLine("Hata: Maksimum değer minimum değerden büyük olmalıdır!");
                        return;
                    }

                    // Sayı üretme metodunu çağırıyoruz
                    int[] sayilar = SayiUret(min, max);

                    // Diziyi yazdırıyoruz
                    Console.WriteLine("\n--- Üretilen Dizi Elemanları ---");
                    DiziYazdir(sayilar);

                    // En büyük ve en küçük değerleri bulup ekrana yazdırıyoruz
                    Console.WriteLine("\n-------------------------------");
                    Console.WriteLine("Dizinin En Büyük Değeri: " + EnBuyukDeger(sayilar));
                    Console.WriteLine("Dizinin En Küçük Değeri: " + EnKucukDeger(sayilar));
                }
                catch (FormatException)
                {
                    Console.WriteLine("Hata: Lütfen sadece sayısal değerler giriniz!");
                }
                catch (Exception ex)
                {
                    Console.WriteLine("Beklenmedik bir hata oluştu: " + ex.Message);
                }

                Console.ReadLine(); // Konsolun hemen kapanmaması için
            }

            // 1. Metot: Rastgele sayı üretip diziye atayan metot
            static int[] SayiUret(int min, int max)
            {
                int[] dizi = new int[10];
                Random rnd = new Random();

                for (int i = 0; i < dizi.Length; i++)
                {
                    dizi[i] = rnd.Next(min, max + 1); // Üst sınır dahil olması için +1
                }
                return dizi;
            }

            // 2. Metot: Diziyi ekrana yazdıran metot
            static void DiziYazdir(int[] dizi)
            {
                foreach (int sayi in dizi)
                {
                    Console.Write(sayi + " ");
                }
                Console.WriteLine();
            }

            // 3. Metot: En büyük değeri bulan metot
            static int EnBuyukDeger(int[] dizi)
            {
                int enBuyuk = dizi[0];
                for (int i = 1; i < dizi.Length; i++)
                {
                    if (dizi[i] > enBuyuk)
                        enBuyuk = dizi[i];
                }
                return enBuyuk;
            }

            // 4. Metot: En küçük değeri bulan metot
            static int EnKucukDeger(int[] dizi)
            {
                int enKucuk = dizi[0];
                for (int i = 1; i < dizi.Length; i++)
                {
                    if (dizi[i] < enKucuk)
                        enKucuk = dizi[i];
                }
                return enKucuk;
            }
        }
    }
