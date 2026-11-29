using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IInputDrivenMoveDriveMode : ISplineMoveDriveMode
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IInputDrivenMoveDriveMode Instance;

	public override ESplineMoveDriveMode Type => (ESplineMoveDriveMode)Instance.Type;

	public static IInputDrivenMoveDriveMode Create(Aki.UniverseEditor.Interface.Fbs.Action.IInputDrivenMoveDriveMode? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IInputDrivenMoveDriveMode
		{
			Instance = instance.Value
		};
	}
}
