using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IActorLookAtEntityData : IActorLookAtLockable
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IActorLookAtEntityData Instance;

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

	public virtual int EntityId => Instance.EntityId;

	public static IActorLookAtEntityData Create(Aki.UniverseEditor.Interface.Fbs.Action.IActorLookAtEntityData? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IActorLookAtEntityData
		{
			Instance = instance.Value
		};
	}
}
