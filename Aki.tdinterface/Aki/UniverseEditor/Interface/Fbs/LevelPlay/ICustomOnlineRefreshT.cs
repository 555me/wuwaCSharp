namespace Aki.UniverseEditor.Interface.Fbs.LevelPlay;

public class ICustomOnlineRefreshT
{
	public ELevelPlayRefreshType Type { get; set; }

	public ISingleOnlineRefreshT SingleOnlineRefresh { get; set; }

	public IMultiplayerRefreshT MultiplayerRefresh { get; set; }

	public ICustomOnlineRefreshT()
	{
		Type = ELevelPlayRefreshType.None;
		SingleOnlineRefresh = null;
		MultiplayerRefresh = null;
	}
}
