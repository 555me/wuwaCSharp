using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IActorLookAtOtherActor : IActorLookAtLockable
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IActorLookAtOtherActor Instance;

	public override EActorLookAtMode Type => (EActorLookAtMode)Instance.Type;

	public override bool? Lock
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

	public virtual int ActorIndex => Instance.ActorIndex;

	public static IActorLookAtOtherActor Create(Aki.UniverseEditor.Interface.Fbs.Action.IActorLookAtOtherActor? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IActorLookAtOtherActor
		{
			Instance = instance.Value
		};
	}
}
