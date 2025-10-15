//string cumle = "Bu bir custom contains methodudur";
//Console.Write("Axtaracaginiz sozu daxil edin: ");
//string soz = Console.ReadLine();
//cumle = cumle.ToLower();
//soz = soz.ToLower();
//bool tapildi = true;
//for (int i = 0; i < cumle.Length; i++)
//{
//    bool tapildi = true;
//    for (int j = 0; j < soz.Length; j++)
//    {
//        if (cumle[i + j] != soz[j])
//        {
//            tapildi = false;
//            break;
//        }

//    }
//    if (tapildi)
//    {
//        Console.WriteLine(true);
//        break;
//    }
//    else
//        Console.WriteLine(false);
//}







string cumle = "Bu bir custom contains methodudur";

Console.Write("Axtaracaginiz sozu daxil edin: ");
string soz = Console.ReadLine();

cumle = cumle.ToLower();
soz = soz.ToLower();

bool tapildi = false;

for (int i = 0; i <= cumle.Length - soz.Length; i++)
{
    tapildi = true; // əvvəlcə fərz edirik ki, tapıldı

    for (int j = 0; j < soz.Length; j++)
    {
        if (cumle[i + j] != soz[j])
        {
            tapildi = false; // uyğun gəlmirsə, deməli bu yerdə tapılmadı
            break;
        }
    }

    if (tapildi)
        break; // bir dəfə tapıldısa, artıq çıxırıq
}

Console.WriteLine(tapildi);
