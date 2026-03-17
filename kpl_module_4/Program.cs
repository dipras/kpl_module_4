using System;
using kpl_module_4;

namespace kpl_module_4
{
    class Program
    {
        static void Main(string[] args)
        {
            KodeBuah kodeBuah = new KodeBuah();
            Console.WriteLine("Kode buah Alpukat: " + kodeBuah.getKodeBuah(KodeBuah.Buah.Alpukat));

            PosisiKarakterGame posisiKarakterGame = new PosisiKarakterGame();
            Console.WriteLine("State awal: " + posisiKarakterGame.currentState);

            posisiKarakterGame.ActivateTrigger(PosisiKarakterGame.Trigger.TombolW); // Berdiri -> Terbang (NIM % 3 == 0 (TombolW output), NIM % 3 == 2 (Take Off output))
            Console.WriteLine("State saat ini: " + posisiKarakterGame.currentState);

            posisiKarakterGame.ActivateTrigger(PosisiKarakterGame.Trigger.TombolX); // Terbang -> Jongkok (NIM % 3 == 2 (Landing output))
            Console.WriteLine("State saat ini: " + posisiKarakterGame.currentState);

            posisiKarakterGame.ActivateTrigger(PosisiKarakterGame.Trigger.TombolS); // Jongkok -> Tengkurap (NIM % 3 == 1 (Istirahat output))
            Console.WriteLine("State saat ini: " + posisiKarakterGame.currentState);

            posisiKarakterGame.ActivateTrigger(PosisiKarakterGame.Trigger.TombolW); // Tengkurap -> Jongkok
            Console.WriteLine("State saat ini: " + posisiKarakterGame.currentState);

            posisiKarakterGame.ActivateTrigger(PosisiKarakterGame.Trigger.TombolW); // Jongkok -> Berdiri (NIM % 3 == 1 (Standby output))
            Console.WriteLine("State saat ini: " + posisiKarakterGame.currentState);

            posisiKarakterGame.ActivateTrigger(PosisiKarakterGame.Trigger.TombolS); // Berdiri -> Jongkok
            Console.WriteLine("State saat ini: " + posisiKarakterGame.currentState);
        }
    }
}
