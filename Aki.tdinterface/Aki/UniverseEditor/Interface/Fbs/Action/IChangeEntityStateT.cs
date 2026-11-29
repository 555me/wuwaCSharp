namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IChangeEntityStateT
{
	public EChangeEntityState Type { get; set; }

	public int EntityId { get; set; }

	public IChangeEntityStateT()
	{
		Type = EChangeEntityState.Directly;
		EntityId = 0;
	}
}
