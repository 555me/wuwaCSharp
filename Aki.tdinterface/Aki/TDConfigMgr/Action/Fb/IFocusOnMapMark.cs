using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IFocusOnMapMark
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IFocusOnMapMark Instance;

	public virtual EMapMarkType Type => (EMapMarkType)Instance.Type;

	public static IFocusOnMapMark Create(Aki.UniverseEditor.Interface.Fbs.Action.IFocusOnMapMark? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IFocusOnMapMark
		{
			Instance = instance.Value
		};
	}
}
