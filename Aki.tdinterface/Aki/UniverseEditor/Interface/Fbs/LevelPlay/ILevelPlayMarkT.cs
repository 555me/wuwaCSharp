namespace Aki.UniverseEditor.Interface.Fbs.LevelPlay;

public class ILevelPlayMarkT
{
	public int MarkId { get; set; }

	public string MapBgPath { get; set; }

	public ILevelPlayMarkT()
	{
		MarkId = 0;
		MapBgPath = null;
	}
}
