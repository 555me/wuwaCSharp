public abstract class UiAnsContextBase
{
	public int ExistCount;

	public int CacheCount;

	public abstract bool IsEqual(UiAnsContextBase inAnsContext);

	public virtual bool IsValid()
	{
		return true;
	}
}
