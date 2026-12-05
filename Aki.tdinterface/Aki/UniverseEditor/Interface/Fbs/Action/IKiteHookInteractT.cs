namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IKiteHookInteractT
{
	public ELeisureInteract Type { get; set; }

	public int EntityId { get; set; }

	public IKiteHookInteractT()
	{
		Type = ELeisureInteract.CustomSkill;
		EntityId = 0;
	}
}
