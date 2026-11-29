using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IActorLookAtTalkerData : IActorLookAtLockable
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IActorLookAtTalkerData Instance;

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

	public static IActorLookAtTalkerData Create(Aki.UniverseEditor.Interface.Fbs.Action.IActorLookAtTalkerData? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IActorLookAtTalkerData
		{
			Instance = instance.Value
		};
	}
}
