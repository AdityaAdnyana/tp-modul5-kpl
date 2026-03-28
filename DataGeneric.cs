using System;
using System.Collections.Generic;
using System.Text;

namespace tpmodul5_103082400005
{
    internal class DataGeneric<T>
    {
        T data;

        public DataGeneric(T data)
        {
            this.data = data;
        }

        public void PrintData()
        {
            T y = data;
            Console.WriteLine("Data yang tersimpan adalah: " + y);
        }
    }
}
