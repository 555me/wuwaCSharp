using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class IElementalRangeTypeBase
{
	private Aki.UniverseEditor.Interface.Fbs.Component.IElementalRangeTypeBase Instance;

	public virtual EElementalRangeType Type => (EElementalRangeType)Instance.Type;

	public static IElementalRangeTypeBase Create(Aki.UniverseEditor.Interface.Fbs.Component.IElementalRangeTypeBase? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IElementalRangeTypeBase
		{
			Instance = instance.Value
		};
	}
}
