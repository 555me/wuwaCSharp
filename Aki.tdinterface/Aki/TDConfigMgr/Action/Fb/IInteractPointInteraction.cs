using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IInteractPointInteraction
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IInteractPointInteraction Instance;

	public virtual EInteractPointInteractionType Type => (EInteractPointInteractionType)Instance.Type;

	public static IInteractPointInteraction Create(Aki.UniverseEditor.Interface.Fbs.Action.IInteractPointInteraction? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IInteractPointInteraction
		{
			Instance = instance.Value
		};
	}
}
