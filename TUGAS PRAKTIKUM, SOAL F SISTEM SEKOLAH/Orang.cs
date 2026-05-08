using System;

namespace TUGAS_PRAKTIKUM__SOAL_F_SISTEM_SEKOLAH
{
    public class Orang
    {
        public string Nama { get; set; }
        public int Umur { get; set; }

        public Orang(string nama, int umur)
        {
            Nama = nama;
            Umur = umur;
        }

        public virtual void Aktivitas()
        {
            Console.WriteLine($"{Nama} sedang beraktivitas");
        }

            public virtual void InfoOrang()
            {
                Console.WriteLine($"Nama : {Nama}");
                Console.WriteLine($"Umur : {Umur}");
            }
    }
};
