using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class IItemLockingConfig
{
	private Aki.UniverseEditor.Interface.Fbs.Component.IItemLockingConfig Instance;

	public virtual string EffectPath => Instance.EffectPath;

	public virtual ETeleControlLockingPerform? TeleControlPerform
	{
		get
		{
			if ((Instance.NullMask & 1) == 0)
			{
				return null;
			}
			return (ETeleControlLockingPerform)Instance.TeleControlPerform;
		}
	}

	public static IItemLockingConfig Create(Aki.UniverseEditor.Interface.Fbs.Component.IItemLockingConfig? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IItemLockingConfig
		{
			Instance = instance.Value
		};
	}
}
