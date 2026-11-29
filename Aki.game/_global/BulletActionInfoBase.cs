using System;

public class BulletActionInfoBase
{
	public readonly EBulletAction Type;

	public bool IsInPool;

	public int Index;

	public BulletActionInfoBase(EBulletAction type)
	{
		Type = type;
	}

	public virtual void Clear()
	{
		Log.Instance.Error((ELogModule)74, (ELogAuthor)17, "BulletActionInfo need override clear()", default(ReadOnlySpan<(string, object)>));
	}
}
