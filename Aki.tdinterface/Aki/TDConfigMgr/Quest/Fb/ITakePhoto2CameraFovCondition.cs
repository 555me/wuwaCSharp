using Aki.UniverseEditor.Interface.Fbs.Quest;

namespace Aki.TDConfigMgr.Quest.Fb;

public class ITakePhoto2CameraFovCondition
{
	private Aki.UniverseEditor.Interface.Fbs.Quest.ITakePhoto2CameraFovCondition Instance;

	public virtual int MinFov => Instance.MinFov;

	public virtual int MaxFov => Instance.MaxFov;

	public static ITakePhoto2CameraFovCondition Create(Aki.UniverseEditor.Interface.Fbs.Quest.ITakePhoto2CameraFovCondition? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ITakePhoto2CameraFovCondition
		{
			Instance = instance.Value
		};
	}
}
