using System.Text;

namespace AdventuresInAlgorithms;

public sealed record LinkedList<T>(T? Value, LinkedList<T>? Tail)
{
    public static LinkedList<T> Empty = new (default, null);
    public LinkedList<T> Push(T value) => new (value, this);
    public bool IsEmpty => this == Empty;
    public override string ToString()
    {
        var s = new StringBuilder();
        for (var list = this; !list.IsEmpty; list = list.Tail!)
        {
            s.Append(list.Value);
            s.Append(" ");
        }

        return s.ToString().Trim();
    }
    public LinkedList<T> Reverse()
    {
        var result = Empty;
        for (var list = this; !list.IsEmpty; list = list.Tail!)
        {
            result = result.Push(list.Value!);
        }

        return result;
    }
}
