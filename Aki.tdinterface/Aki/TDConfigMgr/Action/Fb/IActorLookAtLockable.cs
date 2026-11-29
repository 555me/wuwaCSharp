using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IActorLookAtLockable : IActorLookAtData
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IActorLookAtLockable Instance;

	public override EActorLookAtMode Type => (EActorLookAtMode)Instance.Type;

	public virtual bool? Lock
	{
		get
		{
			if ((Instance.NullMask & 1) == 0)
			{
				return null;
			}
			return Instance.Lock;
		}
	}

	public static IActorLookAtLockable Create(Aki.UniverseEditor.Interface.Fbs.Action.IActorLookAtLockable? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IActorLookAtLockable
		{
			Instance = instance.Value
		};
	}
}
