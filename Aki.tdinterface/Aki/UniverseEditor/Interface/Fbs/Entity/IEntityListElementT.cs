namespace Aki.UniverseEditor.Interface.Fbs.Entity;

public class IEntityListElementT
{
	public int ParentId { get; set; }

	public IEntityDataT EntityData { get; set; }

	public IEntityListElementT()
	{
		ParentId = 0;
		EntityData = null;
	}
}
