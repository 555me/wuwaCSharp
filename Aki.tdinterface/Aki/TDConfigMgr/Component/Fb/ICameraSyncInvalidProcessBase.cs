using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class ICameraSyncInvalidProcessBase
{
	private Aki.UniverseEditor.Interface.Fbs.Component.ICameraSyncInvalidProcessBase Instance;

	public virtual ECameraSyncInvalidProcess Type => (ECameraSyncInvalidProcess)Instance.Type;

	public static ICameraSyncInvalidProcessBase Create(Aki.UniverseEditor.Interface.Fbs.Component.ICameraSyncInvalidProcessBase? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ICameraSyncInvalidProcessBase
		{
			Instance = instance.Value
		};
	}
}
