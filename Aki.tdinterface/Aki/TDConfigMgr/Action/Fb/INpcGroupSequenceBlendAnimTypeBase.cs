using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class INpcGroupSequenceBlendAnimTypeBase
{
	private Aki.UniverseEditor.Interface.Fbs.Action.INpcGroupSequenceBlendAnimTypeBase Instance;

	public virtual ENpcGroupSequenceBlendAnimType Type => (ENpcGroupSequenceBlendAnimType)Instance.Type;

	public static INpcGroupSequenceBlendAnimTypeBase Create(Aki.UniverseEditor.Interface.Fbs.Action.INpcGroupSequenceBlendAnimTypeBase? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new INpcGroupSequenceBlendAnimTypeBase
		{
			Instance = instance.Value
		};
	}
}
