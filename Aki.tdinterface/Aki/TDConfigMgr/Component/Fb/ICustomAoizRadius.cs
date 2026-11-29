using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class ICustomAoizRadius
{
	private Aki.UniverseEditor.Interface.Fbs.Component.ICustomAoizRadius Instance;

	public virtual int? Up
	{
		get
		{
			if ((Instance.NullMask & 1) == 0)
			{
				return null;
			}
			return Instance.Up;
		}
	}

	public virtual int? Down
	{
		get
		{
			if ((Instance.NullMask & 2) == 0)
			{
				return null;
			}
			return Instance.Down;
		}
	}

	public static ICustomAoizRadius Create(Aki.UniverseEditor.Interface.Fbs.Component.ICustomAoizRadius? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ICustomAoizRadius
		{
			Instance = instance.Value
		};
	}
}
