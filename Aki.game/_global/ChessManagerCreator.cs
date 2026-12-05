using CSharpScript.Game.Module.Activity.ActivityContent.ChessGameplay.StackableChess;

public static class ChessManagerCreator
{
	public static IChessManager? CreateChessManager(EChessMode mode)
	{
		if (mode == EChessMode.Stackable)
		{
			return new StackableChessManager();
		}
		return null;
	}
}
