using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class IItemChangeAdsorbateState
{
	private Aki.UniverseEditor.Interface.Fbs.Component.IItemChangeAdsorbateState Instance;

	public static IItemChangeAdsorbateState Create(Aki.UniverseEditor.Interface.Fbs.Component.IItemChangeAdsorbateState? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IItemChangeAdsorbateState
		{
			Instance = instance.Value
		};
	}
}
