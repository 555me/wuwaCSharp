using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IActorLookAtEmptyData : IActorLookAtLockable
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IActorLookAtEmptyData Instance;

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

	public static IActorLookAtEmptyData Create(Aki.UniverseEditor.Interface.Fbs.Action.IActorLookAtEmptyData? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IActorLookAtEmptyData
		{
			Instance = instance.Value
		};
	}
}
