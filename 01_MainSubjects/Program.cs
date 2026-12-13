using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace _01_MainSubjects
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Klavyeden String Girişleri
            //Console.WriteLine("**** CSharp Hava Yolları Yolcu Bilgisi****");
            //Console.WriteLine("");

            //string passengerName, passengerSurname, passengerDistrict, passengerCity,
            //    passengerAge, passengerIdentityNumber;

            //Console.Write("Yolcu Adı: ");
            //passengerName = Console.ReadLine();

            //Console.Write("Yolcu Soyadı:");
            //passengerSurname = Console.ReadLine();

            //Console.Write("İlçe Bilgisi: ");
            //passengerDistrict = Console.ReadLine();

            //// bu şekilde bütün verileri alabilirsin.

            //Console.WriteLine("");

            //Console.WriteLine("-----------------");
            //Console.WriteLine("Yolcu Adı Soyadı: " + passengerName + " " + passengerSurname);

            //Console.Read();


            #endregion

            #region Klavyeden Int Değişkenleri Girişleri ve Dönüşümler

            //int shoePrice, computerPrice, chairPrice, tvPrice;
            //shoePrice = 1000;
            //computerPrice = 20000;
            //chairPrice = 5000;
            //tvPrice = 12000;

            //int shoesCount, computerCount, chairCount, tvCount;

            //Console.Write("Lütfen Aldığınız Ayakkabı Sayısını Giriniz:");
            //shoesCount = int.Parse(Console.ReadLine());

            //Console.Write("Lütfen Aldığınız Bilgisayar Sayısını Giriniz:");
            //computerCount = int.Parse(Console.ReadLine());

            //Console.Write("Lütfen Aldığınız Sandalye Sayısını Giriniz:");
            //chairCount = int.Parse(Console.ReadLine());

            //Console.Write("Lütfen Aldığınız Tv Sayısını Giriniz:");
            //tvCount = int.Parse(Console.ReadLine());

            //int totalPrice = shoesCount * shoePrice + computerCount * computerPrice + chairCount * chairPrice +
            //    tvCount * tvPrice;

            //Console.WriteLine("");
            //Console.WriteLine("Toplam Ödemeniz Gereken Tutar: " + totalPrice + " TL");

            //DOUBLE DEĞİŞKENLERİ DE AYNI ŞEKİLDE double.Parse(Console.ReadLine()); ile kullanılır!!!
            #endregion

            #region If Else

            //string k_Adi, k_Sifre;
            //Console.Write("Lütfen Kullanıcı Adını Giriniz: ");
            //k_Adi = Console.ReadLine();

            //if (k_Adi=="ekirlomante")
            //{
            //    Console.Write("Şifrenizi Giriniz: ");
            //    k_Sifre = Console.ReadLine();
            //    if (k_Sifre=="159753")
            //    {
            //        Console.WriteLine("Sisteme Girişiniz Onaylanmıştır.");
            //    }
            //    else
            //    {
            //        Console.WriteLine("Şifre Yanlış!");
            //    }
            //}

            //else
            //{
            //    Console.WriteLine("Kullanıcı Adını Bulunamadı!");
            //}


            #endregion

            #region Switch Case

            //double num1, num2, result;
            //char symbol;

            //Console.Write("İşlem Yapmak İstediğiniz 1. Sayıyı Giriniz: ");
            //num1 = double.Parse(Console.ReadLine());

            //Console.Write("İşlem Yapmak İstediğiniz 2. Sayıyı Giriniz: ");
            //num2 = double.Parse(Console.ReadLine());

            //Console.Write("Yapmak İstediğiniz İşlemi Giriniz: ");
            //symbol = char.Parse(Console.ReadLine());

            //switch (symbol)
            //{
            //    case '+':
            //        result = num1 + num2; 
            //        Console.Write("Sonuç: " + result);
            //        break;
            //    case '-':
            //        result = num1 - num2;
            //        Console.Write("Sonuç: " + result);
            //        break;
            //    case '*':
            //        result = num1 * num2;
            //        Console.Write("Sonuç: " + result);
            //        break;
            //    case '/':
            //        result = num1 / num2; 
            //        Console.Write("Sonuç: " + result);
            //        break;

            //}

            #endregion

            #region For Döngüleri Karar Mekanizmasi

            //int x=0;
            //for(int i = 0; i <= 50; i++)
            //{
            //    if (i % 7 == 0)
            //    {
            //        x++;
            //        Console.WriteLine(i);
            //    }
            //}

            //Console.Write("0-50 Arasında 7'ye tam bölünebilen tam sayılar " + x + " tanedir.");

            #endregion

            #region For Döngüsü ile Çoğalan Bakteri Sayısı Hesaplama

            //double bakteriSayisi=1;

            //for(Double i = 1; i <= 24; i++)
            //{
            //    bakteriSayisi *= 2; //Math.Pow(taban,üs); olarak da yazılabiliyor.
            //    Console.WriteLine(i + ". saat sonunda bakteri sayisi: " + bakteriSayisi);
            //}

            #endregion

            #region Sınav Sorusu

            // Klavyeden girilen 3 basamaklı sayının basamakları toplamını hesaplayan kodu yazın.

            //int girilenSayi;
            //int hesaplamaAraci = 100;
            //int hesaplananSayi=0;
            //int x = 0;
            //Console.Write("Hesaplanmasını istediğiniz 3 basamaklı sayıyı yazınız: ");
            //girilenSayi = int.Parse(Console.ReadLine());

            //for(int i = 1; i <= 3; i++)
            //{
            //    x = girilenSayi / hesaplamaAraci;
            //    hesaplananSayi += x;
            //    girilenSayi %= hesaplamaAraci;

            //    Console.WriteLine(i + ". adım sonucunda " + hesaplamaAraci + "'ler basamağındaki rakam: " + x);

            //    hesaplamaAraci /= 10;

            //}

            //Console.Write("Verdiğiniz sayının basamakları toplamı: " + hesaplananSayi);
            #endregion

            #region Sınav Sorusu Çözüm 2

            //Console.Write("Sayıyı Giriniz: ");
            //int number = int.Parse(Console.ReadLine());
            //int ones, tens, hundreds;
            //int sum;

            //ones = number % 10;
            //tens = (number % 100) / 10;
            //hundreds = number / 100;

            //sum = ones + tens + hundreds;

            //Console.WriteLine("100'ler Basamağındaki Rakam: " + hundreds);
            //Console.WriteLine("10'lar Basamağındaki Rakam: " + tens);
            //Console.WriteLine("1'ler Basamağındaki Rakam: " + ones);

            //Console.WriteLine("Girdiğiniz Sayının Basamakları Toplamı= " + sum);
            #endregion

            #region Loops With Stars

            // for(int i = 1; i <= 5; i++) 
            //{
            //   for(int j = 5; j >= i; j--)
            //    {
            //        Console.Write("*");
            //    }
            //    Console.WriteLine();
            //}
            #endregion

            #region Piramit

            //int n = 5;
            //for (int i = 1; i <= n; i++)
            //{
            //    //boşluklar
            //    for (int j = n - i; j > 0; j--)
            //    {
            //        Console.Write(" ");
            //    }
            //    //yıldızlar
            //    for (int k = 1; k <= 2 * i - 1; k++)
            //    {
            //        Console.Write("*");
            //    }
            //    Console.WriteLine();
            //}
            #endregion

            #region Ters Piramit

            //int n = 5;
            //for (int i = n; i >= 1; i--)
            //{
            //    //boşluklar
            //    for (int j = n - i; j > 0; j--)
            //    {
            //        Console.Write(" ");
            //    }
            //    //yıldızlar
            //    for (int k = 1; k <= 2 * i - 1; k++)
            //    {
            //        Console.Write("*");
            //    }
            //    Console.WriteLine();
            //}
            #endregion

            #region Temel Dizi Örnekleri

            //string[] colors = new string[4];
            //colors[0] = "Kırmızı";
            //colors[1] = "Sarı";
            //colors[2] = "Beyaz";
            //colors[3] = "Mavi";

            //Console.Write(colors[2]);

            //Dizideki Tüm Elemanları Listeleme

            //string[] colors = { "Sarı", "Kırmızı", "Beyaz", "Mavi", "Yeşil", "Turuncu", "Pembe" };

            //for(int i = 0; i < colors.Length; i++)
            //{
            //    Console.WriteLine(colors[i]);
            //}

            //

            //int[] numbers = { 4, 85, 96, 74, 125, 635, 488, 520, 7456, 2365, 1120 };

            //for(int i = 0; i < numbers.Length; i++)
            //{
            //    if (numbers[i] % 3 == 0)
            //    {
            //        Console.WriteLine(numbers[i]);
            //    }
            //}


            #endregion

            #region Dizi Problemi (Dizideki En büyük Sayıyı Bulma)

            //int[] numbers = { 65, 15, 6954, 984, 321, 512, 589, 5489, 3574, 9872, 52 };
            //int biggest=0;

            //for(int i = 0; i < numbers.Length; i++)
            //{
            //    if (numbers[i] > biggest)
            //    {
            //        biggest = numbers[i];
            //    }
            //}

            //Console.Write(biggest);

            #endregion

            #region Dizi Elemanlarını Sıralama
            //Küçükten Büyüğe
            //int[] numbers = { 45, 65, 29, 84, 20, 10, 3, 98 };
            //Array.Sort(numbers);
            //for (int i = 0; i < numbers.Length; i++)
            //{
            //    Console.WriteLine(numbers[i]);
            //}

            //Bütün Diziyi Tersten Sıralar
            //int[] numbers = { 45, 65, 29, 84, 20, 10, 3, 98 };
            //Array.Reverse(numbers);
            //for (int i = 0; i < numbers.Length; i++)
            //{
            //    Console.WriteLine(numbers[i]);
            //}


            #endregion

            #region Dizi Metotları

            //istediğimiz öğenin kaçıncı indexte olduğunu gösterir

            //string[] customers = { "ali", "buse", "ayşegül", "merve", "çınar", "kaya" };
            //int index = Array.IndexOf(customers, "merve");
            //Console.Write(index);  

            //MAX-MİN 

            //int[] numbers = { 45, 65, 29, 84, 20, 10, 3, 98 };
            //Console.WriteLine("Dizinin En Büyük Elemanı: " + numbers.Max() + " Dizinin En Küçük Elemanı: " + numbers.Min());

            #endregion

            #region Klavyeden Kullanıcıdan Dizi Elemanları Alma

            //int[]numbers=new int [6];
            //for(int i = 0; i < numbers.Length; i++)
            //{
            //    Console.Write($"Kullanmak istediğiniz {i+1}. sayıyı giriniz: ");  //$ sembolü tırnaklar arasında basit bi şekilde süslü parantez ile parametreli ifade kullanmayı sağlar
            //    numbers[i] = int.Parse(Console.ReadLine());
            //}

            //Console.WriteLine();
            //Console.WriteLine("----------------");


            //for(int j = 0; j < numbers.Length; j++)
            //{
            //    Console.WriteLine($"Girdiğiniz {j+1}. sayı: {numbers[j]}" );
            //} 

            #endregion

            #region Foreach Döngüsü

            //string[] cities = { "milano", "roma", "budapes", "ankara", "istanbul", "varsaw" };
            //foreach(string x in cities)
            //{
            //    Console.WriteLine(x);
            //}

            //int[] numbers = { 45, 9, 6, 321, 741, 2654, 152, 325, 12, 5, 35, 845, 31 };
            //foreach (int number in numbers)
            //{
            //    if (number % 2 == 0)
            //    {
            //        Console.WriteLine(number);
            //    }
            //}

            //int[] numbers = { 45, 9, 6, 321, 741, 2654, 152, 325, 12, 5, 35, 845, 31 };
            //int sum = 0;

            //foreach(int number in numbers)
            //{
            //    sum += number;
            //}

            //Console.Write(sum);

            #endregion

            #region List

            //List<int> numbers = new List<int>()
            //{
            //    1,2,3,4,5,8
            //};

            //foreach(int number in numbers)
            //{
            //    Console.WriteLine(number);
            //}

            // harflerine ayırır.
            //string word = "Ekrem Sözer";
            //foreach(char c in word)
            //{
            //    Console.WriteLine(c);
            //}

            #endregion

            #region Örnek Sınav Sistemi !!!!!!!!!!!!!!
            //Console.Write("***** C# Öğrenci Sınav Sistemi*****");
            //Console.WriteLine();
            //Console.WriteLine();
            //Console.WriteLine();
            //Console.WriteLine();




            ////Sınıftaki öğrenci sayısını kullanıcıdan alma
            //Console.WriteLine("---------------------------");
            //Console.Write("Sınıfınızda Kaç Öğrenci Var?: ");
            //int studentCount = int.Parse(Console.ReadLine());
            //Console.WriteLine("---------------------------");

            ////Öğrenci İsimlerini ve Not Ortalamalarını Saklyacak Diziler
            //string[] studentNames = new string[studentCount];
            //double[] studenExamAvg = new double[studentCount];

            //for (int i = 0; i < studentCount; i++)
            //{
            //    Console.Write($"{i + 1}. öğrencinin ismini giriniz: ");
            //    studentNames[i] = Console.ReadLine();
            //    double totalExamResult = 0;
            //    // her öğrenci için 3 sınav notu alalım
            //    for (int j = 0; j < 3; j++)
            //    {
            //        Console.Write($"{studentNames[i]} adlı öğrencinin {j + 1}. sınav notunu giriniz:");
            //        double value = double.Parse(Console.ReadLine());
            //        totalExamResult += value; //notları topluyoruz.
            //    }
            //    Console.WriteLine();
            //    studenExamAvg[i] = totalExamResult / 3;

            //}
            ////Sınav ortalamaları
            //for (int i = 0; i < studentCount; i++)
            //{
            //    Console.WriteLine("--------------------------------");

            //    Console.WriteLine($"{studentNames[i]} adlı öğrencinin ortalaması: {studenExamAvg[i]}");

            //    //Öğrencilerin ortalaması ve geçip geçmediğini görelim.
            //    if (studenExamAvg[i] >= 50)
            //    {
            //        Console.WriteLine($"{studentNames[i]} adlı öğrenci dersi geçti.");
            //    }
            //    else
            //    {
            //        Console.WriteLine($"{studentNames[i]} adlı öğrenci sınavdan kalmıştır.");
            //    }

            //    Console.WriteLine("--------------------------------");
            //}



            #endregion


            Console.Read();
        }
    }
}
