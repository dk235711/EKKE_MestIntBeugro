namespace BaseClasses;

public abstract class AbsztraktAllapot : ICloneable
{
    public virtual int Heurisztika()
    {
        return 1;
    }

    public abstract bool AllapotE();
    public abstract bool CelAllapotE();
    public abstract int OperatorokSzama();
    public abstract bool SzuperOperator(int i);

    // Shallow Copy - ref. tipusu allapotok eseten mindenkepp felul kell irni
    public virtual object Clone()
    {
        return MemberwiseClone();
    }
}