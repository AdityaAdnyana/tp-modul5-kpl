// See https://aka.ms/new-console-template for more information
using tpmodul5_103082400005;

public class Program
{
    public static void Main()
    {

        HaloGeneric<String>.SapaUser("Aditya");

        DataGeneric<String> dataGeneric = new("103082400005");
        dataGeneric.PrintData();
    }
}