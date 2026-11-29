namespace Aki.UniverseEditor.Interface.Fbs.LevelPlay;

public class IChildDestroyOrAwardedRefreshT
{
	public ELevelPlayRefreshType Type { get; set; }

	public ILevelPlayRefreshCdT AwardedRefreshCd { get; set; }

	public ILevelPlayRefreshCdT ChildDestroyRefreshCd { get; set; }

	public IChildDestroyOrAwardedRefreshT()
	{
		Type = ELevelPlayRefreshType.None;
		AwardedRefreshCd = null;
		ChildDestroyRefreshCd = null;
	}
}
