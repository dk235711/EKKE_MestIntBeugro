namespace BaseClasses;

public class ACsillagKereso : GrafKereso
{
    private PriorityQueue<Node, int> Nyilt { get; } = new();
    private HashSet<Node> Meglatogatott { get; } = new();

    public override Node? Kereses()
    {
        while (Nyilt.Count != 0)
        {
            // Mindig a legkisebb ertekut vesszuk ki
            Node n = Nyilt.Dequeue();

            if (n.TerminalisNodeE()) return n;

            foreach (var ujNode in n.Kiterjesztes())
            {
                if (Meglatogatott.Add(ujNode))
                {
                    int g = ujNode.Melyseg; // megtett ut
                    int h = ujNode.GetAllapot().Heurisztika(); // becsult ut
                    Nyilt.Enqueue(ujNode, g + h);
                }
            }
        }

        return null;
    }

    public ACsillagKereso(Node startNode) : base(startNode)
    {
        int f = 0 + StartNode.GetAllapot().Heurisztika();
        Nyilt.Enqueue(StartNode, f);
    }
}