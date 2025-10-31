using System;
using System.Collections.Generic;
abstract class Barang
{
    private string kodeBarang;
    private string namaBarang;
    private int stok;
    public string KodeBarang { get { return kodeBarang; } }
    public string NamaBarang
    {
        get { return namaBarang; }
        set { namaBarang = value; }
    }
    public int Stok
    {
        get { return stok; }
        protected set { stok = value; } 
    }
    public Barang(string kode, string nama, int stokAwal)
    {
        kodeBarang = kode;
        namaBarang = nama;
        stok = stokAwal;
    }
    public virtual void BarangMasuk(int jumlah)
    {
        if (jumlah > 0)
        {
            stok += jumlah;
            Console.WriteLine($"{jumlah} unit {namaBarang} berhasil ditambahkan.");
        }
    }
    public virtual bool BarangKeluar(int jumlah)
    {
        if (jumlah <= 0)
        {
            Console.WriteLine("Jumlah harus lebih dari 0!");
            return false;
        }
        if (jumlah > stok)
        {
            Console.WriteLine("Stok tidak mencukupi!");
            return false;
        }
        stok -= jumlah;
        Console.WriteLine($"{jumlah} unit {namaBarang} berhasil dikeluarkan.");
        return true;
    }
    public abstract void Info();
}
class BarangUmum : Barang
{
    public BarangUmum(string kode, string nama, int stok) : base(kode, nama, stok) { }

    public override void Info()
    {
        Console.WriteLine($"[Umum] Kode: {KodeBarang} | Nama: {NamaBarang} | Stok: {Stok}");
    }
}
class BarangMudahPecah : Barang
{
    public BarangMudahPecah(string kode, string nama, int stok) : base(kode, nama, stok) { }
    public override bool BarangKeluar(int jumlah)
    {
        if (jumlah > 10)
        {
            Console.WriteLine("Barang mudah pecah maksimal keluar 10 unit per transaksi!");
            return false;
        }
        return base.BarangKeluar(jumlah);
    }
    public override void Info()
    {
        Console.WriteLine($"[Mudah Pecah] Kode: {KodeBarang} | Nama: {NamaBarang} | Stok: {Stok}");
    }
}
class Transaksi
{
    public string KodeBarang { get; set; }
    public string JenisTransaksi { get; set; }
    public int Jumlah { get; set; }
    public DateTime Tanggal { get; set; }
    public override string ToString()
    {
        return $"{Tanggal:dd/MM/yyyy HH:mm} - {JenisTransaksi} - {KodeBarang} - {Jumlah} unit";
    }
}
class Warehouse
{
    private List<Barang> daftarBarang = new List<Barang>();
    private List<Transaksi> riwayat = new List<Transaksi>();
    public void TambahBarang(Barang b)
    {
        daftarBarang.Add(b);
        Console.WriteLine("Barang berhasil ditambahkan.");
    }
    public void UbahNama(string kode, string namaBaru)
    {
        var barang = daftarBarang.Find(b => b.KodeBarang == kode);
        if (barang != null)
        {
            barang.NamaBarang = namaBaru;
            Console.WriteLine("Nama barang berhasil diubah!");
        }
        else Console.WriteLine("Barang tidak ditemukan!");
    }
    public void BarangMasuk(string kode, int jumlah)
    {
        var barang = daftarBarang.Find(b => b.KodeBarang == kode);
        if (barang != null)
        {
            barang.BarangMasuk(jumlah);
            riwayat.Add(new Transaksi { KodeBarang = kode, JenisTransaksi = "IN", Jumlah = jumlah, Tanggal = DateTime.Now });
        }
        else Console.WriteLine("Barang tidak ditemukan!");
    }
    public void BarangKeluar(string kode, int jumlah)
    {
        var barang = daftarBarang.Find(b => b.KodeBarang == kode);
        if (barang != null)
        {
            bool berhasil = barang.BarangKeluar(jumlah);
            if (berhasil)
            {
                riwayat.Add(new Transaksi { KodeBarang = kode, JenisTransaksi = "OUT", Jumlah = jumlah, Tanggal = DateTime.Now });
            }
        }
        else Console.WriteLine("Barang tidak ditemukan!");
    }
    public void LihatBarang()
    {
        Console.WriteLine("\n=== DAFTAR BARANG ===");
        foreach (var b in daftarBarang)
            b.Info();
    }
    public void LihatRiwayat()
    {
        Console.WriteLine("\n=== RIWAYAT TRANSAKSI ===");
        foreach (var r in riwayat)
            Console.WriteLine(r);
    }
    public void RingkasanStok()
    {
        Console.WriteLine("\n=== RINGKASAN STOK ===");
        int total = 0;
        foreach (var b in daftarBarang)
        {
            Console.WriteLine($"{b.NamaBarang} : {b.Stok} unit");
            total += b.Stok;
        }
        Console.WriteLine($"Total seluruh stok: {total} unit");
    }
}
class Program
{
    static void Main()
    {
        Warehouse wh = new Warehouse();
        int pilih = -1;
        while (pilih != 0)
        {
            Console.WriteLine("\n===== MENU WAREHOUSE =====");
            Console.WriteLine("1. Tambah Barang");
            Console.WriteLine("2. Ubah Nama Barang");
            Console.WriteLine("3. Barang Masuk");
            Console.WriteLine("4. Barang Keluar");
            Console.WriteLine("5. Lihat Daftar Barang");
            Console.WriteLine("6. Lihat Riwayat Transaksi");
            Console.WriteLine("7. Ringkasan Stok");
            Console.WriteLine("0. Keluar");
            Console.Write("Pilih: ");
            pilih = int.Parse(Console.ReadLine());
            switch (pilih)
            {
                case 1:
                    Console.Write("Kode Barang: ");
                    string kode = Console.ReadLine();
                    Console.Write("Nama Barang: ");
                    string nama = Console.ReadLine();
                    Console.Write("Stok Awal: ");
                    int stok = int.Parse(Console.ReadLine());
                    Console.Write("Jenis (1=Umum, 2=Mudah Pecah): ");
                    int jenis = int.Parse(Console.ReadLine());
                    if (jenis == 1)
                        wh.TambahBarang(new BarangUmum(kode, nama, stok));
                    else
                        wh.TambahBarang(new BarangMudahPecah(kode, nama, stok));
                    break;

                case 2:
                    Console.Write("Masukkan kode barang: ");
                    string k = Console.ReadLine();
                    Console.Write("Nama baru: ");
                    string baru = Console.ReadLine();
                    wh.UbahNama(k, baru);
                    break;
                case 3:
                    Console.Write("Kode barang: ");
                    string inKode = Console.ReadLine();
                    Console.Write("Jumlah masuk: ");
                    int inJumlah = int.Parse(Console.ReadLine());
                    wh.BarangMasuk(inKode, inJumlah);
                    break;
                case 4:
                    Console.Write("Kode barang: ");
                    string outKode = Console.ReadLine();
                    Console.Write("Jumlah keluar: ");
                    int outJumlah = int.Parse(Console.ReadLine());
                    wh.BarangKeluar(outKode, outJumlah);
                    break;
                case 5:
                    wh.LihatBarang();
                    break;
                case 6:
                    wh.LihatRiwayat();
                    break;
                case 7:
                    wh.RingkasanStok();
                    break;
            }
        } 
    }
}