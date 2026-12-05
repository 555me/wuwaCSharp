using CSharpScript.Game.LevelGamePlay.SeekTrace;

namespace CSharpScript.Game.Module.UiNavigation;

public class SeekTraceMoveUpComponent : SeekTraceBaseMoveComponent
{
	public SeekTraceMoveUpComponent(int hotKeyMapIndex)
		: base(hotKeyMapIndex)
	{
	}

	protected override ESeekTraceMoveDirection GetMoveDirection()
	{
		return ESeekTraceMoveDirection.Up;
	}
}
