using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class ISwitchDataLayersTransitionWithSequence : ISwitchDataLayersTransitionType
{
	private Aki.UniverseEditor.Interface.Fbs.Action.ISwitchDataLayersTransitionWithSequence Instance;

	public override ESwitchDataLayersTransitionType Type => (ESwitchDataLayersTransitionType)Instance.Type;

	public virtual string SequencePath => Instance.SequencePath;

	public virtual string? SeqMarkBeforeModifyMat => Instance.SeqMarkBeforeModifyMat;

	public static ISwitchDataLayersTransitionWithSequence Create(Aki.UniverseEditor.Interface.Fbs.Action.ISwitchDataLayersTransitionWithSequence? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ISwitchDataLayersTransitionWithSequence
		{
			Instance = instance.Value
		};
	}
}
