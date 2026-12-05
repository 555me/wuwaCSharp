using System;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Activity.ActivityContent.DangoBrawl;
using CSharpScript.Game.Module.Activity.ActivityContent.DangoBrawl.Interaction;

namespace CSharpScript.Game.Module.UiNavigation.UIComponent;

public class DangobrawlLockShopGoodsComponent : DangobrawlHotKeyComponentBase
{
	public DangobrawlLockShopGoodsComponent(int hotKeyMapIndex)
		: base(hotKeyMapIndex)
	{
	}

	protected override bool ShouldShow()
	{
		DangoBrawlSelection currentHovered = DangobrawlHotKeyComponentBase.CurrentHovered;
		bool flag = currentHovered != null && currentHovered.Source == EDragSourceKind.Shop && DangobrawlHotKeyComponentBase.CurrentHovered.Id > 0;
		bool flag2 = !DangobrawlHotKeyComponentBase.IsDragging;
		InteractionStateMachine? fsm = DangobrawlHotKeyComponentBase.Fsm;
		bool flag3 = fsm != null && !fsm.IsHolding();
		return flag2 & flag3 & flag;
	}

	protected override void OnAddEventListener()
	{
		base.OnAddEventListener();
		EventSystem.Instance.Add(EEventName.OnDangoBrawlShopLockChangedNotify, (Delegate)new Action<int, bool>(OnShopLockChanged));
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove(EEventName.OnDangoBrawlShopLockChangedNotify, (Delegate)new Action<int, bool>(OnShopLockChanged));
		base.OnRemoveEventListener();
	}

	protected override void OnRefreshHotKeyTextId(UiNavigationViewHandle _)
	{
		SetHotKeyTextId(IsHoveredGoodsLocked() ? "UnlockTips" : "LockTips2");
		RefreshHotKeyNameText();
	}

	private bool IsHoveredGoodsLocked()
	{
		DangoBrawlSelection currentHovered = DangobrawlHotKeyComponentBase.CurrentHovered;
		if (currentHovered == null || currentHovered.Source != EDragSourceKind.Shop || DangobrawlHotKeyComponentBase.CurrentHovered.Id <= 0)
		{
			return false;
		}
		ActivityDangoBrawlController instance = ActivityDangoBrawlController.Instance;
		bool? flag;
		if (instance == null)
		{
			flag = null;
		}
		else
		{
			ActivityDangoBrawlData? myActivityData = instance.MyActivityData;
			if (myActivityData == null)
			{
				flag = null;
			}
			else
			{
				DangoBrawlShopSlotInfo? slotInfo = myActivityData.ShopServerData.GetSlotInfo(DangobrawlHotKeyComponentBase.CurrentHovered.Id);
				flag = ((slotInfo != null) ? new bool?(slotInfo.Locked) : ((bool?)null));
			}
		}
		bool? flag2 = flag;
		return flag2 == true;
	}

	private void OnShopLockChanged(int uid, bool locked)
	{
		RequestRefresh();
	}

	protected override void OnRelease(HotKeyMap config)
	{
		DangoBrawlSelection currentHovered = DangobrawlHotKeyComponentBase.CurrentHovered;
		if (currentHovered != null && currentHovered.Source == EDragSourceKind.Shop && DangobrawlHotKeyComponentBase.CurrentHovered.Id > 0)
		{
			AudioSystem.Instance.PostEvent("play_ui_tuanzi37_button_unlock");
			EventSystem.Instance.Emit(EEventName.OnDangoBrawlShopToggleLock, DangobrawlHotKeyComponentBase.CurrentHovered.Id);
			EventSystem.Instance.Emit(EEventName.OnDangobrawlLockShopGoodsHotKeyNotify);
		}
	}
}
