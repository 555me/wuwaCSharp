using Aki.Config;

namespace CSharpScript.Game.Module.UiNavigation;

public class PhantomArenaBattleCardTipsComponent : PhantomArenaBattleComponentBase
{
	public PhantomArenaBattleCardTipsComponent(int hotKeyMapIndex)
		: base(hotKeyMapIndex)
	{
	}

	protected override void OnPress(HotKeyMap _)
	{
		NavigationSelectableBase navigationSelectableBase = UiNavigationNewController.Instance.GetCurrentNavigationFocusListener()?.GetNavigationComponent();
		if (navigationSelectableBase != null)
		{
			if (navigationSelectableBase.GetType() == ENavigationSelectableDefine.PhantomArenaOwnHandToggle)
			{
				SwitchHandCardTips(navigationSelectableBase);
			}
			else if (navigationSelectableBase.GetType() == ENavigationSelectableDefine.PhantomArenaOwnBattleToggle)
			{
				SwitchOwnBattleCardTips(navigationSelectableBase);
			}
			else if (navigationSelectableBase.GetType() == ENavigationSelectableDefine.PhantomArenaOpponentBattleToggle)
			{
				SwitchOpponentBattleCardTips(navigationSelectableBase);
			}
		}
	}

	protected override void OnRefreshSelfHotKeyStateImplement()
	{
		if (Proxy == null)
		{
			SetVisibleMode(HotKeyViewDefine.ELogicMode.ListenerActive, isActive: false);
		}
		else if (Proxy.GamepadLogic.IsInCardSelectState)
		{
			SetVisibleMode(HotKeyViewDefine.ELogicMode.ListenerActive, isActive: false);
		}
		else
		{
			SetVisibleMode(HotKeyViewDefine.ELogicMode.ListenerActive, isActive: true);
		}
	}

	protected override void OnRefreshSelfHotKeyStateIsMainInVisible()
	{
		SetVisibleMode(HotKeyViewDefine.ELogicMode.ListenerActive, isActive: true);
	}

	protected void SwitchHandCardTips(NavigationSelectableBase navigationComponent)
	{
		(navigationComponent as NavigationPhantomArenaOwnHandToggle)?.SwitchHandCardTips();
	}

	protected void SwitchOwnBattleCardTips(NavigationSelectableBase navigationComponent)
	{
		(navigationComponent as NavigationPhantomArenaOwnBattleToggle)?.SwitchBattleCardTips();
	}

	protected void SwitchOpponentBattleCardTips(NavigationSelectableBase navigationComponent)
	{
		(navigationComponent as NavigationPhantomArenaOpponentBattleToggle)?.SwitchBattleCardTips();
	}
}
