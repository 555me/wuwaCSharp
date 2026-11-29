using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IDisableCameraOperation : ICameraOperationType
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IDisableCameraOperation Instance;

	public override ECameraOperationType Type => (ECameraOperationType)Instance.Type;

	public static IDisableCameraOperation Create(Aki.UniverseEditor.Interface.Fbs.Action.IDisableCameraOperation? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IDisableCameraOperation
		{
			Instance = instance.Value
		};
	}
}
