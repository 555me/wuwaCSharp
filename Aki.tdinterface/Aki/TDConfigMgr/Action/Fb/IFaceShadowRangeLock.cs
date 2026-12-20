using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IFaceShadowRangeLock
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IFaceShadowRangeLock Instance;

	public static IFaceShadowRangeLock Create(Aki.UniverseEditor.Interface.Fbs.Action.IFaceShadowRangeLock? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IFaceShadowRangeLock
		{
			Instance = instance.Value
		};
	}
}
