using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class ISplineMoveDriveMode
{
	private Aki.UniverseEditor.Interface.Fbs.Action.ISplineMoveDriveMode Instance;

	public virtual ESplineMoveDriveMode Type => (ESplineMoveDriveMode)Instance.Type;

	public static ISplineMoveDriveMode Create(Aki.UniverseEditor.Interface.Fbs.Action.ISplineMoveDriveMode? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ISplineMoveDriveMode
		{
			Instance = instance.Value
		};
	}
}
