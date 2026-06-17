using System.Linq;


namespace BaseClasses;

public class SzelessegiKereses : GrafKereso
{
    private Queue<Node> Nyilt { get; } = new();
    private HashSet<Node> Meglatogatott { get; } = new();
    public SzelessegiKereses(Node startNode) : base(startNode)
    {
        Nyilt.Enqueue(StartNode);
        Meglatogatott.Add(StartNode);

    }

    public override Node? Kereses()
    {
        while (Nyilt.Count != 0)
        {
            var n = Nyilt.Dequeue();

            if (n.TerminalisNodeE()) return n;

            foreach (var node in n.Kiterjesztes().Where(node => Meglatogatott.Add(node)))
            {
                Nyilt.Enqueue(node);
            }
        }

        return null;
    }
}