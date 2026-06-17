using BaseClasses;

namespace Feladat_11;

public class F11 : AbsztraktAllapot
{
    // Forditva taroljuk a kezdeti es a celallapotot is, hogy
    // az Array.Reverse jol hasznalhato legyen
    private int[] _allapot = [14, 9, 6, 15, 10, 7, 3, 13, 2, 11, 8, 5, 4, 1, 12];
    private readonly int[] _celAllapot = [1, 2, 3, 4, 5, 6, 7, 8, 9, 10, 11, 12, 13, 14, 15];
    // private Random _random = new();

    // public bool RandomCsere()
    // {   
    //     var darabCserel = _random.Next(2, 9);
    //     Console.WriteLine($"A cserelendo darabok szama {darabCserel}");
    //     int[] temp = new int[darabCserel];
    //     for (int i = 0; i < darabCserel; i++)
    //     {
    //         temp[i] = _allapot[_allapot.Length - 1 - i];
    //     }
    //     
    //     for (int i = darabCserel - 1; i >= 0; i--)
    //     {
    //         _allapot[_allapot.Length - 1 - i] = temp[darabCserel - 1 - i];
    //     }
    //     return true;
    // }

    public override int Heurisztika()
    {
        int h = 0;
        for (int i = 0; i < _allapot.Length - 1; i++)
        {
            // Ha nem egymasutani szamok, akkor noveljuk a h-t
            if (Math.Abs(_allapot[i] - _allapot[i + 1]) != 1) h++;
        }
        // Ha az utolso korong nem a legnagyobb, az is egy tores
        if (_allapot[^1] != _allapot.Length) h++;
        return h;
    }
    
    public override bool AllapotE()
    {
        // Minden ervenyes operacio valid Allapotot eredmenyez
        return true;
    }

    public override bool CelAllapotE()
    {
        return _allapot.SequenceEqual(_celAllapot);
    }

    public override int OperatorokSzama() => _allapot.Length - 1;

    public override bool SzuperOperator(int i)
    {
        if (i < 0 || i >= OperatorokSzama()) return false;
        var darab = i + 2;
        Array.Reverse(_allapot, 0, darab);
        return AllapotE();
    }

    public override object Clone()
    {
        F11 klon = (F11)base.Clone();
        klon._allapot = (int[])_allapot.Clone();
        return klon;
    }
    
    public override bool Equals(object? a)
    {
        if (a is not F11 masik) return false;
        return _allapot.SequenceEqual(masik._allapot);
    }

    public override int GetHashCode()
    {
        HashCode hash = new HashCode();
        // ReSharper disable once NonReadonlyMemberInGetHashCode
        foreach (var item in _allapot)
        {
            hash.Add(item);
        }

        return hash.ToHashCode();
    }

    public override string ToString()
    {
        return string.Join("\n", _allapot.Reverse()) + "\n----------------------";
    }
}