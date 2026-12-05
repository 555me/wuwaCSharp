public struct PropertyEntry<TV>(TV Value, bool IsDirty)
{
	public TV Value = Value;

	public bool IsDirty = IsDirty;
}
