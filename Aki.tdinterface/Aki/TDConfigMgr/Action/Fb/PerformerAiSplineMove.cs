using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class PerformerAiSplineMove : ActionParams
{
	private IPerformerAiSplineMove Instance;

	public virtual int? SplineEntityId
	{
		get
		{
			if ((Instance.NullMask & 1) == 0)
			{
				return null;
			}
			return Instance.SplineEntityId;
		}
	}

	public static PerformerAiSplineMove Create(IPerformerAiSplineMove? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new PerformerAiSplineMove
		{
			Instance = instance.Value
		};
	}
}
