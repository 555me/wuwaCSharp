namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class ICharacterLookAtEntityDataT
{
	public ECharacterLookAt Type { get; set; }

	public int EntityId { get; set; }

	public ICharacterLookAtEntityDataT()
	{
		Type = ECharacterLookAt.Empty;
		EntityId = 0;
	}
}
