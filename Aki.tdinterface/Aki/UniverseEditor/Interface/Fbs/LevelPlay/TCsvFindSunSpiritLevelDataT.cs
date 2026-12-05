namespace Aki.UniverseEditor.Interface.Fbs.LevelPlay;

public class TCsvFindSunSpiritLevelDataT
{
	public int Id { get; set; }

	public IFindSunSpiritLevelConfigT Data { get; set; }

	public TCsvFindSunSpiritLevelDataT()
	{
		Id = 0;
		Data = null;
	}
}
