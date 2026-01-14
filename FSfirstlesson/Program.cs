//int number;
//number = 100;
//for (int i = 0; i < number; i++)
//{
//    if (i % 2 == 0)
//    {
//        Console.WriteLine(i);
//    }
//}
//Console.WriteLine("Bir eded daxil edin");
//int number= int.Parse(Console.ReadLine());

//for (int i = 0; i < number; i++)
//{
//    if (i % 2 == 1)
//    {
//        Console.WriteLine(i);
//    }
//}


//Tapsiriq 2 
//string password = "0";

//    while(password != "123456"){
//    Console.WriteLine("Sifre girin");
//    password = Console.ReadLine();
//    if(password == "12345")
//    {
//        Console.WriteLine("Giris ugurludur");
//        break;
//    }
//    else
//    {
//        Console.WriteLine("Yeniden cehd edin");
//    }
//    }




//TAPSIRIQ3
//Console.WriteLine("Reqem girin");
//int num1 = int.Parse(Console.ReadLine());

//Console.WriteLine("Reqem girin");
//int num2 = int.Parse(Console.ReadLine());

//Console.WriteLine("Reqem girin");
//int num3 = int.Parse(Console.ReadLine());
//int enboyuk = num1;

//if (enboyuk < num2)
//{
//    enboyuk=num2;

//}
// if (enboyuk < num3)
//{
//    enboyuk = num3;

//}
//Console.WriteLine("En boyuk" + enboyuk);




//Tapsiriq 4
//Console.WriteLine("Bir qiymet girin");
//int qiymet = int.Parse(Console.ReadLine());

//if (qiymet > 90)
//{
//    Console.WriteLine("Ela");
//}
//else if (qiymet > 70)
//{
//    Console.WriteLine("Yaxsi");
//}
//else if (qiymet > 50)
//{
//    Console.WriteLine("kafi");
//}
//else {
//    Console.WriteLine("Zeif");
//}


//Tapsiriq 5

//Console.WriteLine("Reqem daxil edin");
//int reqem = int.Parse(Console.ReadLine());

//while (true)
//{

//    if(reqem>10 && reqem < 20)
//    {
//        if (reqem % 2 == 0)
//        {
//            Console.WriteLine("Cut ededdir" + reqem);
//            break;
//        }
//        else
//        {
//            Console.WriteLine("tek ededdir"+reqem);
//            break;
//        }

//    }
//    else
//    {
//        Console.WriteLine("10-20 araliginda reqem girmediniz");
//        break;
//    }


//}

//Console.WriteLine("reqem girin");
//int number = int.Parse(Console.ReadLine());

//Console.WriteLine("Faktorila"+ Faktorila(number)
//);
//static int Faktorila(int number)
//{
//    int result = 1;
//    for(int i = 1; i <= number; i++)
//    {
//        result = result * i;
//    }
//    return result;
//}


//Tapsiriq 2
//static void GetName(string name)
//{
//    Console.WriteLine("Salam"+" "+name);
//}

//GetName("Orxan");

//Tapsiriq3
//Console.WriteLine("Reqem qeyd edin");
//int reqem =int.Parse( Console.ReadLine());
//TekVeCut(reqem);
//static void TekVeCut(int reqem)
//{
//    if(reqem%2== 0)
//    {
//        Console.WriteLine("Bu reqem cutdur" + reqem);
//    }
//    else
//    {
//        Console.WriteLine("Bu reqem tekdir" + reqem);
//    }

//}


//Tapsiriq4
Console.WriteLine("3 eded reqem daxil edin");
int num1 = int.Parse(Console.ReadLine());
int num2 = int.Parse(Console.ReadLine());
int num3 = int.Parse(Console.ReadLine());
int max = Math.Max(num1,Math.Max(num2,num3));
Max(max);
+
 static void Max(int max)
{
    Console.WriteLine("en boyuk max eded" +" "+ max);
}



