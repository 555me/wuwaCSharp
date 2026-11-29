namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IEnableLevelPlayConfigT
{
	public int LevelPlayId { get; set; }

	public bool Enable { get; set; }

	public IEnableLevelPlayConfigT()
	{
		LevelPlayId = 0;
		Enable = false;
	}
}
