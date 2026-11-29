namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IToggleEntityElementalAbilityT
{
	public int EntityId { get; set; }

	public bool Enable { get; set; }

	public IToggleEntityElementalAbilityT()
	{
		EntityId = 0;
		Enable = false;
	}
}
