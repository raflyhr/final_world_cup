namespace PialaDunia.Interfaces
{
    // interface buat taktik tim / pemain
    public interface ITaktik
    {
        void TerapkanTaktik();
        string NamaTaktik { get; }
    }

    // interface buat ngitung performa pemain
    public interface IPerforma
    {
        double HitungRating();
        void TampilStatistik();
    }
}
