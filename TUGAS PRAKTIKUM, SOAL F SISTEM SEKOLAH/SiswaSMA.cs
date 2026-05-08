using System;

namespace TUGAS_PRAKTIKUM__SOAL_F_SISTEM_SEKOLAH
{
    public class SiswaSMA : Siswa
    {
        public SiswaSMA(string nama, int umur, string kelas)
            : base(nama, umur, kelas)
        {
        }

        public void UjianNasional()
        {
            Console.WriteLine($"{Nama} sedang mengikuti ujian nasional");
        }

        public override void Aktivitas()
        {
            Console.WriteLine($"{Nama} sedang belajar untuk ujian SMA");
        }
    }
}
