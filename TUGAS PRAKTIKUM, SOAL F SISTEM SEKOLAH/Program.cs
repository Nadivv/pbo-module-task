using System;

namespace TUGAS_PRAKTIKUM__SOAL_F_SISTEM_SEKOLAH
{
    class Program
    {
        static void Main(string[] args)
        {
            Sekolah sekolah = new Sekolah();

            SiswaSD siswaSD = new SiswaSD("Hafiz", 10, "5 SD");
            SiswaSMA siswaSMA = new SiswaSMA("Nadiv", 17, "12 SMA");

            GuruMatematika guruMtk = new GuruMatematika("Bu Miarsi", 55);
            GuruBahasa guruBahasa = new GuruBahasa("Bu Indra", 34);

            sekolah.TambahOrang(siswaSD);
            sekolah.TambahOrang(siswaSMA);
            sekolah.TambahOrang(guruMtk);
            sekolah.TambahOrang(guruBahasa);

            sekolah.DaftarOrang();

            Console.WriteLine("=== POLYMORPHISM ===");

            Orang o1 = siswaSD;
            Orang o2 = guruMtk;

            o1.Aktivitas();
            o2.Aktivitas();

            Console.WriteLine();

            Console.WriteLine("=== METHOD KHUSUS ===");

            siswaSD.Main();
            siswaSMA.UjianNasional();

            guruMtk.MengajarHitung();
            guruBahasa.MengajarBahasa();

            Console.ReadLine();
        }
    }
}