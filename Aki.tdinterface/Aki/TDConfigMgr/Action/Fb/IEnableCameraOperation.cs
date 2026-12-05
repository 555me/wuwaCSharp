using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IEnableCameraOperation : ICameraOperationType
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IEnableCameraOperation Instance;

	public override ECameraOperationType Type => (ECameraOperationType)Instance.Type;

	public static IEnableCameraOperation Create(Aki.UniverseEditor.Interface.Fbs.Action.IEnableCameraOperation? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IEnableCameraOperation
		{
			Instance = instance.Value
		};
	}
}
