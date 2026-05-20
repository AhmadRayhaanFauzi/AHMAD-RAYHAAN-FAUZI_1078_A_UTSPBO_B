using System.Runtime.CompilerServices;
using System.Security.Cryptography.X509Certificates;
using System;

public class Program
{
    public static void Main(string[] Args)
    {
        Console.WriteLine("Pesanan Kopi");
    }

    PesananKopi kopitiam = new PesananKopi()
    {
        this.NamaPelanggan = "Rayhaan";
        this.NomorAntrian = "12";
        this.menuKopi = "Hazelnut Coffee";
    }
}


public class PesananKopi
{
    public string NamaPelanggan { get; set; };
    public string NomorAntrian { get; set; }
    public string menuKopi { get; set; }
    public string jumlahCup { get; set; }

    public void tampilInfo()
    {
        Console.WriteLine($"Nama Pelanggan:  + {NamaPelanggan}");
        Console.WriteLine($"Nomor Antrian: + {NomorAntrian}");
        Console.WriteLine($"Menu Kopi: + {menuKopi}");
    }

    public abstract void hitungTotalBayar()
    {
        Console.WriteLine($"Total Bayar: {jumlahCup}");
    }
}

public class PesananDineIn : PesananKopi
{
    public string hargaPerCup;

    public void PesananDineIn()
    {
        this.hargaPerCup = hargapercup;
    }

    public override void hitungTotalBayar()
    {
        Console.WriteLine();
    }
}

public class PesananTakeAway : PesananKopi
{
    public string hargaPerCup;
    public string biayaKemasan;

    public override void PesanananDinein(string hargaPerCup, int biayaKemasan)
    {
        hargaPerCup = hargapercup;
        biayaKemasan = biayakemasan;
    }
}

