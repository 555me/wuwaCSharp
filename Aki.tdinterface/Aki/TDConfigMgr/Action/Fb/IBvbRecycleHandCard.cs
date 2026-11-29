using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IBvbRecycleHandCard : IBvbPlayerOperationType
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IBvbRecycleHandCard Instance;

	public override EBvbPlayerOperationType Type => (EBvbPlayerOperationType)Instance.Type;

	public virtual int? HandCardIndex
	{
		get
		{
			if ((Instance.NullMask & 1) == 0)
			{
				return null;
			}
			return Instance.HandCardIndex;
		}
	}

	public static IBvbRecycleHandCard Create(Aki.UniverseEditor.Interface.Fbs.Action.IBvbRecycleHandCard? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IBvbRecycleHandCard
		{
			Instance = instance.Value
		};
	}
}
