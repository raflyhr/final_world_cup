namespace PialaDunia.Models
{
    public class Pertandingan
    {
        public Tim TimA { get; }
        public Tim TimB { get; }
        public string Stadion { get; }
        public int GolA { get; private set; }
        public int GolB { get; private set; }
        public bool Selesai { get; private set; }

        public Pertandingan(Tim a, Tim b, string stadion)
        {
            TimA = a;
            TimB = b;
            Stadion = stadion;
        }

        public void Mainkan()
        {
            var rng = new Random();
            GolA = rng.Next(0, 5);
            GolB = rng.Next(0, 5);
            Selesai = true;

            Console.WriteLine($"\n  PERTANDINGAN: {TimA.Nama} vs {TimB.Nama}");
            Console.WriteLine($"  Stadion: {Stadion}");
            Console.WriteLine("  " + new string('-', 48));

            Console.WriteLine("\n  Highlight pertandingan:");

            // ambil beberapa pemain acak dari kedua tim
            var semuaPemain = TimA.DaftarPemain.Concat(TimB.DaftarPemain).ToList();
            var highlight = semuaPemain.OrderBy(x => rng.Next()).Take(4).ToList();

            // polymorphism: Aksi() dipanggil tapi tiap posisi beda outputnya
            foreach (var p in highlight)
                p.Aksi();

            Console.WriteLine($"\n  HASIL AKHIR:");
            Console.WriteLine($"  {TimA.Nama} {GolA} - {GolB} {TimB.Nama}");

            // catat hasil ke masing-masing tim
            string hasilA = GolA > GolB ? "menang" : GolA < GolB ? "kalah" : "seri";
            string hasilB = GolB > GolA ? "menang" : GolB < GolA ? "kalah" : "seri";

            TimA.CatatHasil(hasilA, GolA, GolB);
            TimB.CatatHasil(hasilB, GolB, GolA);

            // bagi gol ke penyerang secara acak
            var penyerangA = TimA.DaftarPemain.OfType<Penyerang>().ToList();
            var penyerangB = TimB.DaftarPemain.OfType<Penyerang>().ToList();

            for (int i = 0; i < GolA; i++)
                if (penyerangA.Count > 0)
                    penyerangA[rng.Next(penyerangA.Count)].TambahGol();

            for (int i = 0; i < GolB; i++)
                if (penyerangB.Count > 0)
                    penyerangB[rng.Next(penyerangB.Count)].TambahGol();

            string pemenang;
            if (GolA > GolB) pemenang = TimA.Nama + " MENANG!";
            else if (GolB > GolA) pemenang = TimB.Nama + " MENANG!";
            else pemenang = "SERI!";

            Console.WriteLine($"  => {pemenang}");
        }
    }
}
