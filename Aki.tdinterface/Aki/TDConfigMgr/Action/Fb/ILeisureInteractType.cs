using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class ILeisureInteractType
{
	private Aki.UniverseEditor.Interface.Fbs.Action.ILeisureInteractType Instance;

	public virtual ELeisureInteract Type => (ELeisureInteract)Instance.Type;

	public static ILeisureInteractType Create(Aki.UniverseEditor.Interface.Fbs.Action.ILeisureInteractType? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ILeisureInteractType
		{
			Instance = instance.Value
		};
	}
}
