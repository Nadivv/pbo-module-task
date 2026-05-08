using System;

namespace TUGAS_PRAKTIKUM__SOAL_F_SISTEM_SEKOLAH
{
    class GuruBahasa : Guru
    {
        public GuruBahasa(string nama, int umur)
            : base(nama, umur, "Bahasa")
        {
        }

        public void MengajarBahasa()
        {
            Console.WriteLine($"{Nama} mengajarkan pelajaran bahasa di kelas 9C");
        }

        public override void Aktivitas()
        {
            Console.WriteLine($"{Nama} mengajarkan pelajaran bahasa");
        }
    }
}
