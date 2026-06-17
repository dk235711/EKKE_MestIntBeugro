using BaseClasses;

namespace Feladat_11;

internal static class Program
{
    private static void Main()
    {
        Node kezdoNode = new Node(new F11());
        // GrafKereso kereso = new SzelessegiKereses(kezdoNode);
        GrafKereso kereso = new ACsillagKereso(kezdoNode);
        var eredmeny = kereso.Kereses();
        GrafKereso.MegoldasKiirasa(eredmeny);
    }
}