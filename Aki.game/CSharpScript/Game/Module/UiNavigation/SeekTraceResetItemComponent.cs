using Aki.Config;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.LevelGamePlay.SeekTrace;

namespace CSharpScript.Game.Module.UiNavigation;

public class SeekTraceResetItemComponent : HotKeyComponent
{
	public SeekTraceResetItemComponent(int hotKeyMapIndex)
		: base(hotKeyMapIndex)
	{
	}

	protected override void OnRefreshSelfHotKeyState(UiNavigationViewHandle viewHandle)
	{
		SetVisibleMode(HotKeyViewDefine.ELogicMode.ListenerActive, SeekTraceModel.Instance.SelectedItem != null);
	}

	protected override void OnPress(HotKeyMap config)
	{
		EventSystem.Instance.Emit(EEventName.SeekTraceResetItemInput);
	}
}
