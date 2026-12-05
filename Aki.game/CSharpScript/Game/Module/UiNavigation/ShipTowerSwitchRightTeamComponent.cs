using System.Collections.Generic;
using Aki.Config;
using UnrealEngine;

namespace CSharpScript.Game.Module.UiNavigation;

public class ShipTowerSwitchRightTeamComponent : HotKeyComponent
{
	public ShipTowerSwitchRightTeamComponent(int hotKeyMapIndex)
		: base(hotKeyMapIndex)
	{
	}

	protected override void OnRelease(HotKeyMap config)
	{
		TsUiNavigationBehaviorListener triggerListener = GetTriggerListener();
		if (triggerListener != null)
		{
			UiNavigationNewController.Instance.InteractClickByListener(triggerListener);
		}
	}

	private TsUiNavigationBehaviorListener? GetTriggerListener()
	{
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Invalid comparison between Unknown and I4
		UiNavigationViewHandle currentViewHandle = UiNavigationViewManager.Instance.GetCurrentViewHandle();
		string bindButtonTag = GetBindButtonTag();
		if (bindButtonTag == null)
		{
			return null;
		}
		List<TsUiNavigationBehaviorListener> list = currentViewHandle?.GetActiveListenerListByTag(bindButtonTag);
		if (list == null)
		{
			return null;
		}
		TsUiNavigationBehaviorListener result = null;
		foreach (TsUiNavigationBehaviorListener item in list)
		{
			UUISelectableComponent? selectableComponent = item.GetSelectableComponent();
			UUIExtendToggle val = (UUIExtendToggle)(object)((selectableComponent is UUIExtendToggle) ? selectableComponent : null);
			if (val != null && (int)val.GetToggleState() != 1)
			{
				result = item;
				break;
			}
		}
		return result;
	}

	protected override void OnRefreshSelfHotKeyState(UiNavigationViewHandle viewHandle)
	{
		if (!StringUtils.IsEmpty(GetBindButtonTag()))
		{
			bool isShowLeftTeamPanel = ShipTowerModel.Instance.IsShowLeftTeamPanel;
			SetVisibleMode(HotKeyViewDefine.ELogicMode.ListenerActive, isShowLeftTeamPanel);
		}
	}
}
