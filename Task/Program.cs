//Tapsiriq 1
using System.Collections;
using static System.Net.Mime.MediaTypeNames;

int[] arr = { 1, 78, 58, 89, 52, 45, 88, 66, 33, 52 };
Tek_Cut(arr);
static void Tek_Cut(int[] number)
{    
        int cut = 0;
    int tek = 0;

       for (int i = 0; i < number.Length; i++)
    {
        if (number[i] % 2 == 0)
        {
            cut++;
        }
        else
        {
            tek++;
        }
       
    }
    Console.WriteLine($"Cut ededlerin sayi,{cut}");
    Console.WriteLine($"Tek ededlerin sayi,{tek}");
}
//TAPSIRIQ 2
  static bool Plindrom(string text)
{
    string ters = "";
    for (int i = text.Length - 1; i > 0; i--)
    {
        ters += text[i];
    }

    return text == ters;
}
Console.WriteLine(Plindrom("rabi"));
//Tapsiriq3

//Tapsiriq 4

int[] massiv = { 1, 2, 5, 8, 9 };
OrtaQiymet(massiv);
static void OrtaQiymet(int[] arr)
{
    int cem = 0;
    for (int i = 0; i < arr.Length; i++)
    {
        cem += arr[i];
    }
    double ortaqiymet = cem / arr.Length;
    Console.WriteLine(ortaqiymet);
}
//Tapsirq 5
VisionAcedemy();
static void  VisionAcedemy()
{
    string name = "vision acedemy";
    string ters = "";
    for (int i = name.Length - 1; i > 0; i--)
    {
       ters += name[i];
    }
    Console.WriteLine(ters);
}
//Tapsiriq 6



//Taspiriq7
Console.WriteLine("Ad daxil edin ");
string username = Console.ReadLine();
Console.WriteLine("sifre daxil edin");
string password = Console.ReadLine();
Login();
static void Login()
{
    string username = "admin";
    string password = "12345";
              if(username == "admin" && password == "12345")
    {
        Console.WriteLine("Ugurlu giris");
    }
    else
    {
        Console.WriteLine("Yalniz melumat daxil etdiniz");
        
    }
}
//Tapsiriq 8
Console.WriteLine(" Bir eded daxil edin");
int eded = int.Parse(Console.ReadLine());
Bolunen(eded);
static void Bolunen(int eded)
{
    if (eded % 5 == 0 && eded % 3 == 0)
    {
        Console.WriteLine("Hem 3 hemde 5e bolunur");
    }
   else if (eded % 3 == 0){
        Console.WriteLine("eded 3 e bolunur");
    }
    else if (eded % 5 == 0)
    {
        Console.WriteLine("eded 5 e bolunur");
    }
    else
    {
        Console.WriteLine(eded);
    }
}