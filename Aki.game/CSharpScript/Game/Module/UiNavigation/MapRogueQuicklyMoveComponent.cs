using Aki.Config;
using CSharpScript.Game.Module.MapRogue;

namespace CSharpScript.Game.Module.UiNavigation;

public class MapRogueQuicklyMoveComponent : HotKeyComponent
{
	public MapRogueQuicklyMoveComponent(int hotKeyMapIndex)
		: base(hotKeyMapIndex)
	{
	}

	protected override void OnPress(HotKeyMap config)
	{
		MapRogueModel.Instance.GameInfo?.OnMove();
	}

	protected override void OnRefreshSelfHotKeyState(UiNavigationViewHandle viewHandle)
	{
		SetVisibleMode(HotKeyViewDefine.ELogicMode.ListenerActive, isActive: true);
	}
}
