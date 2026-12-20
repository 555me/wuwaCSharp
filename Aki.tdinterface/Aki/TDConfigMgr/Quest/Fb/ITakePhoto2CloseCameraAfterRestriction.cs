using Aki.UniverseEditor.Interface.Fbs.Quest;

namespace Aki.TDConfigMgr.Quest.Fb;

public class ITakePhoto2CloseCameraAfterRestriction : ITakePhoto2SuccessCameraBehaviorBase
{
	private Aki.UniverseEditor.Interface.Fbs.Quest.ITakePhoto2CloseCameraAfterRestriction Instance;

	public override ETakePhoto2SuccessCameraBehavior Type => (ETakePhoto2SuccessCameraBehavior)Instance.Type;

	public static ITakePhoto2CloseCameraAfterRestriction Create(Aki.UniverseEditor.Interface.Fbs.Quest.ITakePhoto2CloseCameraAfterRestriction? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ITakePhoto2CloseCameraAfterRestriction
		{
			Instance = instance.Value
		};
	}
}
