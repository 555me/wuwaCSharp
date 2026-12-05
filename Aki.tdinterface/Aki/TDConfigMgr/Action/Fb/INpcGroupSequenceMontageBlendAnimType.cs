using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class INpcGroupSequenceMontageBlendAnimType : INpcGroupSequenceBlendAnimTypeBase
{
	private Aki.UniverseEditor.Interface.Fbs.Action.INpcGroupSequenceMontageBlendAnimType Instance;

	public override ENpcGroupSequenceBlendAnimType Type => (ENpcGroupSequenceBlendAnimType)Instance.Type;

	public virtual int MontageId => Instance.MontageId;

	public static INpcGroupSequenceMontageBlendAnimType Create(Aki.UniverseEditor.Interface.Fbs.Action.INpcGroupSequenceMontageBlendAnimType? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new INpcGroupSequenceMontageBlendAnimType
		{
			Instance = instance.Value
		};
	}
}
