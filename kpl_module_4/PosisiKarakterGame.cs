using System;

namespace kpl_module_4
{
    public class PosisiKarakterGame
    {
        public enum State { Berdiri, Jongkok, Tengkurap, Terbang }
        public enum Trigger { TombolS, TombolW, TombolX }

        public State currentState = State.Berdiri;

        public void ActivateTrigger(Trigger trigger)
        {
            if (trigger == Trigger.TombolS)
            {
                Console.WriteLine("tombol arah bawah ditekan");
            }
            if (trigger == Trigger.TombolW)
            {
                Console.WriteLine("tombol arah atas ditekan");
            }

            State previousState = currentState;

            switch (currentState)
            {
                case State.Berdiri:
                    if (trigger == Trigger.TombolS) currentState = State.Jongkok;
                    if (trigger == Trigger.TombolW) currentState = State.Terbang;
                    break;
                case State.Jongkok:
                    if (trigger == Trigger.TombolW) currentState = State.Berdiri;
                    if (trigger == Trigger.TombolS) currentState = State.Tengkurap;
                    break;
                case State.Tengkurap:
                    if (trigger == Trigger.TombolW) currentState = State.Jongkok;
                    break;
                case State.Terbang:
                    if (trigger == Trigger.TombolS) currentState = State.Berdiri;
                    if (trigger == Trigger.TombolX) currentState = State.Jongkok;
                    break;
            }

            if (currentState == State.Berdiri && previousState != State.Berdiri)
            {
                Console.WriteLine("posisi standby");
            }
            if (currentState == State.Tengkurap && previousState != State.Tengkurap)
            {
                Console.WriteLine("posisi istirahat");
            }
            if (previousState == State.Terbang && currentState == State.Jongkok)
            {
                Console.WriteLine("posisi landing");
            }
            if (previousState == State.Berdiri && currentState == State.Terbang)
            {
                Console.WriteLine("posisi take off");
            }
        }
    }
}
