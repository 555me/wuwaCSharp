using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IPhotographCameraTransformBase
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IPhotographCameraTransformBase Instance;

	public virtual EPhotographCameraTransform Type => (EPhotographCameraTransform)Instance.Type;

	public static IPhotographCameraTransformBase Create(Aki.UniverseEditor.Interface.Fbs.Action.IPhotographCameraTransformBase? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IPhotographCameraTransformBase
		{
			Instance = instance.Value
		};
	}
}
