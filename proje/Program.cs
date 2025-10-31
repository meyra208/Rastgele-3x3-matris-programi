using System;

namespace proje
{
    class Program
    {
        static void Main(string[] args)
        {
            int satirSayisi = 3;
            int sutunSayisi = 3;
            int toplamEleman = satirSayisi * sutunSayisi;

            int[] girilenSayilar = new int[toplamEleman];
            int[,] matris = new int[satirSayisi, sutunSayisi];
            Random rastgele = new Random();

            Console.WriteLine("9 tane sayi giriniz (her biri 50 ile 100 arasinda ve benzersiz olmali):");

            for (int i = 0; i < toplamEleman; i++)
            {
                int sayi;
                bool gecerli = false;
                int hataliDeneme = 0;

                while (!gecerli)
                {
                    Console.Write($"[{i + 1}]. sayiyi girin: ");
                    string giris = Console.ReadLine()!;

                    if (int.TryParse(giris, out sayi))
                    {
                        if (sayi < 50 || sayi > 100)
                        {
                            Console.WriteLine("50 ile 100 arasinda bir sayi girin");
                            hataliDeneme++;
                        }
                        else if (Array.Exists(girilenSayilar, x => x == sayi))
                        {
                            Console.WriteLine("Bu sayiyi zaten girdiniz farkli bir sayi girin");
                            hataliDeneme++;
                        }
                        else
                        {
                            girilenSayilar[i] = sayi;
                            gecerli = true;
                            hataliDeneme = 0;
                        }
                    }
                    else
                    {
                        Console.WriteLine("bir tamsayi girmelisin");
                        hataliDeneme++;
                    }

                
                    if (hataliDeneme >= 2)
                    {
                        Console.WriteLine("{2 hatali giriş yaptiniz.)}\n");
                        hataliDeneme = 0; 
                    }
                }
            }

            
            for (int i = toplamEleman - 1; i > 0; i--)
            {
                int j = rastgele.Next(0, i + 1);
                int araba = girilenSayilar[i];
                girilenSayilar[i] = girilenSayilar[j];
                girilenSayilar[j] = araba;
            }

            
            int index = 0;
            for (int i = 0; i < satirSayisi; i++)
            {
                for (int j = 0; j < sutunSayisi; j++)
                {
                    matris[i, j] = girilenSayilar[index++];
                }
            }

            
            Console.WriteLine("\n Rastgele yerleştirilmiş 3x3 matris:\n");
            for (int i = 0; i < satirSayisi; i++)
            {
                for (int j = 0; j < sutunSayisi; j++)
                {
                    Console.Write(matris[i, j] + "\t");
                }
                Console.WriteLine();
            }
        }
    }
}
