using Aki.Config;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.LevelGamePlay.SeekTrace;

namespace CSharpScript.Game.Module.UiNavigation;

public abstract class SeekTraceBaseMoveComponent : HotKeyComponent
{
	protected SeekTraceBaseMoveComponent(int hotKeyMapIndex)
		: base(hotKeyMapIndex)
	{
	}

	protected abstract ESeekTraceMoveDirection GetMoveDirection();

	protected override void OnRefreshSelfHotKeyState(UiNavigationViewHandle viewHandle)
	{
		SetVisibleMode(HotKeyViewDefine.ELogicMode.ListenerActive, isActive: true);
	}

	protected override void OnPress(HotKeyMap config)
	{
		EventSystem.Instance.Emit(EEventName.SeekTraceMoveActionInput, GetMoveDirection(), p2: true);
	}

	protected override void OnRelease(HotKeyMap config)
	{
		EventSystem.Instance.Emit(EEventName.SeekTraceMoveActionInput, GetMoveDirection(), p2: false);
	}

	protected override void OnInputAxis(string axisName, float value)
	{
		EventSystem.Instance.Emit(EEventName.SeekTraceMoveAxisInput, GetMoveDirection(), value);
	}
}
