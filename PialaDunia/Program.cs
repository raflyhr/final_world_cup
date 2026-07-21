using PialaDunia.Interfaces;
using PialaDunia.Models;

namespace PialaDunia
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("==============================================");
            Console.WriteLine("   SISTEM MANAJEMEN PIALA DUNIA 2026");
            Console.WriteLine("   Implementasi 4 Pilar OOP - C#");
            Console.WriteLine("==============================================\n");

            // =============================================
            // ABSTRACTION
            // Peserta adalah kelas abstrak, tidak bisa
            // langsung dipakai. Harus lewat turunannya.
            // =============================================
            Console.WriteLine("--- ABSTRACTION ---");
            Console.WriteLine("Peserta adalah abstract class.");
            Console.WriteLine("Yang bisa dibuat adalah Tim dan Pemain sebagai turunannya.\n");

            // =============================================
            // ENCAPSULATION
            // Field private, akses lewat property/method
            // =============================================
            Console.WriteLine("--- ENCAPSULATION ---");

            // buat tim Argentina
            var argentina = new Tim("Argentina", "ARG", "4-3-3");

            var messi   = new Penyerang("Lionel Messi",       "ARG", 10, 38, 15.0,  75.0);
            var lautaro = new Penyerang("Lautaro Martinez",   "ARG", 22, 27, 90.0,  72.0);
            var dimaria = new Penyerang("Angel Di Maria",     "ARG", 11, 37, 5.0,   68.0);
            var emi     = new Kiper   ("Emiliano Martinez",   "ARG",  1, 32, 30.0);
            var romero  = new Bek     ("Cristian Romero",     "ARG", 13, 26, 65.0);
            var tagli   = new Bek     ("Nicolas Tagliafico",  "ARG", 23, 32, 15.0, true);

            argentina.TambahPemain(messi);
            argentina.TambahPemain(lautaro);
            argentina.TambahPemain(dimaria);
            argentina.TambahPemain(emi);
            argentina.TambahPemain(romero);
            argentina.TambahPemain(tagli);

            // buat tim Prancis
            var prancis = new Tim("Prancis", "FRA", "4-2-3-1");

            var mbappe  = new Penyerang("Kylian Mbappe",   "FRA", 10, 27, 180.0, 82.0);
            var giroud  = new Penyerang("Olivier Giroud",  "FRA",  9, 38, 2.0,   60.0);
            var maignan = new Kiper   ("Mike Maignan",     "FRA",  1, 29, 50.0);
            var varane  = new Bek     ("Raphael Varane",   "FRA",  4, 31, 20.0);
            var theo    = new Bek     ("Theo Hernandez",   "FRA", 22, 27, 65.0, true);

            prancis.TambahPemain(mbappe);
            prancis.TambahPemain(giroud);
            prancis.TambahPemain(maignan);
            prancis.TambahPemain(varane);
            prancis.TambahPemain(theo);

            // encapsulation: _gol adalah private, hanya bisa diubah lewat TambahGol()
            Console.WriteLine($"Nama Messi diakses via property: {messi.Nama}");
            Console.WriteLine($"Gol awal Messi (field private, akses via property): {messi.GolDicetak}");
            Console.WriteLine($"Usia Messi divalidasi saat di-set: {messi.Usia} tahun");

            // =============================================
            // INHERITANCE
            // Penyerang, Kiper, Bek mewarisi Pemain
            // Pemain dan Tim mewarisi Peserta (abstract)
            // =============================================
            Console.WriteLine("\n--- INHERITANCE ---");
            Console.WriteLine("Hierarchy: Peserta(abstract) -> Pemain -> Penyerang/Kiper/Bek");
            Console.WriteLine("           Peserta(abstract) -> Tim\n");

            argentina.TampilDaftarPemain();

            // semua bisa diakses sebagai tipe Peserta karena inheritance
            Console.WriteLine("\nSemua objek bisa ditampung di array bertipe Peserta:");
            Peserta[] daftarPeserta = { argentina, messi, emi, romero };
            foreach (var p in daftarPeserta)
            {
                Console.WriteLine($"  {p.GetType().Name} => {p.Nama}, Peran: {p.GetPeran()}");
            }

            // =============================================
            // POLYMORPHISM
            // 1. Virtual method - override per kelas
            // 2. Interface ITaktik dan IPerforma
            // =============================================
            Console.WriteLine("\n--- POLYMORPHISM ---");

            Console.WriteLine("\n1. Virtual Method Override - Aksi():");
            Console.WriteLine("   Dipanggil sama tapi outputnya beda sesuai kelas:\n");

            // polymorphism: variable Pemain, tapi perilakunya sesuai kelas aslinya
            List<Pemain> pemainArgentina = new List<Pemain> { messi, emi, romero, tagli };
            foreach (Pemain p in pemainArgentina)
                p.Aksi();

            Console.WriteLine("\n2. Interface ITaktik - TerapkanTaktik():");
            Console.WriteLine("   Implementasi berbeda di tiap kelas:\n");

            // polymorphism via interface
            List<ITaktik> denganTaktik = new List<ITaktik> { argentina, messi, emi, romero };
            foreach (ITaktik t in denganTaktik)
            {
                Console.WriteLine($"  [{t.GetType().Name}]:");
                t.TerapkanTaktik();
                Console.WriteLine();
            }

            Console.WriteLine("3. Override HitungRating() - cara hitung beda per posisi:\n");

            // tambah data statistik biar rating beda
            messi.TambahGol(3);
            messi.TambahAssist(2);
            mbappe.TambahGol(4);
            emi.TambahPenyelamatan();
            emi.TambahPenyelamatan();
            emi.TambahCleanSheet();
            romero.TambahTekel();
            romero.TambahTekel();
            romero.TambahIntersep();

            List<Pemain> semuaPemain = new List<Pemain> { messi, mbappe, emi, maignan, romero, varane };
            foreach (Pemain p in semuaPemain)
                p.TampilStatistik();

            // =============================================
            // SIMULASI PERTANDINGAN
            // =============================================
            Console.WriteLine("\n==============================================");
            Console.WriteLine("   SIMULASI PERTANDINGAN FINAL PIALA DUNIA");
            Console.WriteLine("==============================================");

            var final = new Pertandingan(argentina, prancis, "MetLife Stadium, New Jersey");
            final.Mainkan();

            // =============================================
            // HASIL AKHIR
            // =============================================
            Console.WriteLine("\n--- HASIL AKHIR TIM ---");
            argentina.TampilInfo();
            prancis.TampilInfo();

            Console.WriteLine("\nTop Skor Argentina:");
            argentina.TopSkor()?.TampilInfo();

            Console.WriteLine("\nTop Skor Prancis:");
            prancis.TopSkor()?.TampilInfo();

            Console.WriteLine("\n\nTekan Enter untuk keluar...");
            Console.ReadLine();
        }
    }
}
