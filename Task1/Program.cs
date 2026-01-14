
//Array.Sort(MyNumber);

//foreach (int i in MyNumber) {

//    Console.WriteLine(i);
//}

//    int[] MyNumber = {1, 6, 3, 5, 3 };
//Sort(MyNumber);

//static void Sort(int [] arr) {

//    for (int i = 0; i < arr.Length; i++) {

//        for (int j = 0; j < arr.Length; j++) {
//            if (arr[j] > arr[j + 1])
//            {
//                int temp = arr[j];
//                arr[j] = arr[j + 1];
//                arr[j + 1] = temp;
//            }

//        }

//        foreach (int n in arr)
//        {
//            Console.WriteLine(n);
//        }
//    }
//}




int[] numbers = { 78, 85, 95, 88, 77, 66 };
  Number(numbers);
static void Number(int[] arr)
{
    int count = 0;
    for (int i = 0; i < arr.Length; i++)
    {
        if (arr[i]%2 == 0)
        {
            count++;
        }

    }

    Console.WriteLine("Cüt ədədlərin sayı: " + count);
    for (int i = 0; i < arr.Length; i++)
    {
        if (arr[i] % 2== 1)
        {
            count++;
        }
      
    }
    Console.WriteLine("Tek ədədlərin sayı: " + count);
}

