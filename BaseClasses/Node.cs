namespace BaseClasses;

public class Node
{
    private readonly AbsztraktAllapot _allapot;
    public int Melyseg { get; }
    public Node? Szulo { get; }

    public Node(AbsztraktAllapot kezdoAllapot)
    {
        _allapot = kezdoAllapot;
        Melyseg = 0;
        Szulo = null;
    }

    private Node(Node szulo)
    {
        _allapot = (AbsztraktAllapot)szulo._allapot.Clone();
        Melyseg = szulo.Melyseg + 1;
        Szulo = szulo;
    }

    public AbsztraktAllapot GetAllapot()
    {
        return _allapot;
    }
    public bool TerminalisNodeE()
    {
        return _allapot.CelAllapotE();
    }

    private int OperatorokSzama()
    {
        return _allapot.OperatorokSzama();
    }

    private bool SzuperOperator(int i)
    {
        return _allapot.SzuperOperator(i);
    }

    public override bool Equals(object? obj)
    {
        if (obj is null) return false;
        return _allapot.Equals(((Node)obj)._allapot);
    }

    public override int GetHashCode()
    {
        return _allapot.GetHashCode();
    }

    public override string? ToString()
    {
        return _allapot.ToString();
    }

    public List<Node> Kiterjesztes()
    {
        List<Node> ujCsucsok = [];
        for (int i = 0; i < OperatorokSzama(); i++)
        {
            Node ujNode = new(this);
            if (ujNode.SzuperOperator(i)) ujCsucsok.Add(ujNode);
        }
        return ujCsucsok;
    }
}