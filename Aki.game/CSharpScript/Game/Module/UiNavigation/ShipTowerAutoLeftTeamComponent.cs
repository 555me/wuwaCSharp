using System;
using System.Collections.Generic;
using Aki.Config;
using UnrealEngine;

namespace CSharpScript.Game.Module.UiNavigation;

public class ShipTowerAutoLeftTeamComponent(int hotKeyMapIndex) : HotKeyComponent(hotKeyMapIndex)
{
	private int TickHandle = -1;

	protected override void OnPress(HotKeyMap config)
	{
		UiNavigationNewController.Instance.ClickButtonInside(config.BindButtonTag);
		AddTickHandle();
	}

	protected override void OnUnRegisterMe()
	{
		RemoveTickHandle();
	}

	private void AddTickHandle()
	{
		if (TickHandle == -1)
		{
			TickHandle = TickSystem.Instance.Add((Action<float>)OnTick, "NavigationDraggableComponent", (ETickingGroup)0, true, 0, true).Id;
		}
	}

	private void RemoveTickHandle()
	{
		if (TickHandle != -1)
		{
			TickSystem.Instance.Remove(TickHandle);
			TickHandle = -1;
		}
	}

	private void OnTick(float deltaTime)
	{
		TsUiNavigationBehaviorListener currentNavigationFocusListener = UiNavigationNewController.Instance.GetCurrentNavigationFocusListener();
		if (currentNavigationFocusListener != null)
		{
			NavigationGroup navigationGroup = currentNavigationFocusListener.GetNavigationGroup();
			string nextGroupName = navigationGroup.NextGroupName;
			List<TsUiNavigationBehaviorListener> list = (UiNavigationViewManager.Instance.GetCurrentViewHandle()?.GetActiveNavigationGroupByNameCheckAll(nextGroupName))?.ActiveListenerList;
			if (list != null && list.Count > 0 && list[0].PanelConfig != null)
			{
				UiNavigationNewController.Instance.JumpNavigationGroupByName(navigationGroup.GroupName, nextGroupName);
				RemoveTickHandle();
			}
		}
	}

	protected override void OnRefreshSelfHotKeyState(UiNavigationViewHandle viewHandle)
	{
		string bindButtonTag = GetBindButtonTag();
		if (StringUtils.IsEmpty(bindButtonTag))
		{
			return;
		}
		TsUiNavigationBehaviorListener focusListener = viewHandle.GetFocusListener();
		if (focusListener == null)
		{
			SetVisibleMode(HotKeyViewDefine.ELogicMode.ListenerActive, isActive: false);
			return;
		}
		if (!IsLinkListener(((UActorComponent)focusListener).GetOwner()))
		{
			SetVisibleMode(HotKeyViewDefine.ELogicMode.ListenerActive, isActive: false);
			return;
		}
		TsUiNavigationBehaviorListener tsUiNavigationBehaviorListener = UiNavigationNewController.Instance.GetFocusListenerInsideListenerByTag(focusListener, bindButtonTag);
		if (tsUiNavigationBehaviorListener == null)
		{
			tsUiNavigationBehaviorListener = focusListener.GetChildListenerByTag(bindButtonTag);
		}
		SetVisibleMode(HotKeyViewDefine.ELogicMode.ListenerActive, tsUiNavigationBehaviorListener?.IsListenerActive() ?? false);
	}
}
