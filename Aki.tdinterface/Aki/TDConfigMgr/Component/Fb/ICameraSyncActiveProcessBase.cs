using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class ICameraSyncActiveProcessBase
{
	private Aki.UniverseEditor.Interface.Fbs.Component.ICameraSyncActiveProcessBase Instance;

	public virtual ECameraSyncActiveProcess Type => (ECameraSyncActiveProcess)Instance.Type;

	public static ICameraSyncActiveProcessBase Create(Aki.UniverseEditor.Interface.Fbs.Component.ICameraSyncActiveProcessBase? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ICameraSyncActiveProcessBase
		{
			Instance = instance.Value
		};
	}
}
