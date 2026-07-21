using PialaDunia.Interfaces;

namespace PialaDunia.Models
{
    // Tim juga turunan dari Peserta (inheritance)
    // Tim juga implements ITaktik (polymorphism via interface)
    public class Tim : Peserta, ITaktik
    {
        private List<Pemain> _pemain;
        private string _formasi;
        private int _poin;
        private int _menang, _seri, _kalah;
        private int _golMasuk, _golKemasukan;

        // encapsulation: pemain gabisa diubah langsung dari luar
        public IReadOnlyList<Pemain> DaftarPemain { get { return _pemain.AsReadOnly(); } }
        public string Formasi { get { return _formasi; } }
        public int Poin { get { return _poin; } }
        public string NamaTaktik { get { return "Formasi " + _formasi; } }

        public Tim(string nama, string negara, string formasi = "4-3-3")
            : base(nama, negara)
        {
            _pemain = new List<Pemain>();
            _formasi = formasi;
            _poin = 0;
        }

        public void TambahPemain(Pemain p)
        {
            if (_pemain.Count >= 23)
            {
                Console.WriteLine("Tim sudah penuh, maks 23 pemain");
                return;
            }
            _pemain.Add(p);
        }

        public void CatatHasil(string hasil, int masuk, int kemasukan)
        {
            _golMasuk += masuk;
            _golKemasukan += kemasukan;

            if (hasil == "menang") { _menang++; _poin += 3; }
            else if (hasil == "seri") { _seri++; _poin += 1; }
            else { _kalah++; }
        }

        public override void TampilInfo()
        {
            Console.WriteLine($"\n  Tim    : {Nama} ({Negara})");
            Console.WriteLine($"  Formasi: {_formasi}");
            Console.WriteLine($"  Poin   : {_poin}");
            Console.WriteLine($"  Record : {_menang}M {_seri}S {_kalah}K");
            Console.WriteLine($"  Gol    : {_golMasuk} masuk / {_golKemasukan} kemasukan");
            Console.WriteLine($"  Pemain : {_pemain.Count} orang");
        }

        public override string GetPeran()
        {
            return "Tim Piala Dunia";
        }

        // polymorphism: TerapkanTaktik() beda implementasi tiap kelas
        public void TerapkanTaktik()
        {
            Console.WriteLine($"\n  Tim {Nama} pakai formasi {_formasi}");
            foreach (var p in _pemain)
            {
                // polymorphism: panggil TerapkanTaktik tiap pemain yg punya interface ITaktik
                if (p is ITaktik pt)
                    pt.TerapkanTaktik();
            }
        }

        public void TampilDaftarPemain()
        {
            Console.WriteLine($"\n  Daftar Pemain {Nama}:");
            Console.WriteLine("  " + new string('-', 52));
            foreach (var p in _pemain)
            {
                Console.WriteLine($"  #{p.NomorPunggung,-3} {p.Nama,-22} {p.GetPeran(),-15} Rating: {p.HitungRating():F1}");
            }
            Console.WriteLine("  " + new string('-', 52));
        }

        public Pemain? TopSkor()
        {
            if (_pemain.Count == 0) return null;
            Pemain top = _pemain[0];
            foreach (var p in _pemain)
            {
                if (p.GolDicetak > top.GolDicetak)
                    top = p;
            }
            return top;
        }
    }
}
