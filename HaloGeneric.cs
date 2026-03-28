using System;
using System.Collections.Generic;
using System.Text;

namespace tpmodul5_103082400005
{
    internal class HaloGeneric<T>
    {
        public HaloGeneric() { }

        public static void SapaUser(T x)
        {
            Console.WriteLine("Halo user" + x);
        }
    }
}
