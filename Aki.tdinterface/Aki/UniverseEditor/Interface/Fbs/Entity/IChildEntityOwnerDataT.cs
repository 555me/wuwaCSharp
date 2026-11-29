namespace Aki.UniverseEditor.Interface.Fbs.Entity;

public class IChildEntityOwnerDataT
{
	public int LevelId { get; set; }

	public int EntityId { get; set; }

	public IEntityOwnerEntityT Owner { get; set; }

	public IChildEntityOwnerDataT()
	{
		LevelId = 0;
		EntityId = 0;
		Owner = null;
	}
}
