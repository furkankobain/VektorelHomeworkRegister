namespace VektorelOdev1Register
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var users = new string[3]; // 3 farklı kişi kayıt olcak
            var userCount = 0;

            Console.WriteLine("=== Kayıt Sistemine Hoşgeldiniz ===");

            while (userCount < 3)
            {
                Console.Write("Kullanıcı adınızı giriniz: ");
                var username = Console.ReadLine();

                users[userCount] = username;
                userCount++;

                Console.WriteLine(username + " başarıyla kayıt oldu!");
            }
            Console.WriteLine();
            Console.WriteLine();
            Console.WriteLine("--- Matematik Yarışması Başlıyor! ---");

            var rnd = new Random();

            for (var i = 0; i < users.Length; i++)
            {
                var sayi1 = rnd.Next(1, 11); // 1-10 arası sayı
                var sayi2 = rnd.Next(1, 11);
                var sonuc = sayi1 + sayi2;

                Console.WriteLine(users[i] + ", sorunuz geliyor:");
                Console.Write(sayi1 + " + " + sayi2 + " = ? ");

                var cevapStr = Console.ReadLine();
                int cevap = Convert.ToInt32(cevapStr); 

                if (cevap == sonuc) 
                {
                    Console.WriteLine("Doğru! Kampanya kazandınız!");
                }
                else
                {
                    Console.WriteLine("Yanlış! Doğru cevap " + sonuc + " olacaktı.");
                }
            }

            Console.WriteLine("Yarışma sona erdi. Katıldığınız için teşekkürler!");
        }
    }
}
