namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IHookLockInteractT
{
	public ELeisureInteract Type { get; set; }

	public int EntityId { get; set; }

	public IHookLockInteractT()
	{
		Type = ELeisureInteract.CustomSkill;
		EntityId = 0;
	}
}
