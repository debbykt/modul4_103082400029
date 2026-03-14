using System;
using System.Collections.Generic;
using System.Text;

namespace modul4_103082400029
{
    internal class PosisiKarakterGame
    {
        public enum State
        {
            Berdiri,
            Jongkok,
            Tengkurap,
            Terbang
        }

        State state_saat_ini;

        public PosisiKarakterGame()
        {
            state_saat_ini = State.Berdiri;
            Console.WriteLine("State awal : Berdiri");
        }

        public void TombolS()
        {
            if (state_saat_ini == State.Berdiri)
            {
                state_saat_ini = State.Jongkok;
                Console.WriteLine("Posisi jongkok");
            }
            else if (state_saat_ini == State.Terbang)
            {
                state_saat_ini = State.Jongkok;
                Console.WriteLine("Posisi landing");
            }
        }

        public void TombolW()
        {
            if (state_saat_ini == State.Jongkok)
            {
                state_saat_ini = State.Berdiri;
                Console.WriteLine("Posisi berdiri");
            }
            else if (state_saat_ini == State.Berdiri)
            {
                state_saat_ini = State.Terbang;
                Console.WriteLine("Posisi take off");
            }
        }

        public void TombolX()
        {
            if (state_saat_ini == State.Jongkok)
            {
                state_saat_ini = State.Tengkurap;
                Console.WriteLine("Posisi tengkurap");
            }
        }
    }
}
