using Aki.UniverseEditor.Interface.Fbs.Quest;

namespace Aki.TDConfigMgr.Quest.Fb;

public class ITakePhoto2CloseCameraAfterFinishActions : ITakePhoto2SuccessCameraBehaviorBase
{
	private Aki.UniverseEditor.Interface.Fbs.Quest.ITakePhoto2CloseCameraAfterFinishActions Instance;

	public override ETakePhoto2SuccessCameraBehavior Type => (ETakePhoto2SuccessCameraBehavior)Instance.Type;

	public static ITakePhoto2CloseCameraAfterFinishActions Create(Aki.UniverseEditor.Interface.Fbs.Quest.ITakePhoto2CloseCameraAfterFinishActions? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ITakePhoto2CloseCameraAfterFinishActions
		{
			Instance = instance.Value
		};
	}
}
