using Aki.UniverseEditor.Interface.Fbs.Quest;

namespace Aki.TDConfigMgr.Quest.Fb;

public class ITakePhoto2TargetCameraDistanceCondition
{
	private Aki.UniverseEditor.Interface.Fbs.Quest.ITakePhoto2TargetCameraDistanceCondition Instance;

	public virtual int MaxDistance => Instance.MaxDistance;

	public static ITakePhoto2TargetCameraDistanceCondition Create(Aki.UniverseEditor.Interface.Fbs.Quest.ITakePhoto2TargetCameraDistanceCondition? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ITakePhoto2TargetCameraDistanceCondition
		{
			Instance = instance.Value
		};
	}
}
