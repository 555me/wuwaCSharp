using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class ILockConfig
{
	private Aki.UniverseEditor.Interface.Fbs.Component.ILockConfig Instance;

	public virtual bool IsInitLock => Instance.IsInitLock;

	public virtual ELockType? LockType
	{
		get
		{
			if ((Instance.NullMask & 1) == 0)
			{
				return null;
			}
			return (ELockType)Instance.LockType;
		}
	}

	public static ILockConfig Create(Aki.UniverseEditor.Interface.Fbs.Component.ILockConfig? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ILockConfig
		{
			Instance = instance.Value
		};
	}
}
