using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IInteractIconStyleVisionSetSelect : IInteractIconStyle
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IInteractIconStyleVisionSetSelect Instance;

	public override EInteractIconStyleType Type => (EInteractIconStyleType)Instance.Type;

	public static IInteractIconStyleVisionSetSelect Create(Aki.UniverseEditor.Interface.Fbs.Action.IInteractIconStyleVisionSetSelect? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IInteractIconStyleVisionSetSelect
		{
			Instance = instance.Value
		};
	}
}
