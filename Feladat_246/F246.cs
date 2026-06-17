using BaseClasses;

namespace Feladat_246;

public class F246 : AbsztraktAllapot
{

    // Lehetseges allapotok
    // 1 - Zold
    // 2 - Piros
    // 0 - Ures
    private int[] _allapot = [1, 1, 1, 0, 0, 0, 0, 2, 2, 2];

    // BoardVisualizer miatt sajna kellett egy getter
    public int[] GetAllapot()
    {
        return _allapot;
    }
    private readonly int[] _celAllapot = [2, 2, 2, 0, 0, 0, 0, 1, 1, 1];

    private readonly (int, int)[] _lepesek =
    [
        (0, 1), (1, 0), (1, 2), (1, 3), (2, 1),
        (3, 1), (3, 5),
        (4, 5), (5, 3), (5, 4), (5, 6),
        (6, 5), (6, 8),
        (7, 8),
        (8, 6), (8, 7), (8, 9),
        (9, 8)
    ];
    public override bool AllapotE()
    {
        return true;
    }

    public override bool CelAllapotE()
    {
        for (int i = 0; i < _allapot.Length; i++)
        {
            if (_allapot[i] != _celAllapot[i]) return false;
        }

        return true;
    }

    public override int OperatorokSzama()
    {
        return _lepesek.Length;
    }

    public override bool SzuperOperator(int i)
    {
        if (i < 0 || i >= OperatorokSzama()) return false;
        (int honnan, int hova) lepes = _lepesek[i];
        return Op(lepes.honnan, lepes.hova);
    }

    private bool PreOp(int honnan, int hova)
    {
        if (_allapot[honnan] == 0 || _allapot[hova] != 0) return false;
        return true;
    }

    private bool Op(int honnan, int hova)
    {
        if (PreOp(honnan, hova))
        {
            _allapot[hova] = _allapot[honnan];
            _allapot[honnan] = 0;
            return true;
        }

        return false;
    }

    public override object Clone()
    {
        F246 klon = (F246)base.Clone();
        klon._allapot = (int[])_allapot.Clone();
        return klon;
    }

    public override bool Equals(object? a)
    {
        if (a is not F246 masik) return false;
        return _allapot.SequenceEqual(masik._allapot);
    }

    public override int GetHashCode()
    {
        // ReSharper disable once NonReadonlyMemberInGetHashCode
        return 7 + _allapot.Sum(a => 11 * a.GetHashCode());
    }

    public override string ToString()
    {
        return string.Join(", ", _allapot);
    }
}