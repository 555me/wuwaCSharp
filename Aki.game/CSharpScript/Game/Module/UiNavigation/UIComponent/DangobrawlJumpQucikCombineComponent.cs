using System;
using Aki.Config;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Activity.ActivityContent.DangoBrawl;
using UnrealEngine;

namespace CSharpScript.Game.Module.UiNavigation.UIComponent;

public class DangobrawlJumpQucikCombineComponent(int hotKeyMapIndex) : HotKeyComponent(hotKeyMapIndex)
{
	private EDragSourceKind[] SourceKinds = new EDragSourceKind[2]
	{
		EDragSourceKind.Bag,
		EDragSourceKind.Bench
	};

	protected override void OnAddEventListener()
	{
		EventSystem.Instance.Add(EEventName.OnDangoBrawlBackpackModified, (Delegate)new Action<EDangoBrawlModifyType, int>(OnDangoBrawlBackpackModified));
		EventSystem.Instance.Add(EEventName.OnDangoBrawlBenchModified, (Delegate)new Action<EDangoBrawlModifyType, int>(OnDangoBrawlBenchModified));
		EventSystem.Instance.Add(EEventName.OnDangoBrawlBagUpdated, (Action)OnDangoBrawlBagUpdated);
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove(EEventName.OnDangoBrawlBackpackModified, (Delegate)new Action<EDangoBrawlModifyType, int>(OnDangoBrawlBackpackModified));
		EventSystem.Instance.Remove(EEventName.OnDangoBrawlBenchModified, (Delegate)new Action<EDangoBrawlModifyType, int>(OnDangoBrawlBenchModified));
		EventSystem.Instance.Remove(EEventName.OnDangoBrawlBagUpdated, (Action)OnDangoBrawlBagUpdated);
	}

	protected override void OnRelease(HotKeyMap config)
	{
		UUIItem val = DangoBrawlModel.Instance.GetViewRegistry()?.GetBackpackView()?.GetFirstCombineItemRootItem();
		if (val != null && ((UnrealObject)val).IsValid())
		{
			UiNavigationNewController.Instance.SetNavigationMousePositionForView(val);
		}
	}

	protected override void OnRefreshSelfHotKeyState(UiNavigationViewHandle viewHandle)
	{
		RefreshVisibleMode();
	}

	private void OnDangoBrawlBackpackModified(EDangoBrawlModifyType modifyType, int uid)
	{
		RefreshVisibleMode();
	}

	private void OnDangoBrawlBenchModified(EDangoBrawlModifyType modifyType, int uid)
	{
		RefreshVisibleMode();
	}

	private void OnDangoBrawlBagUpdated()
	{
		RefreshVisibleMode();
	}

	private void RefreshVisibleMode()
	{
		ActivityDangoBrawlData activityDangoBrawlData = ActivityDangoBrawlController.Instance?.MyActivityData;
		bool isActive = activityDangoBrawlData != null && DangoBrawlCombineUtil.GetCombineDataListAll(activityDangoBrawlData, SourceKinds).Length != 0;
		SetVisibleMode(HotKeyViewDefine.ELogicMode.ListenerActive, isActive);
	}
}
