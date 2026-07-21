using PialaDunia.Interfaces;

namespace PialaDunia.Models
{
    // Encapsulation: semua field pake private
    // aksesnya lewat property dan method aja
    public class Pemain : Peserta, IPerforma
    {
        private int _nomorPunggung;
        private int _usia;
        private int _gol;
        private int _assist;
        private double _nilaiPasar;

        public int NomorPunggung
        {
            get { return _nomorPunggung; }
            set
            {
                if (value < 1 || value > 99)
                    throw new ArgumentException("nomor punggung harus 1-99");
                _nomorPunggung = value;
            }
        }

        public int Usia
        {
            get { return _usia; }
            private set
            {
                if (value < 15 || value > 45)
                    throw new ArgumentException("usia tidak valid");
                _usia = value;
            }
        }

        // gol dan assist cuma bisa ditambah lewat method, ga bisa di-set langsung
        public int GolDicetak { get { return _gol; } }
        public int AssistDiberikan { get { return _assist; } }

        public double NilaiPasar
        {
            get { return _nilaiPasar; }
            protected set { _nilaiPasar = value >= 0 ? value : 0; }
        }

        public Pemain(string nama, string negara, int nomorPunggung, int usia, double nilaiPasar)
            : base(nama, negara)
        {
            NomorPunggung = nomorPunggung;
            Usia = usia;
            NilaiPasar = nilaiPasar;
            _gol = 0;
            _assist = 0;
        }

        // method buat nambah gol/assist, bukan langsung set field-nya
        public void TambahGol(int jml = 1)
        {
            if (jml > 0) _gol += jml;
        }

        public void TambahAssist(int jml = 1)
        {
            if (jml > 0) _assist += jml;
        }

        // virtual supaya bisa di-override di kelas turunan (polymorphism)
        public virtual void Aksi()
        {
            Console.WriteLine($"  {Nama} melakukan aksi di lapangan.");
        }

        public override void TampilInfo()
        {
            Console.WriteLine($"\n  Pemain : {Nama} (#{_nomorPunggung})");
            Console.WriteLine($"  Negara : {Negara}");
            Console.WriteLine($"  Posisi : {GetPeran()}");
            Console.WriteLine($"  Usia   : {_usia} tahun");
            Console.WriteLine($"  Gol    : {_gol}");
            Console.WriteLine($"  Assist : {_assist}");
            Console.WriteLine($"  Nilai  : EUR {_nilaiPasar}M");
            Console.WriteLine($"  Rating : {HitungRating():F1}/10");
        }

        public override string GetPeran()
        {
            return "Pemain";
        }

        public virtual double HitungRating()
        {
            double rating = 5.0 + (_gol * 0.5) + (_assist * 0.3);
            if (rating > 10) rating = 10;
            return rating;
        }

        public virtual void TampilStatistik()
        {
            Console.WriteLine($"  {Nama} -> Gol: {_gol}, Assist: {_assist}, Rating: {HitungRating():F1}");
        }
    }
}
