using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IBvbChangeHandCard : IBvbPlayerOperationType
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IBvbChangeHandCard Instance;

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

	public static IBvbChangeHandCard Create(Aki.UniverseEditor.Interface.Fbs.Action.IBvbChangeHandCard? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IBvbChangeHandCard
		{
			Instance = instance.Value
		};
	}
}
