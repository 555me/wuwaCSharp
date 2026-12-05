namespace Aki.UniverseEditor.Interface.Fbs.LevelPlay;

public class IMultiplayerRefreshT
{
	public int CompletedRefreshTime { get; set; }

	public int AllPlayerAwardedRefreshTime { get; set; }

	public int AnyPlayerAwardedRefreshTime { get; set; }

	public byte NullMask { get; set; }

	public IMultiplayerRefreshT()
	{
		CompletedRefreshTime = 0;
		AllPlayerAwardedRefreshTime = 0;
		AnyPlayerAwardedRefreshTime = 0;
		NullMask = 0;
	}
}
