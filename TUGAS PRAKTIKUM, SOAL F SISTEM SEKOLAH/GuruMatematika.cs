using System;

namespace TUGAS_PRAKTIKUM__SOAL_F_SISTEM_SEKOLAH
{
    public class GuruMatematika : Guru
    {
        public GuruMatematika(string nama, int umur)
            : base(nama, umur, "Matematika")
        {
        }

        public void MengajarHitung()
        {
            Console.WriteLine($"{Nama} mengajarkan perhitungan matematika, materi kalkulus");
        }

        public override void Aktivitas()
        {
            Console.WriteLine($"{Nama} sedang mengajar Matematika");
        }
    }
}
