using PialaDunia.Interfaces;

namespace PialaDunia.Models
{
    // Abstraction: kelas abstrak yg jadi dasar pemain dan tim
    // gabisa di-instansiasi langsung
    public abstract class Peserta
    {
        public string Nama { get; protected set; }
        public string Negara { get; protected set; }

        protected Peserta(string nama, string negara)
        {
            Nama = nama;
            Negara = negara;
        }

        // method abstract wajib diimplementasi di kelas turunan
        public abstract void TampilInfo();
        public abstract string GetPeran();

        public void Perkenalan()
        {
            Console.WriteLine($"  Nama   : {Nama}");
            Console.WriteLine($"  Negara : {Negara}");
            Console.WriteLine($"  Peran  : {GetPeran()}");
        }
    }
}
