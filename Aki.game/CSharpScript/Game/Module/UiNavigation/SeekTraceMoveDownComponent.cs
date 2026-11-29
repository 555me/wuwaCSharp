using CSharpScript.Game.LevelGamePlay.SeekTrace;

namespace CSharpScript.Game.Module.UiNavigation;

public class SeekTraceMoveDownComponent : SeekTraceBaseMoveComponent
{
	public SeekTraceMoveDownComponent(int hotKeyMapIndex)
		: base(hotKeyMapIndex)
	{
	}

	protected override ESeekTraceMoveDirection GetMoveDirection()
	{
		return ESeekTraceMoveDirection.Down;
	}
}
