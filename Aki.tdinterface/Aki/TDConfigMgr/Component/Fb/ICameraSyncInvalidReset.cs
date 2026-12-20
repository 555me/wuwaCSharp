using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class ICameraSyncInvalidReset : ICameraSyncInvalidProcessBase
{
	private Aki.UniverseEditor.Interface.Fbs.Component.ICameraSyncInvalidReset Instance;

	public override ECameraSyncInvalidProcess Type => (ECameraSyncInvalidProcess)Instance.Type;

	public static ICameraSyncInvalidReset Create(Aki.UniverseEditor.Interface.Fbs.Component.ICameraSyncInvalidReset? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ICameraSyncInvalidReset
		{
			Instance = instance.Value
		};
	}
}
