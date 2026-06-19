// ============================================================
//  OOPHotel - Sistem Reservasi Kamar Hotel
//  Konsep: Encapsulation, Inheritance, Polymorphism, Abstraction
//  Bahasa: C# untuk Visual Studio
// ============================================================

using System;
using System.Collections.Generic;

// ── 5. BONUS: RiwayatReservasi (Composition) ─────────────────
class RiwayatReservasi
{
    private List<string[]> daftarRiwayat = new List<string[]>();

    public void TambahReservasi(string jenisKamar, int lamaMalam, string tanggalCheckIn)
    {
        daftarRiwayat.Add(new string[] { jenisKamar, lamaMalam.ToString(), tanggalCheckIn });
    }

    public void CetakRiwayat()
    {
        for (int i = 0; i < daftarRiwayat.Count; i++)
        {
            string[] r = daftarRiwayat[i];
            Console.WriteLine((i + 1) + ". " + r[0] + " | " + r[1] + " malam | " + r[2]);
        }
    }
}

// ── 4. ABSTRACTION ───────────────────────────────────────────
// ReservasiKamar dijadikan abstract agar tidak bisa diinstansiasi langsung
abstract class ReservasiKamar
{
    // ── 1. ENCAPSULATION ─────────────────────────────────────
    private string namaTamu;
    private string idBooking;
    private string tipeKamar;

    // Composition: setiap reservasi punya riwayat
    private RiwayatReservasi riwayat;

    // Konstruktor
    public ReservasiKamar(string namaTamu, string idBooking, string tipeKamar)
    {
        this.namaTamu = namaTamu;
        this.idBooking = idBooking;
        this.tipeKamar = tipeKamar;
        this.riwayat = new RiwayatReservasi();
    }

    // Getter
    public string GetNamaTamu() { return namaTamu; }
    public string GetIdBooking() { return idBooking; }
    public string GetTipeKamar() { return tipeKamar; }
    public RiwayatReservasi GetRiwayat() { return riwayat; }

    // Setter
    public void SetNamaTamu(string namaTamu) { this.namaTamu = namaTamu; }
    public void SetIdBooking(string idBooking) { this.idBooking = idBooking; }
    public void SetTipeKamar(string tipeKamar) { this.tipeKamar = tipeKamar; }

    // Metode umum
    public void TampilInfo()
    {
        Console.WriteLine("Tamu: " + namaTamu +
                          " | Booking: " + idBooking +
                          " | Kamar: " + tipeKamar);
    }

    // ── 3. POLYMORPHISM ──────────────────────────────────────
    // Metode abstrak — wajib di-override oleh kelas turunan
    public abstract double HitungTotalBilling();
}

// ── 2. INHERITANCE ───────────────────────────────────────────
// Kelas turunan 1: KamarStandard
class KamarStandard : ReservasiKamar
{
    private double hargaPerMalam;
    private int lamaMalam;

    public KamarStandard(string namaTamu, string idBooking,
                         int lamaMalam, double hargaPerMalam)
        : base(namaTamu, idBooking, "Standard Room")
    {
        this.lamaMalam = lamaMalam;
        this.hargaPerMalam = hargaPerMalam;
    }

    public double GetHargaPerMalam() { return hargaPerMalam; }
    public int GetLamaMalam() { return lamaMalam; }

    // ── 3. POLYMORPHISM: Override ─────────────────────────
    // total = lamaMalam x hargaPerMalam
    public override double HitungTotalBilling()
    {
        return lamaMalam * hargaPerMalam;
    }
}

// Kelas turunan 2: KamarSuite
class KamarSuite : ReservasiKamar
{
    private double hargaPerMalam;
    private double biayaFasilitasVIP;
    private int lamaMalam;

    public KamarSuite(string namaTamu, string idBooking,
                      int lamaMalam, double hargaPerMalam,
                      double biayaFasilitasVIP)
        : base(namaTamu, idBooking, "Suite Room")
    {
        this.lamaMalam = lamaMalam;
        this.hargaPerMalam = hargaPerMalam;
        this.biayaFasilitasVIP = biayaFasilitasVIP;
    }

    public double GetHargaPerMalam() { return hargaPerMalam; }
    public double GetBiayaFasilitasVIP() { return biayaFasilitasVIP; }
    public int GetLamaMalam() { return lamaMalam; }

    // ── 3. POLYMORPHISM: Override ─────────────────────────
    // total = (lamaMalam x hargaPerMalam) + biayaFasilitasVIP
    public override double HitungTotalBilling()
    {
        return (lamaMalam * hargaPerMalam) + biayaFasilitasVIP;
    }
}

// ── MAIN ─────────────────────────────────────────────────────
class Program
{
    static void Main(string[] args)
    {
        // Buat reservasi Suite
        KamarSuite suite = new KamarSuite("Kevin", "HTL09", 2, 750000, 500000);

        // Tampilkan info tamu
        suite.TampilInfo();

        // Hitung dan tampilkan total billing
        Console.WriteLine("Total Billing: Rp " + (long)suite.HitungTotalBilling());

        // Tambah riwayat reservasi (composition)
        suite.GetRiwayat().TambahReservasi("Suite", 2, "17-10-2025");

        // Cetak riwayat
        suite.GetRiwayat().CetakRiwayat();
    }
}
