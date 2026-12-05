namespace Aki.UniverseEditor.Interface.Fbs.LevelPlay;

public class ILevelPlayRefreshCdT
{
	public int MinRefreshCd { get; set; }

	public int MaxRefreshCd { get; set; }

	public ILevelPlayRefreshCdT()
	{
		MinRefreshCd = 0;
		MaxRefreshCd = 0;
	}
}
