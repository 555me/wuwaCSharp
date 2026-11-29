public class TrimLruNode<TK, TV> where TV : class
{
	public TrimLruNode<TK, TV>? Prev;

	public TrimLruNode<TK, TV>? Next;

	public int Count;

	public readonly TK Key;

	public readonly TV Value;

	public readonly int Size;

	public TrimLruNode(TK key, TV value, int size)
	{
		Key = key;
		Value = value;
		Size = size;
	}
}
