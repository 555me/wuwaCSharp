namespace Aki.UniverseEditor.Interface.Fbs.LevelPlay;

public class ISingleOnlineRefreshT
{
	public int CompletedRefreshTime { get; set; }

	public int AwardedRefreshTime { get; set; }

	public byte NullMask { get; set; }

	public ISingleOnlineRefreshT()
	{
		CompletedRefreshTime = 0;
		AwardedRefreshTime = 0;
		NullMask = 0;
	}
}
