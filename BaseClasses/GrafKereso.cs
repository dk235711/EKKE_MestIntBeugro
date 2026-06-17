namespace BaseClasses;

/// <summary>
/// Minden grafkereso algoritmus ose.
/// A grafkeresoknek csak a Kereses metodust kell megvalositaniuk.
/// </summary>
public abstract class GrafKereso(Node startNode)
{
    protected Node StartNode { get; } = startNode;

    /// <summary>
    /// Ha van megoldas, azaz olyan ut az allapotter-grafban,
    /// ami a StartNode-bol egy terminalis node-ba vezet,
    /// akkor visszaad egy megoldast, egyebkent null.
    /// A megoldast egy terminalis node-kent adja vissza.
    /// Ezen csucs Szulo referenciain vegig haladva adodik
    /// a megoldas forditott sorrendben.
    /// </summary>
    /// <returns>
    /// Node terminalisNode, ha van megoldas, egyebkent null
    /// </returns>
    public abstract Node? Kereses();

    /// <summary>
    /// Kiiratja a megoldast a terminalis node alapjan.
    /// A node-ok sorrendjet megforditja, hogy helyesen tudjon vegig haladni.
    /// Ha a node null, akkor kiirja, hogy nincs megoldas.
    /// </summary>
    /// <param name="terminalisNode"></param>
    public static void MegoldasKiirasa(Node? terminalisNode)
    {
        if (terminalisNode is null)
        {
            Console.WriteLine("Nincs megoldas");
            return;
        }

        Stack<Node> megoldas = new();
        var aktNode = terminalisNode;
        while (aktNode is not null)
        {
            megoldas.Push(aktNode);
            aktNode = aktNode.Szulo;
        }

        foreach (var node in megoldas) Console.WriteLine(node);
    }
}