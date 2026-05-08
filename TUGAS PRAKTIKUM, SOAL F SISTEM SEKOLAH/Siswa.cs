using System;

namespace TUGAS_PRAKTIKUM__SOAL_F_SISTEM_SEKOLAH
{
    public class Siswa : Orang
    {
        public string Kelas { get; set; }

        public Siswa(string nama, int umur, string kelas)
            : base(nama, umur)
        {
            Kelas = kelas;
        }

        public void Belajar()
        {
            Console.WriteLine($"{Nama} sedang belajar");
        }

        public override void Aktivitas()
        {
            Console.WriteLine($"{Nama} sedang mengikuti pelajaran di kelas {Kelas}");
        }

        public override void InfoOrang()
        {
            base.InfoOrang();
            Console.WriteLine($"Kelas : {Kelas}");
        }
    }
}
