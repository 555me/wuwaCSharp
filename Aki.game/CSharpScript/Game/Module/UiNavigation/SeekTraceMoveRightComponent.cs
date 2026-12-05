using CSharpScript.Game.LevelGamePlay.SeekTrace;

namespace CSharpScript.Game.Module.UiNavigation;

public class SeekTraceMoveRightComponent : SeekTraceBaseMoveComponent
{
	public SeekTraceMoveRightComponent(int hotKeyMapIndex)
		: base(hotKeyMapIndex)
	{
	}

	protected override ESeekTraceMoveDirection GetMoveDirection()
	{
		return ESeekTraceMoveDirection.Right;
	}
}
