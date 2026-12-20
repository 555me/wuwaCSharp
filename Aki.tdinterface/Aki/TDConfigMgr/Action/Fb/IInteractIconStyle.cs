using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IInteractIconStyle
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IInteractIconStyle Instance;

	public virtual EInteractIconStyleType Type => (EInteractIconStyleType)Instance.Type;

	public static IInteractIconStyle Create(Aki.UniverseEditor.Interface.Fbs.Action.IInteractIconStyle? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IInteractIconStyle
		{
			Instance = instance.Value
		};
	}
}
