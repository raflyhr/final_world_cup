# Sistem Manajemen Piala Dunia 2026

Aplikasi konsol C# untuk mensimulasikan pertandingan Piala Dunia sekaligus mendemonstrasikan penerapan empat pilar *Object-Oriented Programming* (OOP): abstraction, encapsulation, inheritance, dan polymorphism.

## Fitur

- Mengelola data tim dan pemain Piala Dunia.
- Mendukung posisi pemain penyerang, kiper, bek tengah, dan bek sayap.
- Menampilkan daftar pemain, statistik, rating, serta pencetak gol terbanyak tiap tim.
- Menerapkan taktik berbeda untuk tim dan setiap posisi pemain.
- Mensimulasikan pertandingan final Argentina vs Prancis dengan skor, highlight, dan pencetak gol acak.
- Memvalidasi nomor punggung pemain (1--99), usia pemain (15--45 tahun), serta jumlah maksimum pemain dalam satu tim (23 pemain).

## Konsep OOP

| Konsep | Implementasi |
| --- | --- |
| **Abstraction** | `Peserta` adalah abstract class yang menjadi dasar untuk `Tim` dan `Pemain`. |
| **Encapsulation** | Data internal seperti gol, assist, usia, dan daftar pemain disimpan sebagai field private dan diakses melalui property atau method. |
| **Inheritance** | `Pemain` dan `Tim` mewarisi `Peserta`; `Penyerang`, `Kiper`, dan `Bek` mewarisi `Pemain`. |
| **Polymorphism** | Method `Aksi()`, `HitungRating()`, dan `TampilStatistik()` dioverride sesuai posisi pemain. Interface `ITaktik` diterapkan oleh tim dan pemain. |

## Struktur Proyek

```text
final_pemrograman/
├── README.md
└── PialaDunia/
    ├── Program.cs                 # Titik masuk dan demonstrasi aplikasi
    ├── PialaDunia.csproj          # Konfigurasi proyek .NET 8
    ├── Interfaces/
    │   └── ITaktik.cs             # Interface taktik dan performa
    └── Models/
        ├── Peserta.cs             # Abstract class peserta
        ├── Pemain.cs              # Model dasar pemain
        ├── PosisiPemain.cs        # Penyerang, Kiper, dan Bek
        ├── Tim.cs                 # Model tim nasional
        └── Pertandingan.cs        # Simulasi pertandingan
```

## Prasyarat

- [.NET SDK 8.0](https://dotnet.microsoft.com/download/dotnet/8.0) atau versi yang kompatibel.

Periksa instalasi .NET dengan perintah berikut:

```bash
dotnet --version
```

## Cara Menjalankan

Jalankan perintah berikut dari folder root proyek:

```bash
dotnet run --project PialaDunia/PialaDunia.csproj
```

Atau masuk ke folder proyek terlebih dahulu:

```bash
cd PialaDunia
dotnet run
```

## Alur Aplikasi

1. Membuat tim Argentina dan Prancis beserta pemainnya.
2. Menampilkan contoh abstraction, encapsulation, dan inheritance.
3. Menampilkan polymorphism melalui aksi pemain, penerapan taktik, dan perhitungan rating berdasarkan posisi.
4. Menjalankan simulasi pertandingan final di MetLife Stadium, New Jersey.
5. Menampilkan hasil, statistik tim, dan top skor dari masing-masing tim.

## Kelas Utama

| Kelas | Tanggung jawab |
| --- | --- |
| `Peserta` | Kontrak dasar peserta dengan nama, negara, informasi, dan peran. |
| `Pemain` | Menyimpan data dan statistik dasar pemain, seperti nomor punggung, usia, gol, assist, serta nilai pasar. |
| `Penyerang` | Menghitung rating berdasarkan gol, assist, dan tembakan. |
| `Kiper` | Menghitung rating berdasarkan penyelamatan, kebobolan, dan clean sheet. |
| `Bek` | Menghitung rating berdasarkan tekel, intersep, gol, dan assist. |
| `Tim` | Menyimpan skuad, formasi, poin, rekor pertandingan, dan top skor. |
| `Pertandingan` | Menjalankan simulasi skor, highlight, dan pembaruan statistik pertandingan. |

## Catatan

Hasil simulasi dapat berbeda setiap aplikasi dijalankan karena skor, highlight pertandingan, dan pembagian gol ditentukan secara acak menggunakan `Random`.
