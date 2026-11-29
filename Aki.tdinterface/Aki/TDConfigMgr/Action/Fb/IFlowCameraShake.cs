using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IFlowCameraShake
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IFlowCameraShake Instance;

	public virtual string CameraShakeBp => Instance.CameraShakeBp;

	public static IFlowCameraShake Create(Aki.UniverseEditor.Interface.Fbs.Action.IFlowCameraShake? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IFlowCameraShake
		{
			Instance = instance.Value
		};
	}
}
