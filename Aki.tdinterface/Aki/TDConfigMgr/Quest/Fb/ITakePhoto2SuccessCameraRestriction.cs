using Aki.UniverseEditor.Interface.Fbs.Quest;

namespace Aki.TDConfigMgr.Quest.Fb;

public class ITakePhoto2SuccessCameraRestriction
{
	private Aki.UniverseEditor.Interface.Fbs.Quest.ITakePhoto2SuccessCameraRestriction Instance;

	public virtual int RevealEntityId => Instance.RevealEntityId;

	public virtual string RevealTriggerState => Instance.RevealTriggerState;

	public virtual float DurationAfterRevealStart => Instance.DurationAfterRevealStart;

	public static ITakePhoto2SuccessCameraRestriction Create(Aki.UniverseEditor.Interface.Fbs.Quest.ITakePhoto2SuccessCameraRestriction? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ITakePhoto2SuccessCameraRestriction
		{
			Instance = instance.Value
		};
	}
}
