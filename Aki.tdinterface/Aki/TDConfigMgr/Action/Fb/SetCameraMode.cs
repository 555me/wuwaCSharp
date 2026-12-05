using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class SetCameraMode : ActionParams
{
	private ISetCameraMode Instance;

	public virtual string Mode => Instance.Mode;

	public static SetCameraMode Create(ISetCameraMode? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new SetCameraMode
		{
			Instance = instance.Value
		};
	}
}
