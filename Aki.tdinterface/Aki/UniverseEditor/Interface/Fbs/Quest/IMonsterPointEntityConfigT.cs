namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public class IMonsterPointEntityConfigT
{
	public int EntityId { get; set; }

	public int Point { get; set; }

	public IMonsterPointEntityConfigT()
	{
		EntityId = 0;
		Point = 0;
	}
}
