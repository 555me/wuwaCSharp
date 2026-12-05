internal class LruNode<TK, TV> where TV : class
{
	public LruNode<TK, TV>? Prev;

	public LruNode<TK, TV>? Next;

	public int Count;

	public readonly TK Key;

	public readonly TV Value;

	public LruNode(TK key, TV value)
	{
		Key = key;
		Value = value;
	}
}
