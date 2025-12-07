using System;

class Program
{
    static void Main(string[] args)
    {
        Console.Write("Masukkan kata atau angka: ");
        string input = Console.ReadLine();

        // Membalik string
        string reversed = "";
        for (int i = input.Length - 1; i >= 0; i--)
        {
            reversed += input[i];
        }

        // Check Palindrom (tanpa memperhatikan huruf besar/kecil)
        if (input.ToLower() == reversed.ToLower())
        {
            Console.WriteLine($"{input} adalah palindrom.");
        }
        else
        {
            Console.WriteLine($"{input} bukan palindrom.");
        }

        Console.ReadLine();
    }
}
