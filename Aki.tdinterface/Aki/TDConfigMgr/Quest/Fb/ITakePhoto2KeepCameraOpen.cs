using Aki.UniverseEditor.Interface.Fbs.Quest;

namespace Aki.TDConfigMgr.Quest.Fb;

public class ITakePhoto2KeepCameraOpen : ITakePhoto2SuccessCameraBehaviorBase
{
	private Aki.UniverseEditor.Interface.Fbs.Quest.ITakePhoto2KeepCameraOpen Instance;

	public override ETakePhoto2SuccessCameraBehavior Type => (ETakePhoto2SuccessCameraBehavior)Instance.Type;

	public static ITakePhoto2KeepCameraOpen Create(Aki.UniverseEditor.Interface.Fbs.Quest.ITakePhoto2KeepCameraOpen? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ITakePhoto2KeepCameraOpen
		{
			Instance = instance.Value
		};
	}
}
