namespace Aki.UniverseEditor.Interface.Fbs.LevelPlay;

public class IFindSunSpiritConfigT
{
	public int Id { get; set; }

	public string Name { get; set; }

	public IFindSunSpiritLevelConfigT Level { get; set; }

	public IFindSunSpiritConfigT()
	{
		Id = 0;
		Name = null;
		Level = null;
	}
}
