using PialaDunia.Interfaces;

namespace PialaDunia.Models
{
    // Inheritance: Penyerang, Kiper, Bek semua turunan dari Pemain
    // Polymorphism: masing-masing override method Aksi() dan HitungRating()

    public class Penyerang : Pemain, ITaktik
    {
        private int _tembakan;
        private double _akurasi;

        public int JumlahTembakan { get { return _tembakan; } }
        public string NamaTaktik { get { return "Pressing dan Serangan Balik"; } }

        public Penyerang(string nama, string negara, int nomorPunggung, int usia, double nilaiPasar, double akurasi = 65.0)
            : base(nama, negara, nomorPunggung, usia, nilaiPasar)
        {
            _tembakan = 0;
            _akurasi = akurasi;
        }

        public void TambahTembakan(bool masuk)
        {
            _tembakan++;
            if (masuk) TambahGol();
        }

        // override Aksi() - polymorphism
        public override void Aksi()
        {
            Console.WriteLine($"  {Nama} berlari melewati bek lalu melepaskan tembakan ke gawang!");
        }

        public override string GetPeran()
        {
            return "Penyerang";
        }

        // override HitungRating khusus penyerang, gol lebih berpengaruh
        public override double HitungRating()
        {
            double r = 4.0 + (GolDicetak * 0.8) + (AssistDiberikan * 0.3) + (_tembakan * 0.1);
            if (r > 10) r = 10;
            return r;
        }

        public override void TampilInfo()
        {
            base.TampilInfo();
            Console.WriteLine($"  Tembakan : {_tembakan}x  |  Akurasi: {_akurasi:F1}%");
        }

        public override void TampilStatistik()
        {
            Console.WriteLine($"  {Nama} (Penyerang) -> Gol: {GolDicetak}, Assist: {AssistDiberikan}, Tembakan: {_tembakan}, Rating: {HitungRating():F1}");
        }

        public void TerapkanTaktik()
        {
            Console.WriteLine($"  {Nama} terapkan taktik: {NamaTaktik}");
            Console.WriteLine("   - menekan pertahanan lawan");
            Console.WriteLine("   - cari ruang tembakan");
        }
    }


    public class Kiper : Pemain, ITaktik
    {
        private int _penyelamatan;
        private int _kebobolan;
        private int _cleanSheet;

        public int Penyelamatan { get { return _penyelamatan; } }
        public int Kebobolan { get { return _kebobolan; } }
        public int CleanSheet { get { return _cleanSheet; } }
        public string NamaTaktik { get { return "Distribusi Bola Pendek"; } }

        public Kiper(string nama, string negara, int nomorPunggung, int usia, double nilaiPasar)
            : base(nama, negara, nomorPunggung, usia, nilaiPasar) { }

        public void TambahPenyelamatan() { _penyelamatan++; }
        public void TambahKebobolan() { _kebobolan++; }
        public void TambahCleanSheet() { _cleanSheet++; }

        // override Aksi() - polymorphism, kiper punya aksi sendiri
        public override void Aksi()
        {
            Console.WriteLine($"  {Nama} melompat dan menepis bola dengan kedua tangan!");
        }

        public override string GetPeran()
        {
            return "Kiper";
        }

        // rating kiper lebih ke penyelamatan dan clean sheet
        public override double HitungRating()
        {
            double r = 5.0 + (_penyelamatan * 0.2) + (_cleanSheet * 1.0) - (_kebobolan * 0.3);
            if (r > 10) r = 10;
            if (r < 3) r = 3;
            return r;
        }

        public override void TampilInfo()
        {
            base.TampilInfo();
            Console.WriteLine($"  Penyelamatan: {_penyelamatan}x  |  Kebobolan: {_kebobolan}x  |  Clean Sheet: {_cleanSheet}x");
        }

        public override void TampilStatistik()
        {
            Console.WriteLine($"  {Nama} (Kiper) -> Saves: {_penyelamatan}, Kebobolan: {_kebobolan}, CS: {_cleanSheet}, Rating: {HitungRating():F1}");
        }

        public void TerapkanTaktik()
        {
            Console.WriteLine($"  {Nama} terapkan taktik: {NamaTaktik}");
            Console.WriteLine("   - atur posisi bek");
            Console.WriteLine("   - distribusi bola ke sayap");
        }
    }


    public class Bek : Pemain, ITaktik
    {
        private int _tekel;
        private int _intersep;
        private bool _bekSayap;

        public int JumlahTekel { get { return _tekel; } }
        public int JumlahIntersep { get { return _intersep; } }
        public string NamaTaktik
        {
            get { return _bekSayap ? "Overlap Sayap" : "Blok dan Sapu Bola"; }
        }

        public Bek(string nama, string negara, int nomorPunggung, int usia, double nilaiPasar, bool bekSayap = false)
            : base(nama, negara, nomorPunggung, usia, nilaiPasar)
        {
            _bekSayap = bekSayap;
        }

        public void TambahTekel() { _tekel++; }
        public void TambahIntersep() { _intersep++; }

        // override Aksi() - polymorphism, bek punya aksi beda
        public override void Aksi()
        {
            if (_bekSayap)
                Console.WriteLine($"  {Nama} naik ke sayap dan memberikan umpan silang!");
            else
                Console.WriteLine($"  {Nama} melakukan tekel keras dan merebut bola dari penyerang!");
        }

        public override string GetPeran()
        {
            return _bekSayap ? "Bek Sayap" : "Bek Tengah";
        }

        public override double HitungRating()
        {
            double r = 5.0 + (_tekel * 0.3) + (_intersep * 0.3) + (GolDicetak * 0.5) + (AssistDiberikan * 0.2);
            if (r > 10) r = 10;
            return r;
        }

        public override void TampilInfo()
        {
            base.TampilInfo();
            Console.WriteLine($"  Tekel  : {_tekel}x  |  Intersep: {_intersep}x  |  Tipe: {GetPeran()}");
        }

        public override void TampilStatistik()
        {
            Console.WriteLine($"  {Nama} (Bek) -> Tekel: {_tekel}, Intersep: {_intersep}, Rating: {HitungRating():F1}");
        }

        public void TerapkanTaktik()
        {
            Console.WriteLine($"  {Nama} terapkan taktik: {NamaTaktik}");
            if (_bekSayap)
                Console.WriteLine("   - naik untuk support serangan");
            else
                Console.WriteLine("   - jaga lini pertahanan tetap rapat");
        }
    }
}
