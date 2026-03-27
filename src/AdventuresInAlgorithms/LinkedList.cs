namespace AdventuresInAlgorithms;

public sealed record LinkedList<T>(T? Value, LinkedList<T>? Tail)
{
    public static LinkedList<T> Empty = new (default, null);
    public LinkedList<T> Push(T value) => new (value, this);
    public bool IsEmpty => this == Empty;
    public override string ToString()
    {
        var s = "";
        for (var list = this; !list.IsEmpty; list = list.Tail!)
        {
            s += list.Value + " ";
        }

        return s;
    }
}
