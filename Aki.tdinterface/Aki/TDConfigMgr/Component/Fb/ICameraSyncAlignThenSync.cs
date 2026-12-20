using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class ICameraSyncAlignThenSync : ICameraSyncActiveProcessBase
{
	private Aki.UniverseEditor.Interface.Fbs.Component.ICameraSyncAlignThenSync Instance;

	public override ECameraSyncActiveProcess Type => (ECameraSyncActiveProcess)Instance.Type;

	public static ICameraSyncAlignThenSync Create(Aki.UniverseEditor.Interface.Fbs.Component.ICameraSyncAlignThenSync? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ICameraSyncAlignThenSync
		{
			Instance = instance.Value
		};
	}
}
