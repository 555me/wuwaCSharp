using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IPainCoveringHead : ILeisureInteractType
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IPainCoveringHead Instance;

	public override ELeisureInteract Type => (ELeisureInteract)Instance.Type;

	public static IPainCoveringHead Create(Aki.UniverseEditor.Interface.Fbs.Action.IPainCoveringHead? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IPainCoveringHead
		{
			Instance = instance.Value
		};
	}
}
