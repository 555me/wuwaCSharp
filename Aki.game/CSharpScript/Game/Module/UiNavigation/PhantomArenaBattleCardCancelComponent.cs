using System.Collections.Generic;
using Aki.Config;

namespace CSharpScript.Game.Module.UiNavigation;

public class PhantomArenaBattleCardCancelComponent : PhantomArenaBattleComponentBase
{
	public PhantomArenaBattleCardCancelComponent(int hotKeyMapIndex)
		: base(hotKeyMapIndex)
	{
	}

	protected override void OnPress(HotKeyMap config)
	{
		if (Proxy != null)
		{
			int index = Proxy.GamepadLogic.SelectedCard.Data.Index;
			int handIndex = Proxy.GamepadLogic.HandIndex;
			Proxy.GamepadLogic.CancelSelectedCard();
			UiNavigationViewManager.Instance.RefreshCurrentHotKey();
			if (index != -1)
			{
				TsUiNavigationBehaviorListener ownBattleSlotListenerByIndex = GetOwnBattleSlotListenerByIndex(index);
				UiNavigationNewController.Instance.SwitchNavigationFocus(ownBattleSlotListenerByIndex);
			}
			else if (handIndex != -1)
			{
				TsUiNavigationBehaviorListener ownHandCardListenerByIndex = GetOwnHandCardListenerByIndex(handIndex);
				UiNavigationNewController.Instance.SwitchNavigationFocus(ownHandCardListenerByIndex);
			}
		}
	}

	protected override void OnRefreshSelfHotKeyStateImplement()
	{
		if (Proxy == null)
		{
			SetVisibleMode(HotKeyViewDefine.ELogicMode.ListenerActive, isActive: false);
		}
		else if (!Proxy.GamepadLogic.IsInCardSelectState)
		{
			SetVisibleMode(HotKeyViewDefine.ELogicMode.ListenerActive, isActive: false);
		}
		else
		{
			SetVisibleMode(HotKeyViewDefine.ELogicMode.ListenerActive, isActive: true);
		}
	}

	private TsUiNavigationBehaviorListener? GetOwnBattleSlotListenerByIndex(int index)
	{
		NavigationGroup navigationGroup = UiNavigationNewController.Instance.GetCurrentNavigationFocusListener()?.GetNavigationGroup();
		if (navigationGroup == null)
		{
			return null;
		}
		List<TsUiNavigationBehaviorListener> list = new List<TsUiNavigationBehaviorListener>();
		foreach (TsUiNavigationBehaviorListener listener in navigationGroup.ListenerList)
		{
			if (listener.GetNavigationComponent().GetType() == ENavigationSelectableDefine.PhantomArenaOwnBattleToggle)
			{
				list.Add(listener);
			}
		}
		if (list.Count <= index)
		{
			return null;
		}
		return list[index];
	}

	private TsUiNavigationBehaviorListener? GetOwnHandCardListenerByIndex(int index)
	{
		NavigationGroup navigationGroup = UiNavigationNewController.Instance.GetCurrentNavigationFocusListener()?.GetNavigationGroup();
		if (navigationGroup == null)
		{
			return null;
		}
		List<TsUiNavigationBehaviorListener> list = new List<TsUiNavigationBehaviorListener>();
		foreach (TsUiNavigationBehaviorListener listener in navigationGroup.ListenerList)
		{
			if (listener.GetNavigationComponent().GetType() == ENavigationSelectableDefine.PhantomArenaOwnHandToggle)
			{
				list.Add(listener);
			}
		}
		if (list.Count <= index)
		{
			return null;
		}
		return list[index];
	}
}
