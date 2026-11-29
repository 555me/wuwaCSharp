using CSharpScript.Game.LevelGamePlay.SeekTrace;

namespace CSharpScript.Game.Module.UiNavigation;

public class SeekTraceMoveLeftComponent : SeekTraceBaseMoveComponent
{
	public SeekTraceMoveLeftComponent(int hotKeyMapIndex)
		: base(hotKeyMapIndex)
	{
	}

	protected override ESeekTraceMoveDirection GetMoveDirection()
	{
		return ESeekTraceMoveDirection.Left;
	}
}
