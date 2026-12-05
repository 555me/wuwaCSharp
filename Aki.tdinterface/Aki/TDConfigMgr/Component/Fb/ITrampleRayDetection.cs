using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class ITrampleRayDetection
{
	private Aki.UniverseEditor.Interface.Fbs.Component.ITrampleRayDetection Instance;

	public static ITrampleRayDetection Create(Aki.UniverseEditor.Interface.Fbs.Component.ITrampleRayDetection? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ITrampleRayDetection
		{
			Instance = instance.Value
		};
	}
}
