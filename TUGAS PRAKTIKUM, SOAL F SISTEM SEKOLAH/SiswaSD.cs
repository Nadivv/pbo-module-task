using System;

namespace TUGAS_PRAKTIKUM__SOAL_F_SISTEM_SEKOLAH
{
    public class SiswaSD : Siswa
    {
        public SiswaSD(string nama, int umur, string kelas)
            : base(nama, umur, kelas)
        {
        }

        public void Main()
        {
            Console.WriteLine($"{Nama} sedang bermain");
        }

        public override void Aktivitas()
        {
            Console.WriteLine($"{Nama} belajar dan bermain di SD");
        }
    }
}
