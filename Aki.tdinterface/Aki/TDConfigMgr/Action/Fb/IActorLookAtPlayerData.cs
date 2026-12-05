using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IActorLookAtPlayerData : IActorLookAtLockable
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IActorLookAtPlayerData Instance;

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

	public static IActorLookAtPlayerData Create(Aki.UniverseEditor.Interface.Fbs.Action.IActorLookAtPlayerData? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IActorLookAtPlayerData
		{
			Instance = instance.Value
		};
	}
}
