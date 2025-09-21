using System;
using System.ComponentModel;
using System.Diagnostics.Metrics;
using System.Security.Cryptography;
using System.Threading.Tasks;
using System.Xml.Linq;
using static System.Runtime.InteropServices.JavaScript.JSType;

internal class Programme
{
    private static void Main(string[] args)
    {
        ex1_1();
        ex1_2();
        ex1_3();
        ex1_4();
        ex1_5();
        ex1_6();
        ex1_7();
        ex1_8();
        ex2_1();
        ex2_2();
    }
    static void ex1_1()
    //Create a random integer values array, then create functions that:
    //1.to calculate the average value of array elements.
    {
        Random rand = new Random();
        int[] array = new int[10];
        int sum = 0;
        Console.WriteLine("Tinh gia tri trung binh cua mang");
        for (int i = 0; i < array.Length; i++)
        {
            array[i] = rand.Next(1, 100);
            Console.Write(array[i] + " ");
        }
        Console.WriteLine();
        Console.Write($"Gia tri trung binh cua mang la: {avg(array)} ");
        Console.WriteLine();
        Console.WriteLine();
    }
    static double avg(int[] a)
    {
        int sum = 0;
        for (int i = 0; i < a.Length; i++)
        {
            sum += a[i];
        }
        return (double)sum / a.Length;
    }
    static void ex1_2()
    //to test if an array contains a specific value.
    {
        Random rand = new Random();
        int[] arr = new int[10];
        Console.WriteLine("Kiem tra mang co chua gia tri x hay khong");
        for (int i = 0; i < arr.Length; i++)
        {
            arr[i] = rand.Next(1, 10);
            Console.Write(arr[i] + " ");
        }
        Console.WriteLine();
        Console.Write("Nhap gia tri can kiem tra: ");
        int x;
        while (!int.TryParse(Console.ReadLine(), out x))
        {
            Console.Write("Gia tri khong hop le. Vui long nhap lai: ");
        }
        if (contain(arr, x))
        {
            Console.WriteLine($"Mang co chua gia tri {x}");
            Console.WriteLine();
        }
        else
        {
            Console.WriteLine($"Mang khong chua gia tri {x}");
            Console.WriteLine();
        }
        Console.WriteLine();
    }
    static bool contain(int[] a, int x)
    {
        for (int i = 0; i < a.Length; i++)
        {
            if (a[i] == x)
            {
                return true;
            }
        }
        return false;
    }
    static void ex1_3()
    //to find the index of an array element.
    {
        Random rand = new Random();
        int[] arr = new int[10];
        Console.WriteLine("Tim vi tri cua gia tri x trong mang");
        for (int i = 0; i < arr.Length; i++)
        {
            arr[i] = rand.Next(1, 10);
            Console.Write(arr[i] + " ");
        }
        Console.WriteLine();
        Console.Write("Nhap gia tri can tim: ");
        int x;
        while (!int.TryParse(Console.ReadLine(), out x))
        {
            Console.Write("Gia tri khong hop le. Vui long nhap lai: ");
        }
        if (contain(arr, x))
        {
            Console.Write($"Gia tri can tim o vi tri: {Index(arr, x)}");
            Console.WriteLine();

        }
        else
        {
            Console.WriteLine("Khong tim thay gia tri can tim");
        }
        Console.WriteLine();
    }
    static int Index(int[] a, int x)
    {
        for (int i = 0; i < a.Length; i++)
        {
            if (a[i] == x)
            {
                return i + 1;
            }
        }
        return -1;
    }
    static void ex1_4()
    //to remove a specific element from an array.
    {
        Random rand = new Random();
        int[] arr = new int[10];
        Console.WriteLine("Xoa gia tri x trong mang");
        for (int i = 0; i < arr.Length; i++)
        {
            arr[i] = rand.Next(1, 5);
            Console.Write(arr[i] + " ");
        }
        Console.WriteLine();
        Console.Write("Nhap gia tri can xoa: ");
        int x;
        while (!int.TryParse(Console.ReadLine(), out x))
        {
            Console.Write("Gia tri khong hop le. Vui long nhap lai: ");
        }
        if (contain(arr, x))
        {
            Console.Write($"Mang sau khi xoa: {remove(arr, x)} ");
            Console.WriteLine();
        }
        else
        {
            Console.WriteLine("Khong tim thay gia tri can xoa");
        }
        Console.WriteLine();
    }
    static string remove(int[] a, int x)
    {
        string mangmoi = "";
        for (int i = 0; i < a.Length; i++)
        {
            if (a[i] != x)
            {
                mangmoi += a[i] + " ";
            }
        }
        return mangmoi;
    }
    static void ex1_5()
    //to find the maximum and minimum value of an array.
    {
        Random rand = new Random();
        int[] arr = new int[10];
        Console.WriteLine("Tim gia tri lon nhat va nho nhat trong mang");
        for (int i = 0; i < arr.Length; i++)
        {
            arr[i] = rand.Next(1, 100);
            Console.Write(arr[i] + " ");
        }
        Console.WriteLine();
        Console.WriteLine($"Gia tri lon nhat trong mang la: {max(arr)}");
        Console.WriteLine($"Gia tri nho nhat trong mang la: {min(arr)}");
        Console.WriteLine();
    }
    static int max(int[] a)
    {
        int max = a[0];
        for (int i = 0; i < a.Length; i++)
        {
            if (a[i] > max) max = a[i];
        }
        return max;
    }
    static int min(int[] a)
    {
        int min = a[0];
        for (int i = 0; i < a.Length; i++)
        {
            if (a[i] < min) min = a[i];
        }
        return min;
    }
    static void ex1_6()
        //to reverse an array of integer values.
    {
        Random rand = new Random();
        int[] arr = new int[10];
        Console.WriteLine("Dao nguoc mang");
        for (int i = 0; i < arr.Length; i++)
        {
            arr[i] = rand.Next(1, 100);
            Console.Write(arr[i] + " ");
        }
        Console.WriteLine();
        Console.Write($"Mang sau khi dao nguoc: {reverse(arr)} ");
        Console.WriteLine();
        Console.WriteLine();
    }
    static string reverse(int[] a)
    {
        string mangdao = "";
        for (int i = a.Length - 1; i >= 0; i--)
        {
            mangdao += a[i] + " ";
        }
        return mangdao;
    }
    static void ex1_7()
    //to find duplicate values in an array of values.
    {
        Random rand = new Random();
        int[] arr = new int[10];
        Console.WriteLine("Tim gia tri trung lap trong mang");
        for (int i = 0; i < arr.Length; i++)
        {
            arr[i] = rand.Next(1, 20);
            Console.Write(arr[i] + " ");
        }
        Console.WriteLine();
        if (Duplicate(arr) == "")
        {
            Console.WriteLine("Khong co gia tri trung lap trong mang");
            Console.WriteLine();
            return;
        }
        Console.Write($"Cac gia tri trung lap trong mang: {Duplicate(arr)} ");
        Console.WriteLine();
        Console.WriteLine();
    }
    static string Duplicate(int [] a)
    {
       HashSet<int> found = new HashSet<int>();
       HashSet<int> duplicates = new HashSet<int>();
        for (int i = 0; i < a.Length; i++)
        {
            if (!found.Add(a[i]))
            {
                duplicates.Add(a[i]);
            }
        }
        return string.Join(" ", duplicates);
    }
    static void ex1_8()
        //to remove duplicate elements from an array.
    {
        Random rand = new Random();
        int[] arr = new int[10];
        Console.WriteLine("Xoa gia tri trung lap trong mang");
        for (int i = 0; i < arr.Length; i++)
        {
            arr[i] = rand.Next(1, 20);
            Console.Write(arr[i] + " ");
        }
        Console.WriteLine();
        if (Duplicate(arr) == "")
        {
            Console.WriteLine("Khong co gia tri trung lap trong mang");
            Console.WriteLine();
            return;
        }
        Console.Write($"Mang sau khi xoa cac gia tri trung lap la: {removedup(arr)}");
        Console.WriteLine();
    }
    static string removedup(int[] a)
    {
        HashSet<int> x = new HashSet<int>();
        for (int i = 0; i < a.Length; i++)
            x.Add(a[i]);
        return string.Join(" ", x);
    }
    static void ex2_1()
    //requests 10 integers from the user and orders them by implementing the bubble sort algorithm.
    {
        int[] nhap = new int[10];
        Console.WriteLine("Sap xep mang bang Bubble Sort");
        for(int i = 0; i < nhap.Length; i++)
        {
            Console.Write($"Nhap so thu {i+1}: ");
            while(!int.TryParse(Console.ReadLine(), out nhap[i]))
            {
                Console.Write("Gia tri khong hop le, vui long nhap lai: ");
            }
        }
        Console.Write("Mang truoc khi sap xep: ");
        foreach(int i in nhap)
        {
            Console.Write(i + " ");
        }
        Console.WriteLine();
        bubbleSort(nhap);
        Console.Write("Mang sau khi sap xep: ");
        foreach (int i in nhap)
        {
            Console.Write(i + " ");
        }
        Console.WriteLine();
        Console.WriteLine();
    }
    static void bubbleSort(int[] a)
    {
        int n = a.Length;
        for (int i = 0; i < n - 1; i++)
        {
            for (int j = 0; j < n - i - 1; j++)
            {
                if (a[j] > a[j + 1])
                {
                    // swap temp and arr[i]
                    int temp = a[j];
                    a[j] = a[j + 1];
                    a[j + 1] = temp;
                }
            }
        } 
    }
    static void ex2_2()
    //Request a sentence from the user, then ask to enter a word.Search if the word appears in the phrase using the linear search algorithm.
    {
        Console.WriteLine("Tim kiem tu trong cau bang tim kiem tuyen tinh");
        Console.Write("Nhap cau: ");
        string cau = Console.ReadLine();
        Console.Write("Nhap tu can tim: ");
        string tu = Console.ReadLine();
        if(tuyentinh(cau, tu))
        {
            Console.WriteLine($"Tim thay {tu} trong cau tren");
        }
        else
        {
            Console.WriteLine($"Khong tim thay {tu} trong cau tren");
        }
        Console.WriteLine();
    }
    static bool tuyentinh(string cau, string tu)
    {
        string[] words = cau.Split(new char[] { ' ', '.', ',', '!', '?' }, StringSplitOptions.RemoveEmptyEntries);
        foreach (string word in words)
        {
            if (word.Equals(tu, StringComparison.OrdinalIgnoreCase))
            {
                return true;
            }
        }
        return false;
    }
}