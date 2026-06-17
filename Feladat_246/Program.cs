using BaseClasses;

namespace Feladat_246;

internal static class Program
{
    private static void Main()
    {
        Node kezdoNode = new Node(new F246());
        GrafKereso kereso = new SzelessegiKereses(kezdoNode);
        var eredmeny = kereso.Kereses();
        GrafKereso.MegoldasKiirasa(eredmeny);

        Console.ReadKey();

        Stack<Node> path = new();
        var curr = eredmeny;
        while (curr != null)
        {
            path.Push(curr);
            curr = curr.Szulo;
        }

        foreach (var node in path)
        {
            if (node.GetAllapot() is not F246 n) continue;
            BoardVisualizer.Render(n.GetAllapot());
            Thread.Sleep(100);
        }

    }
}