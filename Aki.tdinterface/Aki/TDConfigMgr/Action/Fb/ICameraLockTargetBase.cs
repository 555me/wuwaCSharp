using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class ICameraLockTargetBase
{
	private Aki.UniverseEditor.Interface.Fbs.Action.ICameraLockTargetBase Instance;

	public virtual ECameraLockTargetType Type => (ECameraLockTargetType)Instance.Type;

	public virtual bool? IsDisableSoftLock
	{
		get
		{
			if ((Instance.NullMask & 1) == 0)
			{
				return null;
			}
			return Instance.IsDisableSoftLock;
		}
	}

	public static ICameraLockTargetBase Create(Aki.UniverseEditor.Interface.Fbs.Action.ICameraLockTargetBase? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ICameraLockTargetBase
		{
			Instance = instance.Value
		};
	}
}
