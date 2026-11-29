using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class IComponentBase
{
	private Aki.UniverseEditor.Interface.Fbs.Component.IComponentBase Instance;

	public virtual bool? Disabled
	{
		get
		{
			if ((Instance.NullMask & 1) == 0)
			{
				return null;
			}
			return Instance.Disabled;
		}
	}

	public virtual bool? EdIsLocked => null;

	public static IComponentBase Create(Aki.UniverseEditor.Interface.Fbs.Component.IComponentBase? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IComponentBase
		{
			Instance = instance.Value
		};
	}
}
