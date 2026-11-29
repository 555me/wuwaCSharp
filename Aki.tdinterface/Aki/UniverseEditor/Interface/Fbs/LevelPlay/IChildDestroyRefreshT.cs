namespace Aki.UniverseEditor.Interface.Fbs.LevelPlay;

public class IChildDestroyRefreshT
{
	public ELevelPlayRefreshType Type { get; set; }

	public int MinRefreshCd { get; set; }

	public int MaxRefreshCd { get; set; }

	public IChildDestroyRefreshT()
	{
		Type = ELevelPlayRefreshType.None;
		MinRefreshCd = 0;
		MaxRefreshCd = 0;
	}
}
