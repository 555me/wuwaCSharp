namespace Aki.UniverseEditor.Interface.Fbs.Entity;

public class IEntityStateT
{
	public int EntityId { get; set; }

	public IEntityDataT Data { get; set; }

	public IEntityStateT()
	{
		EntityId = 0;
		Data = null;
	}
}
