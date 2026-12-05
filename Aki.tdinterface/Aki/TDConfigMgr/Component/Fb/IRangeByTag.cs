using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class IRangeByTag
{
	private Aki.UniverseEditor.Interface.Fbs.Component.IRangeByTag Instance;

	public virtual int Tag => Instance.Tag;

	public virtual float Range => Instance.Range;

	public virtual float? ExitRange
	{
		get
		{
			if ((Instance.NullMask & 1) == 0)
			{
				return null;
			}
			return Instance.ExitRange;
		}
	}

	public static IRangeByTag Create(Aki.UniverseEditor.Interface.Fbs.Component.IRangeByTag? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IRangeByTag
		{
			Instance = instance.Value
		};
	}
}
