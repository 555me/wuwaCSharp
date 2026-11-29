using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IMoneHackingDoorInteract : ILeisureInteractType
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IMoneHackingDoorInteract Instance;

	public override ELeisureInteract Type => (ELeisureInteract)Instance.Type;

	public static IMoneHackingDoorInteract Create(Aki.UniverseEditor.Interface.Fbs.Action.IMoneHackingDoorInteract? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IMoneHackingDoorInteract
		{
			Instance = instance.Value
		};
	}
}
